using System.Data;
using TaskDlogMessageBox;

namespace MonsterStatBlockGen
{
    public partial class EditFrequencyDlog : Form
    {
        private List<string> idList;

        public string Frequency
        {
            get
            {
                return textBoxFrequency.Text;
            }
            set
            {
                textBoxFrequency.Text = value;
            }
        }

        public EditFrequencyDlog(List<string> idList)
        {
            InitializeComponent();
            this.idList = idList;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxFrequency.Text == "")
            {
                TaskDialogMessageBox.Show(this, "Please enter a value for the frequency.");
                textBoxFrequency.Focus();

                return;
            }

            var item = idList.Where(x => x == textBoxFrequency.Text);

            if (item.Any())
            {
                TaskDialogMessageBox.Show(this, "The specified frequency already exists.", "Please specify different frequency.", Text, StandardButtons.Close, TaskDialogIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
