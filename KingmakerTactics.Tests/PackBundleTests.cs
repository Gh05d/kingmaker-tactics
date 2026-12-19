using System.Collections.Generic;
using Kingmaker.EntitySystem.Persistence.JsonUtility;
using KingmakerTactics.Models;
using KingmakerTactics.UI;
using Newtonsoft.Json;
using Xunit;

namespace KingmakerTactics.Tests {
    public class PackBundleTests {
        // Kingmaker installs these as JsonConvert.DefaultSettings (DefaultJsonSettings..cctor
        // and Initialize): members without [JsonProperty] are dropped silently.
        static JsonSerializerSettings GameSettings() => new JsonSerializerSettings {
            ContractResolver = new OptInContractResolver(),
            TypeNameHandling = TypeNameHandling.Auto,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects,
            ReferenceLoopHandling = ReferenceLoopHandling.Serialize,
        };

        [Fact]
        public void Bundle_roundtrips_under_the_games_json_settings() {
            var preset = new TacticsRule { Id = "p1", Name = "Heal Ally" };
            preset.ConditionGroups.Add(new ConditionGroup {
                Conditions = new List<Condition> { new Condition { Value = "50" } }
            });
            var bundle = new PackPanel.PackBundle {
                Pack = new TacticsPack { Name = "Healer", PresetIds = new List<string> { "p1" } },
                Presets = new List<TacticsRule> { preset },
            };

            var json = JsonConvert.SerializeObject(bundle, Formatting.Indented, GameSettings());
            var loaded = JsonConvert.DeserializeObject<PackPanel.PackBundle>(json, GameSettings());

            Assert.NotNull(loaded.Pack);
            Assert.Equal("Healer", loaded.Pack.Name);
            Assert.Equal(new[] { "p1" }, loaded.Pack.PresetIds);
            var rule = Assert.Single(loaded.Presets);
            Assert.Equal("p1", rule.Id);
            Assert.Equal("Heal Ally", rule.Name);
            Assert.Equal("50", rule.ConditionGroups[0].Conditions[0].Value);
        }
    }
}
