using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskDlogMessageBox;

namespace MonsterStatBlockGen
{
    public partial class ImportDlog : Form
    {
        /// <summary>
        /// Gets or sets the imported text.
        /// </summary>
        public string ImportedText
        {
            get
            {
                return textBoxSkills.Text;
            }
            set
            {
                textBoxSkills.Text = value;
            }
        }

        public ImportDlog()
        {
            InitializeComponent();
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            if(textBoxSkills.Text == "")
            {
                TaskDialogMessageBox.Show(this, "Please enter the text to import.");
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
