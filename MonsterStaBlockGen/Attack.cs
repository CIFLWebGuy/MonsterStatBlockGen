namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an attack the character can take.
    /// </summary>
    internal class Attack
    {
        /// <summary>
        /// Gets or sets the attack type.
        /// </summary>
        public string AttackType { get; set; }

        /// <summary>
        /// Gets or sets the name of the weapon.
        /// </summary>
        public string Weapon { get; set; }

        /// <summary>
        /// Gets or sets the damage the weapon deals.
        /// </summary>
        public string Damage { get; set; }

        /// <summary>
        /// Gets or sets the crit modifer.
        /// </summary>
        public string Crit { get; set; }

        public Attack()
        {
            AttackType = "";
            Weapon = "";
            Damage = "";
            Crit = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="Attack" /> class by cloning the specifed object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Attack(Attack clone)
        {
            AttackType = new string(clone.AttackType);
            Weapon = new string(clone.Weapon);
            Damage = new string(clone.Damage);
            Crit = new string(clone.Crit);
        }
    }
}
