using KingmakerTactics.Models;

namespace KingmakerTactics.Engine {
    internal static class CooldownPolicy {
        /// <summary>
        /// "Do nothing" has no cooldown: it is a blocker that must hold in every tick its
        /// conditions match. With the default of one round it stopped the rules below it for a
        /// single tick and then let them fire for six seconds. A stored value is ignored.
        /// </summary>
        public static bool HasCooldown(ActionType type) {
            return type != ActionType.DoNothing;
        }

        public static float CooldownSeconds(ActionType type, int rounds) {
            return HasCooldown(type) ? rounds * 6f : 0f;
        }
    }
}
