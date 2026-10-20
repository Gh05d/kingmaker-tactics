using HarmonyLib;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Items;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules;
using Kingmaker.UnitLogic.Mechanics.Components;

namespace KingmakerTactics.Engine {
    /// <summary>
    /// Asks the game for an attack bonus against a target without attacking. In Kingmaker
    /// AddTargetBeforeAttackRollTrigger ("when attacked, do X to the attacker") already runs its
    /// actions while RuleCalculateAttackBonus is computed (IL; Wrath waits for RuleAttackRoll), so
    /// a plain query would fire those effects on the party. The patch mutes it for our query only.
    /// </summary>
    internal static class AttackBonusProbe {
        static bool probing;

        internal static int Calculate(UnitEntityData attacker, UnitEntityData target, ItemEntityWeapon weapon) {
            probing = true;
            try {
                return Rulebook.Trigger(new RuleCalculateAttackBonus(attacker, target, weapon, 0)).Result;
            } finally {
                probing = false;
            }
        }

        [HarmonyPatch(typeof(AddTargetBeforeAttackRollTrigger), nameof(AddTargetBeforeAttackRollTrigger.OnEventAboutToTrigger),
            new[] { typeof(RuleCalculateAttackBonus) })]
        static class MuteTriggerWhileProbing {
            static bool Prefix() => !probing;
        }
    }
}
