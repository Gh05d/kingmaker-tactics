namespace KingmakerTactics.Engine {
    /// <summary>
    /// Pure maths behind the MobilityMinusCMD and IntimidateMinusDC conditions. The game passes
    /// a skill check when d20 + skill >= DC + difficulty adjustment (RuleSkillCheck, KM IL), so a
    /// margin of -10 means a rolled 10 is enough.
    /// </summary>
    internal static class SkillMargin {
        /// <summary>DC of the Demoralize action (also Dazzling Display): 10 + level + Wisdom bonus.</summary>
        internal static int DemoralizeDc(int targetLevel, int targetWisdomBonus) {
            return 10 + targetLevel + targetWisdomBonus;
        }

        internal static int Margin(int skill, int dc, int difficultyAdjustment) {
            return skill - (dc + difficultyAdjustment);
        }
    }
}
