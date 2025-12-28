using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonsterStatBlockGen
{
    public partial class SpeedDialog : Form
    {
        /// <summary>
        /// Gets or sets the generated text.
        /// </summary>
        public string SpeedText { get; set; }
        public SpeedDialog()
        {
            InitializeComponent();
            SpeedText = "";
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{upDownSpeed.Value} ft. ({upDownSpeed.Value / 5} squares)");

            if (upDownBurrow.Value > 0)
            {
                sb.Append($", burrow {upDownBurrow.Value} ft.");
            }

            if (upDownClimb.Value > 0)
            {
                sb.Append($", climb {upDownClimb.Value} ft.");
            }

            if (upDownFly.Value > 0)
            {
                sb.Append($", fly {upDownFly.Value} ft. ({comboBoxFly.Text})");
            }

            if (upDownSwim.Value > 0)
            {
                sb.Append($", swim {upDownSwim.Value} ft.");
            }

            SpeedText = sb.ToString();
            DialogResult = DialogResult.OK;
        }

        private void SpeedDialog_Load(object sender, EventArgs e)
        {
            comboBoxFly.SelectedIndex = 0;
        }
    }
}
