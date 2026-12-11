using System;
using System.Windows.Forms;
using WindowsFormsApp1.Администратор;
using System.Configuration;

namespace WindowsFormsApp1
{
    public partial class Administrator : Form
    {
        bool EnSpec = true;
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Administrator(bool enabled)
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            if (enabled == false)
            {
                label2.Text = Data.DefaultName;
                EnSpec = false;
                button1.Enabled = false;
                button2.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Users user = new Users();
            user.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Category category = new Category();
            category.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Special_capabilities spec = new Special_capabilities(EnSpec);
            spec.ShowDialog();
            button1.Enabled = true;
            button2.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                inactivityTimer.Stop();
                this.Hide();
                Authorization auth = new Authorization();
                auth.Show();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if ((DateTime.Now - lastActivity).TotalSeconds >= InactivityTimeoutSeconds)
            {
                inactivityTimer.Stop();
                Authorization auth = new Authorization();
                auth.Show();
                this.Hide();
            }
        }

        private void Administrator_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Administrator_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
