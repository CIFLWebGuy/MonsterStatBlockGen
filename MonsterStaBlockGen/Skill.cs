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
    }
}
