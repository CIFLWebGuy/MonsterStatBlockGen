using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents an attack routine.
    /// </summary>
    internal class AttackRoutine
    {
        private List<Attack> attacks;

        /// <summary>
        /// Gets or sets a value that specifies the attack option used by the routine.
        /// </summary>
        /// <remarks>This is used to specify attack options such as Many Shot, Rapid Shot, two weapon attacks or similar. This text will be appended to the end of the attack routine string.</remarks>
        public string Option {  get; set; }

        /// <summary>
        /// Gets the list of attacks for the routine.
        /// </summary>
        public List<Attack> Attacks
        {
            get
            {
                return attacks;
            }
        }

        public AttackRoutine()
        {
            attacks = new List<Attack>();
            Option = "";
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="AttackRoutine" /> class by cloning the specfied object.
        /// </summary>
        /// <param name="clone">The object being cloned.</param>
        public AttackRoutine(AttackRoutine clone)
        {
            attacks = new List<Attack>();

            foreach(Attack attack in clone.Attacks)
            {
                attacks.Add(new Attack(attack));
            }

            Option = clone.Option;
        }
    }
}
