using KingmakerTactics.Engine;
using KingmakerTactics.Models;
using Xunit;

namespace KingmakerTactics.Tests {
    public class SkillMarginTests {
        [Fact]
        public void Enum_indices_are_pinned_because_presets_persist_numeric_values() {
            Assert.Equal(36, (int)ConditionProperty.MobilityMinusCMD);
            Assert.Equal(37, (int)ConditionProperty.IntimidateMinusDC);
        }

        [Fact]
        public void Demoralize_dc_is_ten_plus_level_plus_wisdom_bonus() {
            Assert.Equal(17, SkillMargin.DemoralizeDc(5, 2));
            Assert.Equal(12, SkillMargin.DemoralizeDc(4, -2));
        }

        [Fact]
        public void Margin_subtracts_dc_and_difficulty_adjustment() {
            Assert.Equal(-10, SkillMargin.Margin(12, 22, 0));
            Assert.Equal(-14, SkillMargin.Margin(12, 22, 4));
            Assert.Equal(-6, SkillMargin.Margin(12, 22, -4));
        }

        // The game passes a check when d20 + skill >= DC, so ">= -10" must mean
        // "a rolled 10 is enough", the reading the tooltip promises.
        [Theory]
        [InlineData(12, 22, true)]
        [InlineData(11, 22, false)]
        public void Margin_of_minus_ten_means_a_rolled_ten_passes(int skill, int dc, bool passes) {
            Assert.Equal(passes, 10 + skill >= dc);
            Assert.Equal(passes, SkillMargin.Margin(skill, dc, 0) >= -10);
        }
    }
}
