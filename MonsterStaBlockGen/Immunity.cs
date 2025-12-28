namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an immunity.
    /// </summary>
    internal class Immunity
    {
        /// <summary>
        /// Gets or sets the immunity type.
        /// </summary>
        public string ImmunityType { get; set; }

        /// <summary>
        /// Gets or sets the quality.
        /// </summary>
        public string Quality { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="Immunity"/> class.
        /// </summary>
        public Immunity()
        {
            ImmunityType = "";
            Quality = "";
        }
    }
}
