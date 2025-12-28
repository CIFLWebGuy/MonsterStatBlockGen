namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an ability score.
    /// </summary>
    internal class AbilityScore
    {
        /// <summary>
        /// Gets or set the value of the ability score.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets a flag that determines if charatcer has the ability.
        /// </summary>
        public bool Enabled { get; set; }

        public AbilityScore()
        {
            Value = 10;
            Enabled = true;
        }
    }
}
