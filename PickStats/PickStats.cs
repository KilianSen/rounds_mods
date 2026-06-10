using System.Collections;
using BepInEx;
using UnboundLib.GameModes;
using UnityEngine;

namespace PickStats
{
    [BepInPlugin(ModId, ModName, ModVersion)]
    [BepInProcess("Rounds.exe")]
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    public class PickStats : BaseUnityPlugin
    {
        public const string ModId = "group.senger.pickstats";
        public const string ModName = "Pick Stats";
        public const string ModVersion = "1.0.0";

        private static StatsOverlay _overlay;

        private void Start()
        {
            var go = new GameObject("PickStats_Overlay");
            DontDestroyOnLoad(go);
            _overlay = go.AddComponent<StatsOverlay>();

            GameModeManager.AddHook(GameModeHooks.HookPickStart, OnPickStart);
            GameModeManager.AddHook(GameModeHooks.HookPickEnd, OnPickEnd);

            Logger.LogInfo($"{ModName} v{ModVersion} initialized.");
        }

        private static IEnumerator OnPickStart(IGameModeHandler gm)
        {
            if (_overlay != null) _overlay.Visible = true;
            yield break;
        }

        private static IEnumerator OnPickEnd(IGameModeHandler gm)
        {
            if (_overlay != null) _overlay.Visible = false;
            yield break;
        }
    }
}
