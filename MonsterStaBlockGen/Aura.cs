namespace MonsterStatBlockGen
{
    /// <summary>
    /// Defines an aura quality.
    /// </summary>
    internal class Aura
    {
        /// <summary>
        /// Gets or sets the name of the aura.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the aura.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a flag that determines if the aura is magical.
        /// </summary>
        public bool Magical { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="Aura"/> class.
        /// </summary>
        public Aura()
        {
            Name = "";
            Description = "";
            Magical = false;
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="Aura" /> class by cloning the specified object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public Aura(Aura clone)
        {
            Name = clone.Name;
            Description = clone.Description;
            Magical = clone.Magical;
        }
    }
}
