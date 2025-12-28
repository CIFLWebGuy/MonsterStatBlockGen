namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a spell slot.
    /// </summary>
    internal class SpellSlot
    {
        /// <summary>
        /// Gets or sets the name of the spell.
        /// </summary>
        public string SpellName { get; set; }

        /// <summary>
        /// Gets or sets the attack bonus of the spell.
        /// </summary>
        public string Attack { get; set; }

        /// <summary>
        /// Gets or sets the save DC.
        /// </summary>
        public string DC { get; set; }

        /// <summary>
        /// Gets or sets a value that speficies if this is a domain spell.
        /// </summary>
        public bool DomainSpell { get; set; }

        /// <summary>
        /// Gets or sets the caster level of the spell.
        /// </summary>
        public string CasterLevel { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellSlot" /> class.
        /// </summary>
        public SpellSlot()
        {
            SpellName = "";
            Attack = "";
            DC = "";
            CasterLevel = "";
            DomainSpell = false;
        }
    }
}
