using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

namespace ResourceCards
{
    public interface IResourceHold : IDisposable
    {
        ResourceKind Kind { get; }
        int Percent { get; }
        long Bytes { get; }
    }

    /// <summary>
    /// Tracks held hardware load. Main-thread only for the dictionary; worker threads
    /// inside individual holds run in the background.
    /// </summary>
    public static class ResourceLoadManager
    {
        private static readonly Dictionary<string, Stack<IResourceHold>> Holds =
            new Dictionary<string, Stack<IResourceHold>>();

        public static void Acquire(string key, ResourceKind kind, int percent)
        {
            IResourceHold hold = kind == ResourceKind.Ram
                ? (IResourceHold)new RamHold(percent)
                : new CpuHold(percent);

            if (!Holds.TryGetValue(key, out Stack<IResourceHold> stack))
            {
                stack = new Stack<IResourceHold>();
                Holds[key] = stack;
            }

            stack.Push(hold);
        }

        public static void Release(string key)
        {
            if (Holds.TryGetValue(key, out Stack<IResourceHold> stack) && stack.Count > 0)
            {
                IResourceHold hold = stack.Pop();
                try
                {
                    hold.Dispose();
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogWarning($"[ResourceCards] Error disposing hold: {e}");
                }

                if (stack.Count == 0)
                {
                    Holds.Remove(key);
                }
            }
        }

        /// <summary>
        /// Frees held load of the given kind, newest-first, until the target is met.
        /// RAM target: percent% of total system RAM in bytes.
        /// CPU target: cumulative disposed Percent &gt;= percent.
        /// </summary>
        public static void ReduceLoad(ResourceKind kind, int percent)
        {
            // Gather all holds of this kind, newest-first.
            // Within a stack the top is newest, so popping yields newest-first.
            var candidates = new List<KeyValuePair<string, IResourceHold>>();
            foreach (var kvp in Holds)
            {
                foreach (var hold in kvp.Value) // Stack enumerates top (newest) first
                {
                    if (hold.Kind == kind)
                    {
                        candidates.Add(new KeyValuePair<string, IResourceHold>(kvp.Key, hold));
                    }
                }
            }

            long ramTarget = 0;
            if (kind == ResourceKind.Ram)
            {
                ramTarget = (long)(percent / 100.0 * SystemInfo.systemMemorySize * 1024L * 1024L);
            }

            long freedBytes = 0;
            int freedPercent = 0;
            var toDispose = new HashSet<IResourceHold>();

            foreach (var c in candidates)
            {
                if (kind == ResourceKind.Ram)
                {
                    if (freedBytes >= ramTarget)
                    {
                        break;
                    }
                }
                else
                {
                    if (freedPercent >= percent)
                    {
                        break;
                    }
                }

                toDispose.Add(c.Value);
                freedBytes += c.Value.Bytes;
                freedPercent += c.Value.Percent;
            }

            // Dispose selected holds.
            foreach (var hold in toDispose)
            {
                try
                {
                    hold.Dispose();
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogWarning($"[ResourceCards] Error disposing hold during ReduceLoad: {e}");
                }
            }

            // Rebuild the dictionary without disposed holds, preserving order, dropping empty keys.
            var newHolds = new Dictionary<string, Stack<IResourceHold>>();
            foreach (var kvp in Holds)
            {
                // Preserve original stack order: pop into a temp list (newest-first),
                // then push back in reverse so oldest goes in first.
                var surviving = new List<IResourceHold>();
                foreach (var hold in kvp.Value) // newest-first
                {
                    if (!toDispose.Contains(hold))
                    {
                        surviving.Add(hold);
                    }
                }

                if (surviving.Count > 0)
                {
                    var rebuilt = new Stack<IResourceHold>();
                    // surviving is newest-first; push oldest first to restore order.
                    for (int i = surviving.Count - 1; i >= 0; i--)
                    {
                        rebuilt.Push(surviving[i]);
                    }
                    newHolds[kvp.Key] = rebuilt;
                }
            }

            Holds.Clear();
            foreach (var kvp in newHolds)
            {
                Holds[kvp.Key] = kvp.Value;
            }
        }

        private sealed class RamHold : IResourceHold
        {
            private const long ChunkSize = 128L * 1024L * 1024L; // ~128 MB
            private List<byte[]> _chunks = new List<byte[]>();
            private long _committed;

            public RamHold(int percent)
            {
                Percent = percent;
                long bytes = (long)(percent / 100.0 * SystemInfo.systemMemorySize * 1024L * 1024L);

                try
                {
                    while (_committed < bytes)
                    {
                        long remaining = bytes - _committed;
                        int thisChunk = (int)Math.Min(ChunkSize, remaining);
                        byte[] block = new byte[thisChunk];
                        // Touch one byte per page to force commit.
                        for (int i = 0; i < thisChunk; i += 4096)
                        {
                            block[i] = 1;
                        }
                        _chunks.Add(block);
                        _committed += thisChunk;
                    }
                }
                catch (OutOfMemoryException)
                {
                    // Keep whatever was committed.
                }

                Bytes = _committed;
            }

            public ResourceKind Kind => ResourceKind.Ram;
            public int Percent { get; }
            public long Bytes { get; }

            public void Dispose()
            {
                if (_chunks != null)
                {
                    _chunks.Clear();
                    _chunks = null;
                }
                GC.Collect();
            }
        }

        private sealed class CpuHold : IResourceHold
        {
            private volatile bool _run = true;
            private readonly List<Thread> _threads = new List<Thread>();

            public CpuHold(int percent)
            {
                Percent = percent;

                int threadCount = Math.Max(1, SystemInfo.processorCount);
                int busyMs = Math.Max(0, Math.Min(100, percent));
                int sleepMs = Math.Max(0, 100 - percent);

                for (int i = 0; i < threadCount; i++)
                {
                    var thread = new Thread(() =>
                    {
                        var sw = new Stopwatch();
                        while (_run)
                        {
                            sw.Restart();
                            // Busy-spin for busyMs milliseconds.
                            while (sw.ElapsedMilliseconds < busyMs && _run)
                            {
                                // burn cycles
                            }
                            if (_run && sleepMs > 0)
                            {
                                Thread.Sleep(sleepMs);
                            }
                        }
                    })
                    {
                        IsBackground = true,
                        Name = "ResourceCards-CpuHold"
                    };
                    thread.Start();
                    _threads.Add(thread);
                }
            }

            public ResourceKind Kind => ResourceKind.Cpu;
            public int Percent { get; }
            public long Bytes => 0;

            public void Dispose()
            {
                _run = false;
            }
        }
    }
}
