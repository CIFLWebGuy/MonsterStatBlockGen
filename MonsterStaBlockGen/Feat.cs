namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a feat
    /// </summary>
    internal class Feat
    {
        /// <summary>
        /// Gets or sets the name of the feat.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value that determines if the feat is a bonus feat.
        /// </summary>
        public bool BonusFeat { get; set; }

        public Feat()
        {
            Name = "";
        }
    }
}
