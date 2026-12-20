namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an ability score.
    /// </summary>
    internal class AbilityScore : IComparable<AbilityScore>
    {
        /// <summary>
        /// Gets or set the value of the ability score.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets a flag that determines if charatcer has the ability.
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="AbilityScore" /> class.
        /// </summary>
        public AbilityScore()
        {
            Value = 10;
            Enabled = true;
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="AbilityScore" /> class by cloning the specified <see cref="AbilityScore" /> object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public AbilityScore(AbilityScore clone)
        {
            Value = clone.Value;
            Enabled = clone.Enabled;
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="AbilityScore" /> class with the specifed values.
        /// </summary>
        /// <param name="value">The ability score value.</param>
        /// <param name="enabled">A flag that determines if the character has the ability score.</param>
        public AbilityScore(int value, bool enabled)
        {
            Value = value;
            Enabled = enabled;
        }

        public int CompareTo(AbilityScore? other)
        {
            if(other == null)
                return 0;

            if (Value < other.Value)
                return -1;

            if (Value > other.Value)
                return 1;

            return 0;
        }
    }
}
