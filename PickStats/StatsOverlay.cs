using System.Collections.Generic;
using UnityEngine;

namespace PickStats
{
    public class StatsOverlay : MonoBehaviour
    {
        public bool Visible = false;

        private GUIStyle _titleStyle;
        private GUIStyle _labelStyle;
        private bool _stylesReady = false;

        private void EnsureStyles()
        {
            if (_stylesReady) return;

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };
            _titleStyle.normal.textColor = Color.white;

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                alignment = TextAnchor.MiddleLeft,
            };
            _labelStyle.normal.textColor = Color.white;

            _stylesReady = true;
        }

        private static Player FindLocalPlayer()
        {
            try
            {
                var pm = PlayerManager.instance;
                if (pm == null || pm.players == null || pm.players.Count == 0) return null;

                foreach (var p in pm.players)
                {
                    if (p == null || p.data == null) continue;
                    var view = p.data.view;
                    if (view != null && view.IsMine) return p;
                }

                // Fallback (e.g. offline / local sandbox): first valid player.
                foreach (var p in pm.players)
                {
                    if (p != null && p.data != null) return p;
                }
            }
            catch { }

            return null;
        }

        private void OnGUI()
        {
            if (!Visible) return;

            var player = FindLocalPlayer();
            if (player == null || player.data == null) return;

            EnsureStyles();

            const float x = 10f;
            const float y = 10f;
            const float w = 230f;
            const float h = 420f;

            GUI.Box(new Rect(x, y, w, h), GUIContent.none);
            GUI.Label(new Rect(x, y + 8f, w, 22f), "Your Stats", _titleStyle);

            var rows = new List<KeyValuePair<string, string>>();
            CollectStats(player, rows);

            float rowY = y + 38f;
            const float rowH = 26f;
            const float pad = 12f;
            const float labelW = 120f;
            const float valueW = w - labelW - pad * 2f;

            foreach (var row in rows)
            {
                GUI.Label(new Rect(x + pad, rowY, labelW, rowH), row.Key, _labelStyle);
                GUI.Label(new Rect(x + pad + labelW, rowY, valueW, rowH), row.Value, _labelStyle);
                rowY += rowH;
            }
        }

        private static void CollectStats(Player player, List<KeyValuePair<string, string>> rows)
        {
            var data = player.data;
            CharacterStatModifiers stats = null;
            Gun gun = null;
            Block block = null;

            try { stats = data.stats; } catch { }
            try { gun = data.weaponHandler != null ? data.weaponHandler.gun : null; } catch { }
            try { block = data.block; } catch { }

            // Health
            TryAdd(rows, "Max HP", () => data.maxHealth.ToString("0"));

            // Gun-based offensive stats (most are multipliers, base 1.0)
            if (gun != null)
            {
                TryAdd(rows, "Damage", () => Pct(gun.damage));
                TryAdd(rows, "Attack speed", () => Pct(gun.attackSpeed) + " time");
                TryAdd(rows, "Reload time", () => Pct(gun.reloadTime));
                TryAdd(rows, "Bullets", () => gun.numberOfProjectiles.ToString());
                TryAdd(rows, "Bursts", () => gun.bursts.ToString());
                TryAdd(rows, "Bullet speed", () => Pct(gun.projectileSpeed));
            }

            // Block
            if (block != null)
            {
                TryAdd(rows, "Block CD", () => block.cooldown.ToString("0.0") + "s");
            }

            // Movement / survivability from stat modifiers
            if (stats != null)
            {
                TryAdd(rows, "Move speed", () => Pct(stats.movementSpeed));
                TryAdd(rows, "Jumps", () => stats.numberOfJumps.ToString());
                TryAdd(rows, "Jump power", () => Pct(stats.jump));
                TryAdd(rows, "Regen", () => stats.regen.ToString("0.##") + "/s");
                TryAdd(rows, "Lifesteal", () => Pct(stats.lifeSteal));
                TryAdd(rows, "Size", () => Pct(stats.sizeMultiplier));
                TryAdd(rows, "Gravity", () => Pct(stats.gravity));
            }
        }

        private static string Pct(float multiplier)
        {
            return Mathf.RoundToInt(multiplier * 100f) + "%";
        }

        private static void TryAdd(List<KeyValuePair<string, string>> rows, string label, System.Func<string> getter)
        {
            try
            {
                rows.Add(new KeyValuePair<string, string>(label, getter()));
            }
            catch { }
        }
    }
}
