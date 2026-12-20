namespace MonsterStatBlockGen
{
    /// <summary>
    /// Defines a character
    /// </summary>
    internal class Character : IEquatable<Character>
    {
        private List<Quality> senses;
        private List<Aura> auras;
        private List<Quality> languages;
        private List<string> acMods;
        private List<DRItem> drList;
        private List<string> damageQualities;
        private List<Immunity> immunities;
        private List<string> weaknesses;
        private List<AttackRoutine> attacks;
        private List<string> attackOptions;
        private List<string> specialActions;
        private Dictionary<string, List<SpellLikeAbility>> spellLikeAbilities;
        private List<SpellcastingClass> spellcastingClasses;
        private Dictionary<int, List<string>> spellbook;
        private List<string> specialQualities;
        private List<Feat> feats;
        private List<Skill> skills;
        private List<Possession> possessions;
        private List<AbilityDefinition> abilityDefinitions;

        /// <summary>
        /// Gets or sets the character's name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the CR.
        /// </summary>
        public string CR { get; set; }

        /// <summary>
        /// Gets or sets the race.
        /// </summary>
        public string Race { get; set; }

        /// <summary>
        /// Gets or sets the characters class and level.
        /// </summary>
        public string ClassLevel { get; set; }

        /// <summary>
        /// Gets or sets the character's alignment.
        /// </summary>
        public string Alignment { get; set; }

        /// <summary>
        /// Gets or sets the character's size.
        /// </summary>
        public CreatureSize Size { get; set; }

        /// <summary>
        /// Gets or sets the creature type.
        /// </summary>
        public string CreatureType { get; set; }

        /// <summary>
        /// Gets or sets the subtype.
        /// </summary>
        public string CreatureSubtype { get; set; }

        /// <summary>
        /// Gets or sets the initiative.
        /// </summary>
        public int Init { get; set; }

        /// <summary>
        /// Gets or sets the character's Listen skill modifier.
        /// </summary>
        public int Listen { get; set; }

        /// <summary>
        /// Gets or sets the character's Spot skill modifier.
        /// </summary>
        public int Spot { get; set; }

        /// <summary>
        /// Gets or sets the AC.
        /// </summary>
        public int AC { get; set; }

        /// <summary>
        /// Gets or sets the touch AC.
        /// </summary>
        public int TouchAC { get; set; }

        /// <summary>
        /// Gets or sets the flat-footed AC.
        /// </summary>
        public int FlatFootAC { get; set; }

        /// <summary>
        /// Gets or sets the max HP.
        /// </summary>
        public int HP { get; set; }

        /// <summary>
        /// Gets or sets the total hit dice.
        /// </summary>
        public int HD { get; set; }

        /// <summary>
        /// Gets or sets the spell resistance.
        /// </summary>
        public int SR { get; set; }

        /// <summary>
        /// Gets or sets the Fort save modifier.
        /// </summary>
        public int Fort { get; set; }

        /// <summary>
        /// Gets or sets the Ref save mosifier.
        /// </summary>
        public int Ref { get; set; }

        /// <summary>
        /// Gets or sets the Will save modifier.
        /// </summary>
        public int Will { get; set; }

        /// <summary>
        /// Gets or sets the speed.
        /// </summary>
        public string Speed { get; set; }

        /// <summary>
        /// Gets or sets the base attack bonus.
        /// </summary>
        public int BaseAttack { get; set; }

        /// <summary>
        /// Gets or sets the grapple bonus.
        /// </summary>
        public int Grapple { get; set; }

        /// <summary>
        /// Gets or sets the character's space.
        /// </summary>
        public string Space { get; set; }

        /// <summary>
        /// Gets or sets the character's reach.
        /// </summary>
        public string Reach { get; set; }

        /// <summary>
        /// Gets or sets a value that determines if this character is a monster.
        /// </summary>
        public bool IsMonster { get; set; }

        /// <summary>
        /// Gets or sets the strength score.
        /// </summary>
        public AbilityScore Str { get; set; }

        /// <summary>
        /// Gets or sets the dexterity score.
        /// </summary>
        public AbilityScore Dex { get; set; }

        /// <summary>
        /// Gets or sets the constitution score.
        /// </summary>
        public AbilityScore Con { get; set; }

        /// <summary>
        /// Gets or sets the intelligence score.
        /// </summary>
        public AbilityScore Int { get; set; }

        /// <summary>
        /// Gets or sets the wisdom score.
        /// </summary>
        public AbilityScore Wis { get; set; }

        /// <summary>
        /// Gets or sets the charisma score.
        /// </summary>
        public AbilityScore Cha { get; set; }

        /// <summary>
        /// Gets or sets the caster level for the character's spell-like abilitites.
        /// </summary>
        public int SpellLikeCasterLevel { get; set; }

        public List<string> SpecialActions
        {
            get
            {
                return specialActions;
            }
        }

        /// <summary>
        /// Gets the list of attack routines for the character.
        /// </summary>
        public List<AttackRoutine> Attacks
        {
            get
            {
                return attacks;
            }
        }

        /// <summary>
        /// Gets the sensory special qualities.
        /// </summary>
        public List<Quality> Senses
        {
            get
            {
                return senses;
            }
        }

        /// <summary>
        /// Gets the list of auras affecting the character.
        /// </summary>
        public List<Aura> Auras
        {
            get
            {
                return auras;
            }
        }

        /// <summary>
        /// Gets the list of languages spoken or special ways of communicating..
        /// </summary>
        public List<Quality> Languages
        {
            get
            {
                return languages;
            }
        }

        /// <summary>
        /// Gets the list of AC modifiers.
        /// </summary>
        public List<string> ACModifiers
        {
            get
            {
                return acMods;
            }
        }

        /// <summary>
        /// Gets the list of the damage resistances.
        /// </summary>
        public List<DRItem> DamageResistance
        {
            get
            {
                return drList;
            }
        }

        /// <summary>
        /// Gets he list of the damage qualities.
        /// </summary>
        public List<string> DamageQualities
        {
            get
            {
                return damageQualities;
            }
        }

        /// <summary>
        /// Gets the list of weaknesses.
        /// </summary>
        public List<string> Weaknesses
        {
            get
            {
                return weaknesses;
            }
        }

        /// <summary>
        /// Gets the character's immunities.
        /// </summary>
        public List<Immunity> Immunities
        {
            get
            {
                return immunities;
            }
        }

        /// <summary>
        /// Gets the abilities that can be used to modify an attack.
        /// </summary>
        public List<string> AttackOptions
        {
            get
            {
                return attackOptions;
            }
        }

        /// <summary>
        /// Gets the character's spelllike abilities.
        /// </summary>
        public Dictionary<string, List<SpellLikeAbility>> SpellLikeAbilities
        {
            get
            {
                return spellLikeAbilities;
            }
        }

        /// <summary>
        /// Gets the list of spellcasting classes.
        /// </summary>
        public List<SpellcastingClass> SpellCastingClasses
        {
            get
            {
                return spellcastingClasses;
            }
        }

        /// <summary>
        /// Gets the spells in the spellbook.
        /// </summary>
        public Dictionary<int, List<string>> Spellbook
        {
            get
            {
                return spellbook;
            }
        }

        /// <summary>
        /// Gets the list of special qualities for the character.
        /// </summary>
        public List<string> SpecialQualities
        {
            get
            {
                return specialQualities;
            }
        }

        /// <summary>
        /// Gets the list of feats.
        /// </summary>
        public List<Feat> Feats
        {
            get
            {
                return feats;
            }
        }

        /// <summary>
        /// Gets the list of skills.
        /// </summary>
        public List<Skill> Skills
        {
            get
            {
                return skills;
            }
        }

        /// <summary>
        /// Gets the list of possessions carried by the character.
        /// </summary>
        public List<Possession> Possessions
        {
            get
            {
                return possessions;
            }
        }


        public List<AbilityDefinition> AbilityDescriptions
        {
            get
            {
                return abilityDefinitions;
            }
        }


        /// <summary>
        /// Initalizes an instance of the <see cref="Character" /> class.
        /// </summary>
        public Character()
        {
            senses = new List<Quality>();
            auras = new List<Aura>();
            languages = new List<Quality>();
            acMods = new List<string>();
            drList = new List<DRItem>();
            damageQualities = new List<string>();
            immunities = new List<Immunity>();
            weaknesses = new List<string>();
            attacks = new List<AttackRoutine>();
            attackOptions = new List<string>();
            specialActions = new List<string>();
            spellLikeAbilities = new Dictionary<string, List<SpellLikeAbility>>();
            spellcastingClasses = new List<SpellcastingClass>();
            spellbook = new Dictionary<int, List<string>>();
            specialQualities = new List<string>();
            feats = new List<Feat>();
            skills = new List<Skill>();
            possessions = new List<Possession>();
            abilityDefinitions = new List<AbilityDefinition>();
            Str = new AbilityScore();
            Dex = new AbilityScore();
            Con = new AbilityScore();
            Int = new AbilityScore();
            Wis = new AbilityScore();
            Cha = new AbilityScore();

            Speed = "30 ft. (6 squares)";
            Name = "New Character";
            CR = "";
            Alignment = "N";
            Race = "";
            ClassLevel = "";
            Size = CreatureSize.Medium;
            CreatureType = "";
            CreatureSubtype = "";
            Space = "5";
            Reach = "5";
            HP = 1;
            HD = 1;
            AC = 10;
            TouchAC = 10;
            FlatFootAC = 10;
            SpellLikeCasterLevel = 1;

            for (int i = 0; i < 10; i++)
            {
                spellbook.Add(i, new List<string>());
            }
        }

        /// <summary>
        /// Initalizes a new instance of the <see cref="Character" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The character being cloned.</param>
        public Character(Character clone)
        {
            senses = new List<Quality>();
            auras = new List<Aura>();
            languages = new List<Quality>();
            acMods = new List<string>();
            drList = new List<DRItem>();
            damageQualities = new List<string>();
            immunities = new List<Immunity>();
            weaknesses = new List<string>();
            attacks = new List<AttackRoutine>();
            attackOptions = new List<string>();
            specialActions = new List<string>();
            spellLikeAbilities = new Dictionary<string, List<SpellLikeAbility>>();
            spellcastingClasses = new List<SpellcastingClass>();
            spellbook = new Dictionary<int, List<string>>();
            specialQualities = new List<string>();
            feats = new List<Feat>();
            skills = new List<Skill>();
            possessions = new List<Possession>();
            abilityDefinitions = new List<AbilityDefinition>();

            Name = clone.Name;
            CR = clone.CR;
            Race = clone.Race;
            ClassLevel = clone.ClassLevel;
            Alignment = clone.Alignment;
            Size = clone.Size;
            CreatureType = clone.CreatureType;
            CreatureSubtype = clone.CreatureSubtype;
            Init = clone.Init;
            Listen = clone.Listen;
            Spot = clone.Spot;
            AC = clone.AC;
            TouchAC = clone.TouchAC;
            FlatFootAC = clone.FlatFootAC;
            HP = clone.HP;
            HD = clone.HD;
            SR = clone.SR;
            Fort = clone.Fort;
            Ref = clone.Ref;
            Will = clone.Will;
            Speed = clone.Speed;
            BaseAttack = clone.BaseAttack;
            Grapple = clone.Grapple;
            Space = clone.Space;
            Reach = clone.Reach;
            IsMonster = clone.IsMonster;
            Str = clone.Str;
            Dex = clone.Dex;
            Con = clone.Con;
            Int = clone.Int;
            Wis = clone.Wis;
            Cha = clone.Cha;
            SpellLikeCasterLevel = clone.SpellLikeCasterLevel;

            Str = new AbilityScore(clone.Str);
            Dex = new AbilityScore(clone.Dex);
            Con = new AbilityScore();
            Int = new AbilityScore();
            Wis = new AbilityScore();
            Cha = new AbilityScore();

            foreach (string action in specialActions)
            {
                clone.SpecialActions.Add(action);
            }

            foreach(Aura aura in clone.Auras)
            {
                auras.Add(new Aura(aura));
            }

            foreach(Quality language in clone.Languages)
            {
                languages.Add(new Quality(language));
            }

            foreach(string mod in clone.ACModifiers)
            {
                acMods.Add(mod);
            }

            foreach(DRItem item in clone.DamageResistance)
            {
                drList.Add(new DRItem(item));
            }

            foreach(string quality in clone.DamageQualities)
            {
                damageQualities.Add(quality);
            }

            foreach(Immunity immunity in clone.Immunities)
            {
                immunities.Add(new Immunity(immunity));
            }

            foreach(string weakness in clone.Weaknesses)
            {
                weaknesses.Add(weakness);
            }

            foreach(AttackRoutine routine in clone.Attacks)
            {
                attacks.Add(new AttackRoutine(routine));
            }

            foreach(string option in clone.AttackOptions)
            {
                attackOptions.Add(option);
            }

            foreach(string action in clone.SpecialActions)
            {
                specialActions.Add(action);
            }

            foreach(var item in clone.SpellLikeAbilities)
            {
                List<SpellLikeAbility> abilitiyList = new List<SpellLikeAbility>();

                foreach(var ability in item.Value)
                {
                    abilitiyList.Add(new SpellLikeAbility(ability));
                }

                spellLikeAbilities.Add(item.Key, abilitiyList);
            }

            foreach(SpellcastingClass item in clone.SpellCastingClasses)
            {
                spellcastingClasses.Add(new SpellcastingClass(item));
            }

            foreach(var item in clone.Spellbook)
            {
                List<string> spells = [.. item.Value];
                spellbook.Add(item.Key, spells);
            }

            foreach(string quality in clone.SpecialQualities)
            {
                specialQualities.Add(quality);
            }

            foreach(Feat feat in clone.Feats)
            {
                feats.Add(new Feat(feat));
            }

            foreach(Skill skill in clone.Skills)
            {
                skills.Add(new Skill(skill));
            }

            foreach(Possession item in clone.Possessions)
            {
                possessions.Add(new Possession(item));
            }

            foreach(AbilityDefinition item in clone.AbilityDescriptions)
            {
                abilityDefinitions.Add(new AbilityDefinition(item));
            }
        }

        public bool Equals(Character? other)
        {
            if (other == null)
                return false;

            return Name == other.Name && ClassLevel == other.ClassLevel && CreatureType == other.CreatureType && Race == other.Race 
                && Str.Value == other.Str.Value && Dex.Value == other.Dex.Value && Con.Value == other.Con.Value && Int.Value == other.Int.Value && Wis.Value == other.Wis.Value && Cha.Value == other.Cha.Value;
        }
    }
}
