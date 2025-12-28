using TaskDlogMessageBox;

namespace MonsterStatBlockGen
{
    /// <summary>
    /// Represents the dialog that allows the user to edit a spellcasting class.
    /// </summary>
    public partial class CastingClassDlog : Form
    {
        /// <summary>
        /// Gets or sest the class name.
        /// </summary>
        public string ClassName
        {
            get
            {
                return comboBoxName.Text;
            }
            set
            {
                comboBoxName.Text = value;
            }
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="CastingClassDlog" /> class.
        /// </summary>
        public CastingClassDlog()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxName.Text == "")
            {
                TaskDialogMessageBox.Show(this, "Please enter a class name.");
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
