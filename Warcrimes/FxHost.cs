using UnityEngine;

namespace Warcrimes
{
    /// <summary>
    /// Persistent MonoBehaviour singleton created by WarcrimesPlugin.Start().
    /// Used as a coroutine host (it never gets destroyed on scene loads) and as
    /// the GameObject that client-side effect components (shake, tilt, overlay,
    /// gibberish scrambler) are attached to.
    /// </summary>
    public class FxHost : MonoBehaviour
    {
        public static FxHost Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }
    }
}
