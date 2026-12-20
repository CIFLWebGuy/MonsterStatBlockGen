namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a skill.
    /// </summary>
    internal class Skill
    {
        /// <summary>
        /// Gets or sets the name of the skill.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the skill modifer.
        /// </summary>
        public int Modifer { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="Skill" /> class.
        /// </summary>
        public Skill()
        {
            Name = "";
        }

        /// <summary>
        /// Intializes an instance of the <see cref="Skill" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Skill(Skill clone)
        {
            Name = clone.Name;
            Modifer = clone.Modifer;
        }
    }
}
