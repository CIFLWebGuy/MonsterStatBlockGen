namespace MonsterStatBlockGen
{
    /// <summary>
    /// Defines a qualiy of the character.
    /// </summary>
    internal class Quality
    {
        /// <summary>
        /// Gets or sets the name of the quality.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a flag that determines if the aura is magical.
        /// </summary>
        public bool Magical { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="Quality" /> class.
        /// </summary>
        public Quality()
        {
            Name = "";
            Magical = false;
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="Quality" /> class by cloning the specifed object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Quality(Quality clone)
        {
            Name = clone.Name;
            Magical = clone.Magical;
        }
    }
}
