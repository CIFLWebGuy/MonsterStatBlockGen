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

        /// <summary>
        /// Initalizes an instance of the <see cref="Feat" /> class.
        /// </summary>
        public Feat()
        {
            Name = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="Feat" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Feat(Feat clone)
        {
            Name = clone.Name;
            BonusFeat = clone.BonusFeat;
        }
    }
}
