using KingmakerTactics.Engine;
using KingmakerTactics.Models;
using Xunit;

namespace KingmakerTactics.Tests {
    public class HealClassificationTests {
        [Theory]
        [InlineData("CureLightWounds", "Cure Light Wounds", HealEnergyType.Positive)]
        [InlineData("", "Wunden heilen", HealEnergyType.Positive)]
        [InlineData("InflictLightWounds", "", HealEnergyType.Negative)]
        [InlineData("HarmCast", "Harm", HealEnergyType.Negative)]
        [InlineData("CharmPerson", "Charm Person", HealEnergyType.None)]
        [InlineData("Fireball", "Feuerball", HealEnergyType.None)]
        [InlineData(null, null, HealEnergyType.None)]
        public void ClassifyHealByName_uses_both_names(string internalName, string displayName, HealEnergyType expected) {
            Assert.Equal(expected, ActionValidator.ClassifyHealByName(internalName, displayName));
        }
    }
}
