using UnityEngine;

namespace CursedTrades
{
    /// <summary>
    /// A stable, persistent host object used to start card-effect coroutines.
    /// Created once in the plugin's Start() and kept alive across scenes.
    /// </summary>
    public class ChaosRunner : MonoBehaviour
    {
        public static ChaosRunner Instance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
    }
}
