namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a spell level.
    /// </summary>
    internal class SpellLevel
    {
        private List<SpellSlot> slots;

        /// <summary>
        /// Gets or sets the spell level.
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// Gets or sets the spells per day.
        /// </summary>
        public int SpellsPerDay { get; set; }

        /// <summary>
        /// Gets or sets the spell slots available.
        /// </summary>
        public List<SpellSlot> SpellSlots
        {
            get
            {
                return slots;
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellLevel"/> class.
        /// </summary>
        public SpellLevel()
        {
            slots = new List<SpellSlot>();
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellLevel" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public SpellLevel(SpellLevel clone)
        {
            Level = clone.Level;
            SpellsPerDay = clone.SpellsPerDay;

            slots = new List<SpellSlot>();

            foreach(SpellSlot slot in clone.slots)
            {
                slots.Add(new SpellSlot(slot));
            }
        }
    }
}
