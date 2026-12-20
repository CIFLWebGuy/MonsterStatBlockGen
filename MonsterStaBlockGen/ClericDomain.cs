namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a cleric domain.
    /// </summary>
    internal class ClericDomain
    {
        /// <summary>
        /// Gets or sets the name of the domain.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="ClericDomain"/> class.
        /// </summary>
        public ClericDomain()
        {
            Name = "";
            Description = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="ClericDomain" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object to clone.</param>
        public ClericDomain(ClericDomain clone)
        {
            Name = clone.Name;
            Description = clone.Description;
        }
    }
}
