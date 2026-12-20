namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a spellcasting class
    /// </summary>
    internal class SpellcastingClass
    {
        private SpellLevel[] levels;
        private ClericDomain[] domains;

        /// <summary>
        /// Gets or sets the name of the spellcasting class.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the caster level of the class.
        /// </summary>
        public int CasterLevel { get; set; }

        /// <summary>
        /// Gets or sets the spell penetration DC.
        /// </summary>
        public int SpellPen { get; set; }

        /// <summary>
        /// Gets or sets the spell failure pct.
        /// </summary>
        public int SpellFail { get; set; }

        /// <summary>
        /// Gets or sets the a value that determines how the character prepares spells.
        /// </summary>
        public bool PreparesSpells { get; set; }

        /// <summary>
        /// Gets or sets a value that determines if the class provides domains.
        /// </summary>
        public bool HasDomians { get; set; }

        /// <summary>
        /// Gets or sets the name of the deity that grants the character's domains.
        /// </summary>
        public string Deity { get; set; }

        /// <summary>
        /// Gets the spell levels the class has.
        /// </summary>
        public SpellLevel[] SpellLevels
        {
            get
            {
                return levels;
            }
        }

        /// <summary>
        /// Gets the list of cleric domains.
        /// </summary>
        public ClericDomain[] Domains
        {
            get
            {
                return domains;
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellcastingClass"/> class.
        /// </summary>
        public SpellcastingClass()
        {
            Name = "";
            domains = [new ClericDomain(), new ClericDomain()];
            PreparesSpells = true;
            Deity = "";

            levels = new SpellLevel[10];

            for (int i = 0; i < 10; i++)
            {
                levels[i] = new SpellLevel();
                levels[i].Level = i;
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="SpellcastingClass" /> by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public SpellcastingClass(SpellcastingClass clone)
        {
            Name = clone.Name;
            CasterLevel = clone.CasterLevel;
            SpellPen = clone.SpellPen;
            SpellFail = clone.SpellFail;
            PreparesSpells = clone.PreparesSpells;
            HasDomians = clone.HasDomians;
            Deity = clone.Deity;
            domains = [new ClericDomain(clone.Domains[0]), new ClericDomain(clone.Domains[1])];
            levels = new SpellLevel[10];

            for(int i = 0; i < 10; i++)
            {
                levels[i] = new SpellLevel(clone.SpellLevels[i]);
            }
        }
    }
}
