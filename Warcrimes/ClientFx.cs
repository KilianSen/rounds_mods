using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace Warcrimes
{
    /// <summary>
    /// Applies/reverts LOCAL (this machine only) sabotage effects, with
    /// per-instanceKey tracking, refcounting per effectId (the original state is
    /// captured before the FIRST instance applies and restored when the LAST
    /// instance is reverted) and ThreeRounds auto-expiry via OnRoundStart().
    ///
    /// Never call this directly from card code for remote effects — go through
    /// NetFx so every client agrees on what happened.
    /// </summary>
    public static class ClientFx
    {
        // ---- Effect IDs ---------------------------------------------------------
        public const int ContrastDown = 1;
        public const int ContrastUp = 2;
        public const int Grayscale = 3;
        public const int ShakeUp = 4;
        public const int VolumeUp = 5;
        public const int Windowed = 6;
        public const int GibberishLanguage = 7;
        public const int HalfRes = 8;
        public const int Rotate15 = 9;

        private const int ThreeRoundsDuration = 3;

        private class ActiveFx
        {
            public int effectId;
            public int durationMode; // (int)DurationMode
            public int roundsLeft;
        }

        private static readonly Dictionary<string, ActiveFx> active = new Dictionary<string, ActiveFx>();
        private static readonly Dictionary<int, int> counts = new Dictionary<int, int>();

        private static int CountOf(int effectId)
        {
            counts.TryGetValue(effectId, out int c);
            return c;
        }

        // ---- Public API ----------------------------------------------------------

        /// <summary>Apply one effect instance on THIS machine. Idempotent per instanceKey.</summary>
        public static void Apply(int effectId, int durationMode, string key)
        {
            if (string.IsNullOrEmpty(key) || active.ContainsKey(key))
            {
                return;
            }

            active[key] = new ActiveFx
            {
                effectId = effectId,
                durationMode = durationMode,
                roundsLeft = ThreeRoundsDuration
            };

            int oldCount = CountOf(effectId);
            counts[effectId] = oldCount + 1;

            try
            {
                OnCountChanged(effectId, oldCount + 1, oldCount);
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] ClientFx.Apply({effectId}, key={key}) failed: {e}");
            }
        }

        /// <summary>Revert one effect instance by its key. No-op for unknown keys.</summary>
        public static void Revert(string key)
        {
            if (string.IsNullOrEmpty(key) || !active.TryGetValue(key, out ActiveFx fx))
            {
                return;
            }

            active.Remove(key);
            int oldCount = CountOf(fx.effectId);
            int newCount = Mathf.Max(0, oldCount - 1);
            counts[fx.effectId] = newCount;

            try
            {
                OnCountChanged(fx.effectId, newCount, oldCount);
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] ClientFx.Revert(key={key}) failed: {e}");
            }
        }

        /// <summary>Called from the GameModeHooks.HookRoundStart hook on every client.</summary>
        public static void OnRoundStart()
        {
            List<string> expired = null;
            foreach (KeyValuePair<string, ActiveFx> pair in active)
            {
                if (pair.Value.durationMode != (int)DurationMode.ThreeRounds)
                {
                    continue;
                }
                pair.Value.roundsLeft--;
                if (pair.Value.roundsLeft <= 0)
                {
                    (expired ?? (expired = new List<string>())).Add(pair.Key);
                }
            }
            if (expired != null)
            {
                foreach (string key in expired)
                {
                    Revert(key);
                }
            }
        }

        /// <summary>
        /// Local flashbang. If the LOCAL player is looking towards
        /// <paramref name="worldPos"/> (dot of CharacterData.aimDirection vs the
        /// direction to the flash &gt; 0): full white overlay fading over 2.5s plus an
        /// audio muffle; otherwise half intensity fading over 1s. If there is no
        /// local player, half intensity is used.
        /// </summary>
        public static void FlashbangAt(Vector2 worldPos)
        {
            float intensity = 0.5f;
            float duration = 1f;
            bool facing = false;

            try
            {
                Player local = TargetUtils.LocalPlayer();
                if (local != null && local.data != null)
                {
                    Vector2 aim = local.data.aimDirection;
                    Vector2 toFlash = worldPos - (Vector2)local.transform.position;
                    if (aim.sqrMagnitude > 0.0001f && toFlash.sqrMagnitude > 0.0001f
                        && Vector2.Dot(aim.normalized, toFlash.normalized) > 0f)
                    {
                        intensity = 1f;
                        duration = 2.5f;
                        facing = true;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] FlashbangAt aim check failed: {e}");
            }

            GetComponentOnHost<FlashOverlay>().Trigger(intensity, duration, facing);
        }

        // ---- Effect dispatch -------------------------------------------------------

        private static void OnCountChanged(int effectId, int newCount, int oldCount)
        {
            switch (effectId)
            {
                case ContrastDown:
                case ContrastUp:
                case Grayscale:
                    UpdateColorGrading();
                    break;
                case ShakeUp:
                    UpdateShake(newCount);
                    break;
                case VolumeUp:
                    UpdateVolume(newCount, oldCount);
                    break;
                case Windowed:
                    UpdateWindowed(newCount, oldCount);
                    break;
                case GibberishLanguage:
                    UpdateGibberish(newCount);
                    break;
                case HalfRes:
                    UpdateHalfRes(newCount, oldCount);
                    break;
                case Rotate15:
                    UpdateRotation(newCount);
                    break;
                default:
                    Debug.Log($"[Warcrimes] ClientFx: unknown effectId {effectId}");
                    break;
            }
        }

        private static T GetComponentOnHost<T>() where T : Component
        {
            FxHost host = FxHost.Instance;
            if (host == null)
            {
                return null;
            }
            T comp = host.GetComponent<T>();
            if (comp == null)
            {
                comp = host.gameObject.AddComponent<T>();
            }
            return comp;
        }

        private static Camera CurrentCamera()
        {
            if (MainCam.instance != null && MainCam.instance.cam != null)
            {
                return MainCam.instance.cam;
            }
            return Camera.main;
        }

        // ---- Color grading (ContrastDown / ContrastUp / Grayscale) ------------------
        // Implemented via PostProcessManager.instance.QuickVolume(layer, 1000f, colorGrading)
        // — a global PostProcessVolume on a layer taken from the game camera's
        // PostProcessLayer.volumeLayer mask, so the game's own PostProcessLayer picks
        // it up. Contrast: -50 per ContrastDown stack, +50 per ContrastUp stack
        // (clamped to ±100); Grayscale: saturation -100.

        private static PostProcessVolume ppVolume;
        private static ColorGrading ppGrading;

        private static int FindPostProcessLayerIndex()
        {
            try
            {
                Camera cam = CurrentCamera();
                if (cam != null)
                {
                    PostProcessLayer layer = cam.GetComponent<PostProcessLayer>();
                    if (layer != null)
                    {
                        int mask = layer.volumeLayer.value;
                        for (int i = 31; i >= 0; i--)
                        {
                            if ((mask & (1 << i)) != 0)
                            {
                                return i;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] FindPostProcessLayerIndex failed: {e}");
            }
            return 0; // Default layer fallback
        }

        private static void EnsurePostProcessVolume()
        {
            if (ppVolume != null)
            {
                return;
            }
            ppGrading = ScriptableObject.CreateInstance<ColorGrading>();
            ppGrading.enabled.Override(true);
            ppGrading.contrast.Override(0f);
            ppGrading.saturation.Override(0f);
            ppVolume = PostProcessManager.instance.QuickVolume(FindPostProcessLayerIndex(), 1000f, ppGrading);
            ppVolume.isGlobal = true;
            UnityEngine.Object.DontDestroyOnLoad(ppVolume.gameObject);
        }

        private static void UpdateColorGrading()
        {
            int down = CountOf(ContrastDown);
            int up = CountOf(ContrastUp);
            int gray = CountOf(Grayscale);

            if (down == 0 && up == 0 && gray == 0)
            {
                if (ppVolume != null)
                {
                    ppGrading.contrast.value = 0f;
                    ppGrading.saturation.value = 0f;
                    ppVolume.enabled = false;
                }
                return;
            }

            EnsurePostProcessVolume();
            ppVolume.enabled = true;
            ppGrading.contrast.value = Mathf.Clamp(50f * up - 50f * down, -100f, 100f);
            ppGrading.saturation.value = gray > 0 ? -100f : 0f;
        }

        // ---- ShakeUp -----------------------------------------------------------------
        // Implemented as a ContinuousShake MonoBehaviour on the FxHost that offsets the
        // main camera (MainCam.instance.cam, fallback Camera.main) by a random vector
        // each LateUpdate, subtracting the previous frame's offset first so it never
        // drifts. 0.25 world units per stack. (Screenshaker.shakeforce only scales
        // event-driven game-feel kicks, so a continuous shake is more reliable here.)

        private static void UpdateShake(int count)
        {
            ContinuousShake shake = GetComponentOnHost<ContinuousShake>();
            if (shake == null)
            {
                return;
            }
            shake.Intensity = 0.25f * count;
            shake.enabled = count > 0;
        }

        // ---- VolumeUp ------------------------------------------------------------------
        // Doubles the game master volume via Optionshandler.instance.SetVolMaster
        // (vol_Master captured before the first stack; x2 per stack, capped at 4x).
        // NOTE: the options slider normally lives in 0..1, so if the user already
        // plays at full volume the audible gain may be limited by the engine — this
        // is the documented best approximation. Fallback when Optionshandler is
        // missing: AudioListener.volume (clamped to 1 by Unity).

        private static float originalMasterVolume;
        private static bool masterVolumeCaptured;

        private static void UpdateVolume(int newCount, int oldCount)
        {
            Optionshandler options = Optionshandler.instance;

            if (newCount > 0)
            {
                if (!masterVolumeCaptured)
                {
                    // vol_Master is a static field on Optionshandler.
                    originalMasterVolume = options != null ? Optionshandler.vol_Master : AudioListener.volume;
                    masterVolumeCaptured = true;
                }
                float target = Mathf.Min(originalMasterVolume * Mathf.Pow(2f, newCount), originalMasterVolume * 4f);
                if (options != null)
                {
                    options.SetVolMaster(target);
                }
                else
                {
                    AudioListener.volume = Mathf.Clamp01(target);
                }
            }
            else if (masterVolumeCaptured)
            {
                if (options != null)
                {
                    options.SetVolMaster(originalMasterVolume);
                }
                else
                {
                    AudioListener.volume = Mathf.Clamp01(originalMasterVolume);
                }
                masterVolumeCaptured = false;
            }
        }

        // ---- Windowed --------------------------------------------------------------------
        // Captures Screen.width/height/fullScreenMode before the first stack, then
        // forces windowed mode at half the desktop resolution. Reverting the last
        // stack restores the captured resolution and fullscreen mode.

        private static int windowedPrevWidth;
        private static int windowedPrevHeight;
        private static FullScreenMode windowedPrevMode;
        private static bool windowedCaptured;

        private static void UpdateWindowed(int newCount, int oldCount)
        {
            if (newCount > 0 && oldCount == 0)
            {
                if (!windowedCaptured)
                {
                    windowedPrevWidth = Screen.width;
                    windowedPrevHeight = Screen.height;
                    windowedPrevMode = Screen.fullScreenMode;
                    windowedCaptured = true;
                }
                Screen.SetResolution(
                    Mathf.Max(320, Display.main.systemWidth / 2),
                    Mathf.Max(240, Display.main.systemHeight / 2),
                    false);
            }
            else if (newCount == 0 && windowedCaptured)
            {
                Screen.SetResolution(windowedPrevWidth, windowedPrevHeight, windowedPrevMode);
                windowedCaptured = false;
            }
        }

        // ---- HalfRes ------------------------------------------------------------------------
        // Halves the current resolution, keeping the current fullscreen mode.
        // Captured/restored independently from Windowed; only the first stack
        // halves (no quarter-res stacking), the last revert restores.

        private static int halfResPrevWidth;
        private static int halfResPrevHeight;
        private static FullScreenMode halfResPrevMode;
        private static bool halfResCaptured;

        private static void UpdateHalfRes(int newCount, int oldCount)
        {
            if (newCount > 0 && oldCount == 0)
            {
                if (!halfResCaptured)
                {
                    halfResPrevWidth = Screen.width;
                    halfResPrevHeight = Screen.height;
                    halfResPrevMode = Screen.fullScreenMode;
                    halfResCaptured = true;
                }
                Screen.SetResolution(
                    Mathf.Max(320, halfResPrevWidth / 2),
                    Mathf.Max(240, halfResPrevHeight / 2),
                    halfResPrevMode);
            }
            else if (newCount == 0 && halfResCaptured)
            {
                Screen.SetResolution(halfResPrevWidth, halfResPrevHeight, halfResPrevMode);
                halfResCaptured = false;
            }
        }

        // ---- Rotate15 ------------------------------------------------------------------------
        // CameraTilt MonoBehaviour on the FxHost enforces, every LateUpdate,
        // rotation = originalRotation * Euler(0, 0, 15° * stackCount) on the current
        // main camera (original captured per camera transform). Disabling restores.

        private static void UpdateRotation(int count)
        {
            CameraTilt tilt = GetComponentOnHost<CameraTilt>();
            if (tilt == null)
            {
                return;
            }
            tilt.StackCount = count;
            tilt.enabled = count > 0;
        }

        // ---- GibberishLanguage --------------------------------------------------------------
        // GibberishScrambler MonoBehaviour: every 2s it sweeps up to 200 TMP_Text
        // objects and remaps latin letters to cyrillic lookalikes (idempotent table,
        // rich-text tags are skipped). Reverting just stops the sweep — texts refresh
        // naturally as the UI updates.

        private static void UpdateGibberish(int count)
        {
            GibberishScrambler scrambler = GetComponentOnHost<GibberishScrambler>();
            if (scrambler == null)
            {
                return;
            }
            scrambler.enabled = count > 0;
        }

        // ---- Effect components -----------------------------------------------------------

        internal static Camera EffectCamera() => CurrentCamera();
    }

    /// <summary>Adds a small random offset to the main camera every LateUpdate (drift-free).</summary>
    internal class ContinuousShake : MonoBehaviour
    {
        public float Intensity;

        private Transform target;
        private Vector3 lastOffset;

        private void LateUpdate()
        {
            Camera cam = ClientFx.EffectCamera();
            if (cam == null)
            {
                target = null;
                return;
            }

            Transform t = cam.transform;
            if (t != target)
            {
                target = t;
                lastOffset = Vector3.zero;
            }

            t.position -= lastOffset;
            lastOffset = (Vector3)(UnityEngine.Random.insideUnitCircle * Intensity);
            t.position += lastOffset;
        }

        private void OnDisable()
        {
            if (target != null)
            {
                target.position -= lastOffset;
            }
            lastOffset = Vector3.zero;
            target = null;
        }
    }

    /// <summary>Enforces a Z tilt of 15° per stack on the main camera every LateUpdate.</summary>
    internal class CameraTilt : MonoBehaviour
    {
        public int StackCount;

        private Transform target;
        private Quaternion original;

        private void LateUpdate()
        {
            Camera cam = ClientFx.EffectCamera();
            if (cam == null)
            {
                target = null;
                return;
            }

            Transform t = cam.transform;
            if (t != target)
            {
                target = t;
                original = t.rotation;
            }

            t.rotation = original * Quaternion.Euler(0f, 0f, 15f * StackCount);
        }

        private void OnDisable()
        {
            if (target != null)
            {
                target.rotation = original;
            }
            target = null;
        }
    }

    /// <summary>
    /// Periodically rewrites visible TMP_Text characters with cyrillic lookalikes.
    /// Cheap: one sweep every 2 seconds, max 200 texts, rich-text tags untouched,
    /// mapping is idempotent so repeated sweeps don't degrade further.
    /// </summary>
    internal class GibberishScrambler : MonoBehaviour
    {
        private const float SweepInterval = 2f;
        private const int MaxTextsPerSweep = 200;

        private static readonly Dictionary<char, char> Map = new Dictionary<char, char>
        {
            { 'a', 'а' }, { 'b', 'б' }, { 'c', 'с' }, { 'd', 'д' }, { 'e', 'е' },
            { 'f', 'ф' }, { 'g', 'г' }, { 'i', 'і' }, { 'j', 'ј' }, { 'k', 'к' },
            { 'l', 'л' }, { 'm', 'м' }, { 'n', 'п' }, { 'o', 'о' }, { 'p', 'р' },
            { 'r', 'г' }, { 's', 'ѕ' }, { 't', 'т' }, { 'u', 'ц' }, { 'v', 'ѵ' },
            { 'w', 'ш' }, { 'x', 'х' }, { 'y', 'у' }, { 'z', 'з' },
            { 'A', 'А' }, { 'B', 'В' }, { 'C', 'С' }, { 'D', 'Д' }, { 'E', 'Е' },
            { 'F', 'Ф' }, { 'G', 'Г' }, { 'H', 'Н' }, { 'I', 'І' }, { 'J', 'Ј' },
            { 'K', 'К' }, { 'L', 'Л' }, { 'M', 'М' }, { 'N', 'И' }, { 'O', 'О' },
            { 'P', 'Р' }, { 'R', 'Я' }, { 'S', 'Ѕ' }, { 'T', 'Т' }, { 'U', 'Ц' },
            { 'V', 'Ѵ' }, { 'W', 'Ш' }, { 'X', 'Х' }, { 'Y', 'У' }, { 'Z', 'З' }
        };

        private float nextSweep;

        private void OnEnable()
        {
            nextSweep = 0f;
        }

        private void Update()
        {
            if (Time.unscaledTime < nextSweep)
            {
                return;
            }
            nextSweep = Time.unscaledTime + SweepInterval;

            try
            {
                Sweep();
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] Gibberish sweep failed: {e}");
            }
        }

        private void Sweep()
        {
            TMP_Text[] texts = FindObjectsOfType<TMP_Text>();
            int limit = Mathf.Min(texts.Length, MaxTextsPerSweep);
            for (int i = 0; i < limit; i++)
            {
                TMP_Text text = texts[i];
                if (text == null)
                {
                    continue;
                }
                string s = text.text;
                if (string.IsNullOrEmpty(s))
                {
                    continue;
                }

                char[] chars = s.ToCharArray();
                bool changed = false;
                bool inTag = false;
                for (int c = 0; c < chars.Length; c++)
                {
                    char ch = chars[c];
                    if (ch == '<')
                    {
                        inTag = true;
                        continue;
                    }
                    if (ch == '>')
                    {
                        inTag = false;
                        continue;
                    }
                    if (inTag)
                    {
                        continue;
                    }
                    if (Map.TryGetValue(ch, out char repl))
                    {
                        chars[c] = repl;
                        changed = true;
                    }
                }

                if (changed)
                {
                    text.text = new string(chars);
                }
            }
        }
    }

    /// <summary>
    /// Fullscreen white IMGUI overlay with linear alpha fade, plus an audio muffle
    /// (AudioListener.volume dip restored over the fade) when fully flashed.
    /// </summary>
    internal class FlashOverlay : MonoBehaviour
    {
        private float intensity;
        private float duration;
        private float startTime = -1000f;
        private bool muffle;
        private float preMuffleVolume = 1f;
        private bool muffleActive;

        public void Trigger(float intensity, float duration, bool withAudioMuffle)
        {
            this.intensity = Mathf.Clamp01(intensity);
            this.duration = Mathf.Max(0.1f, duration);
            startTime = Time.unscaledTime;
            if (withAudioMuffle && !muffleActive)
            {
                preMuffleVolume = AudioListener.volume;
                muffleActive = true;
            }
            muffle = withAudioMuffle;
        }

        private float CurrentAlpha()
        {
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed < 0f || elapsed >= duration)
            {
                return 0f;
            }
            return intensity * (1f - elapsed / duration);
        }

        private void Update()
        {
            if (!muffleActive)
            {
                return;
            }
            float elapsed = Time.unscaledTime - startTime;
            if (!muffle || elapsed >= duration)
            {
                AudioListener.volume = preMuffleVolume;
                muffleActive = false;
                return;
            }
            // Dip to 25% and recover linearly over the flash duration.
            float frac = Mathf.Clamp01(elapsed / duration);
            AudioListener.volume = preMuffleVolume * Mathf.Lerp(0.25f, 1f, frac);
        }

        private void OnGUI()
        {
            float alpha = CurrentAlpha();
            if (alpha <= 0f)
            {
                return;
            }
            GUI.depth = -10000;
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = prev;
        }
    }
}
