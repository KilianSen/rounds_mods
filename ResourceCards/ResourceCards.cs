using System;
using System.Linq;
using System.Reflection;
using BepInEx;
using UnboundLib.Cards;
using UnityEngine;

namespace ResourceCards
{
    [BepInPlugin("group.senger.resourcecards", "Resource Cards", "1.0.0")]
    [BepInProcess("Rounds.exe")]
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    public class ResourceCardsPlugin : BaseUnityPlugin
    {
        private void Start()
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
                Logger.LogError("Resource Cards: could not find CustomCard.BuildCard<T>()");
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
                    Logger.LogError($"Resource Cards: failed to register {t.FullName}: {e}");
                }
            }

            Logger.LogInfo($"Resource Cards: registered {count} cards");
        }
    }
}
