namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a spell like ability.
    /// </summary>
    internal class SpellLikeAbility
    {
        /// <summary>
        /// Gets or sets the name of the ability.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the attack bonus.
        /// </summary>
        public string Attack { get; set; }

        /// <summary>
        /// Gets or sets the save DC.
        /// </summary>
        public string DC { get; set; }

        /// <summary>
        /// Gets or sets the description of the ability.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the caster level of the ability.
        /// </summary>
        public string CasterLevel { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellLikeAbility"/> class.
        /// </summary>
        public SpellLikeAbility()
        {
            Name = "";
            Attack = "";
            DC = "";
            CasterLevel = "";
            Description = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellLikeAbility" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object to clone.</param>
        public SpellLikeAbility(SpellLikeAbility clone)
        {
            Name = clone.Name;
            Attack = clone.Attack;
            DC = clone.DC;
            CasterLevel= clone.CasterLevel;
            Description = clone.Description;
        }
    }
}
