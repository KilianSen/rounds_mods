using System;
using System.Collections.Generic;
using UnityEngine;

namespace ResourceCards
{
    /// <summary>
    /// Applies framerate caps from FPS cards. Stacking semantics: the LOWEST active
    /// cap wins (a cap is not additive). Main-thread only — card add/remove events
    /// run on the Unity main thread, which is required for Application.targetFrameRate.
    /// </summary>
    public static class FpsLimiter
    {
        private static readonly Dictionary<string, int> Caps = new Dictionary<string, int>();

        private static bool _captured;
        private static int _origVSync;
        private static int _origTarget;

        private static void EnsureCaptured()
        {
            if (_captured) return;
            _origVSync = QualitySettings.vSyncCount;
            _origTarget = Application.targetFrameRate;
            _captured = true;
        }

        /// <summary>Add (or refresh) a framerate cap for the given card key.</summary>
        public static void AddCap(string key, int fps)
        {
            Caps[key] = fps;
            Apply();
        }

        /// <summary>Remove the cap for a given card key (on card removal).</summary>
        public static void RemoveCap(string key)
        {
            if (Caps.Remove(key)) Apply();
        }

        /// <summary>Clear every active cap (the "FPS Unlock" card). Locally only the
        /// owning player's caps exist, so this restores their uncapped framerate.</summary>
        public static void UnlockAll()
        {
            if (Caps.Count == 0) return;
            Caps.Clear();
            Apply();
        }

        private static void Apply()
        {
            EnsureCaptured();

            if (Caps.Count == 0)
            {
                // Restore whatever the game had before we first interfered.
                QualitySettings.vSyncCount = _origVSync;
                Application.targetFrameRate = _origTarget;
                Debug.Log("[ResourceCards] FPS uncapped (restored vSync=" + _origVSync + ", target=" + _origTarget + ")");
                return;
            }

            int min = int.MaxValue;
            foreach (int v in Caps.Values)
            {
                if (v < min) min = v;
            }

            // vSync must be off for targetFrameRate to take effect.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = min;
            Debug.Log("[ResourceCards] FPS capped at " + min + " (" + Caps.Count + " active cap(s))");
        }
    }
}
