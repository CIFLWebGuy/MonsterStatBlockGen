namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents a damage resistance quality.
    /// </summary>
    internal class DRItem
    {
        /// <summary>
        /// The type of damage.
        /// </summary>
        public string DamageType { get; set; }

        /// <summary>
        /// The amount of damage ignored.
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="DRItem" /> class.
        /// </summary>
        public DRItem()
        {
            DamageType = "";
            Amount = 0;
        }
    }
}
