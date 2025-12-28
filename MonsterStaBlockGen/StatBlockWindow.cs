using CefSharp;

namespace MonsterStatBlockGen
{
    public partial class StatBlockWindow : Form
    {
        public StatBlockWindow(string html, string name)
        {
            InitializeComponent();

            browser.LoadHtml(html);
            Text = $"{name} - Stat Block";
        }

        private void StatBlockDlog_Load(object sender, EventArgs e)
        {
        }
    }
}
