using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using UnboundLib.Cards;
using UnityEngine;

namespace CursedTrades
{
    [BepInPlugin("group.senger.cursedtrades", "Cursed Trades", "1.0.0")]
    [BepInProcess("Rounds.exe")]
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    public class CursedTradesPlugin : BaseUnityPlugin
    {
        private void Start()
        {
            // Stable, persistent host for card-effect coroutines.
            GameObject runnerGo = new GameObject("CursedTrades_ChaosRunner");
            DontDestroyOnLoad(runnerGo);
            runnerGo.AddComponent<ChaosRunner>();

            int count = 0;

            MethodInfo buildCard = typeof(CustomCard).GetMethod(
                "BuildCard",
                BindingFlags.Public | BindingFlags.Static,
                null,
                Type.EmptyTypes,
                null);

            if (buildCard == null)
            {
                Logger.LogError("Cursed Trades: could not find CustomCard.BuildCard<T>()");
                return;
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
                    Logger.LogError($"Cursed Trades: failed to register {t.FullName}: {e}");
                }
            }

            Logger.LogInfo($"Cursed Trades: registered {count} cards");
        }
    }
}
