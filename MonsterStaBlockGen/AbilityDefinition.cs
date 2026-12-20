namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a special quality description.
    /// </summary>
    internal class AbilityDefinition
    {
        /// <summary>
        /// Get or sets the name of the quality.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the ability.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the ability's description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="AbilityDefinition"/> class.
        /// </summary>
        public AbilityDefinition()
        {
            Name = "";
            Type = "";
            Description = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="AbilityDefinition" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public AbilityDefinition(AbilityDefinition clone)
        {
            Name = clone.Name;
            Type = clone.Type;
            Description = clone.Description;
        }
    }
}
