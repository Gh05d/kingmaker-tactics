using KingmakerTactics.Engine;
using KingmakerTactics.Models;
using Xunit;

namespace KingmakerTactics.Tests {
    public class CooldownPolicyTests {
        [Fact]
        public void DoNothing_ignores_its_stored_cooldown() {
            Assert.False(CooldownPolicy.HasCooldown(ActionType.DoNothing));
            Assert.Equal(0f, CooldownPolicy.CooldownSeconds(ActionType.DoNothing, 1));
            Assert.Equal(0f, CooldownPolicy.CooldownSeconds(ActionType.DoNothing, 5));
        }

        [Theory]
        [InlineData(ActionType.CastSpell)]
        [InlineData(ActionType.AttackTarget)]
        [InlineData(ActionType.ToggleActivatable)]
        [InlineData(ActionType.MoveToTarget)]
        public void every_other_action_waits_six_seconds_per_round(ActionType type) {
            Assert.True(CooldownPolicy.HasCooldown(type));
            Assert.Equal(12f, CooldownPolicy.CooldownSeconds(type, 2));
            Assert.Equal(0f, CooldownPolicy.CooldownSeconds(type, 0));
        }
    }
}
