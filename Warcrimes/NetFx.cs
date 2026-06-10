using UnboundLib;
using UnboundLib.Networking;
using UnityEngine;

namespace Warcrimes
{
    /// <summary>
    /// Networking layer for client-side sabotage effects.
    ///
    /// Senders (call from MASTER CLIENT only — Photon.Pun.PhotonNetwork.IsMasterClient,
    /// which is also true offline/local):
    ///   NetFx.ApplyFx(effectId, targetPlayerID, durationMode, instanceKey)
    ///   NetFx.RevertFx(effectId, targetPlayerID, instanceKey)
    ///   NetFx.Flashbang(worldPos)
    ///
    /// The RPCA_* receivers are static methods marked [UnboundRPC]
    /// (UnboundLib.Networking.UnboundRPC); NetworkingManager.RPC executes them on
    /// EVERY client, including the sender, and also works in offline mode.
    /// Each receiver checks whether the effect concerns THIS machine
    /// (target.data.view.IsMine) before touching ClientFx.
    /// </summary>
    public static class NetFx
    {
        // ---- Senders (master client only) --------------------------------------

        /// <summary>Apply effect <paramref name="effectId"/> to the machine owning targetPlayerID.</summary>
        public static void ApplyFx(int effectId, int targetPlayerID, int durationMode, string instanceKey)
        {
            NetworkingManager.RPC(typeof(NetFx), nameof(RPCA_ApplyFx),
                effectId, targetPlayerID, durationMode, instanceKey);
        }

        /// <summary>Revert one previously applied effect instance on the target's machine.</summary>
        public static void RevertFx(int effectId, int targetPlayerID, string instanceKey)
        {
            NetworkingManager.RPC(typeof(NetFx), nameof(RPCA_RevertFx),
                effectId, targetPlayerID, instanceKey);
        }

        /// <summary>Flashbang every client at a world position (each client decides its own intensity).</summary>
        public static void Flashbang(Vector2 worldPos)
        {
            NetworkingManager.RPC(typeof(NetFx), nameof(RPCA_Flashbang), worldPos.x, worldPos.y);
        }

        // ---- Receivers (run on every client) -----------------------------------

        [UnboundRPC]
        public static void RPCA_ApplyFx(int effectId, int targetPlayerID, int durationMode, string instanceKey)
        {
            Player target = TargetUtils.GetPlayerByID(targetPlayerID);
            if (target != null && target.data != null && target.data.view != null && target.data.view.IsMine)
            {
                ClientFx.Apply(effectId, durationMode, instanceKey);
            }
        }

        [UnboundRPC]
        public static void RPCA_RevertFx(int effectId, int targetPlayerID, string instanceKey)
        {
            Player target = TargetUtils.GetPlayerByID(targetPlayerID);
            if (target != null && target.data != null && target.data.view != null && target.data.view.IsMine)
            {
                ClientFx.Revert(instanceKey);
            }
        }

        [UnboundRPC]
        public static void RPCA_Flashbang(float x, float y)
        {
            ClientFx.FlashbangAt(new Vector2(x, y));
        }
    }
}
