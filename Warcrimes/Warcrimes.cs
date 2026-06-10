using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using BepInEx;
using UnboundLib.Cards;
using UnboundLib.GameModes;
using UnityEngine;

namespace Warcrimes
{
    /// <summary>
    /// Warcrimes — sabotage cards that mess with OPPONENTS' game clients.
    ///
    /// Foundation responsibilities:
    ///  - Host GameObject (FxHost) for coroutines and client-side effect components.
    ///  - Auto-registration of every non-abstract CustomCard subclass in this assembly.
    ///  - Round-start hook feeding ClientFx (ThreeRounds duration bookkeeping).
    /// </summary>
    [BepInPlugin(ModId, ModName, Version)]
    [BepInProcess("Rounds.exe")]
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    public class WarcrimesPlugin : BaseUnityPlugin
    {
        public const string ModId = "group.senger.warcrimes";
        public const string ModName = "Warcrimes";
        public const string Version = "1.0.0";

        private void Start()
        {
            // Stable, persistent host for coroutines and client-side effect components.
            GameObject hostGo = new GameObject("Warcrimes_FxHost");
            DontDestroyOnLoad(hostGo);
            hostGo.AddComponent<FxHost>();

            // ThreeRounds effect instances count down on every round start.
            GameModeManager.AddHook(GameModeHooks.HookRoundStart, OnRoundStartHook);

            int count = RegisterAllCards();
            Logger.LogInfo($"Warcrimes: registered {count} cards");
        }

        private static IEnumerator OnRoundStartHook(IGameModeHandler gm)
        {
            try
            {
                ClientFx.OnRoundStart();
            }
            catch (Exception e)
            {
                Debug.Log($"[Warcrimes] OnRoundStart hook failed: {e}");
            }
            yield break;
        }

        private int RegisterAllCards()
        {
            int count = 0;

            MethodInfo buildCard = typeof(CustomCard).GetMethod(
                "BuildCard",
                BindingFlags.Public | BindingFlags.Static,
                null,
                Type.EmptyTypes,
                null);

            if (buildCard == null)
            {
                Logger.LogError("Warcrimes: could not find CustomCard.BuildCard<T>()");
                return 0;
            }

            Type cardBase = typeof(CustomCard);
            Type[] types;
            try
            {
                types = Assembly.GetExecutingAssembly().GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
            }

            foreach (Type t in types)
            {
                if (t == null || t.IsAbstract || !cardBase.IsAssignableFrom(t))
                {
                    continue;
                }

                try
                {
                    MethodInfo generic = buildCard.MakeGenericMethod(t);
                    generic.Invoke(null, null);
                    count++;
                }
                catch (Exception e)
                {
                    Logger.LogError($"Warcrimes: failed to register {t.FullName}: {e}");
                }
            }

            return count;
        }
    }
}
