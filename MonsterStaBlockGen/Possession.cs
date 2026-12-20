namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an item that the character possesses.
    /// </summary>
    internal class Possession
    {
        /// <summary>
        /// Gets or sets the name of the item.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies if the item is listed in the Combat Gear section.
        /// </summary>
        public bool CombatGear { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies if the item is a magic item.
        /// </summary>
        public bool MagicItem { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="Possession" /> class.
        /// </summary>
        public Possession()
        {
            Name = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="Possession" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Possession(Possession clone)
        {
            Name = clone.Name;
            CombatGear = clone.CombatGear;
            MagicItem = clone.MagicItem;
        }
    }
}
