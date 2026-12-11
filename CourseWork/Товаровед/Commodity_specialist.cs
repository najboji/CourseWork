using System;
using System.Configuration;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Commodity_specialist : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity; 
        public Commodity_specialist()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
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

        private void button1_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Products prod = new Products();
            prod.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Orders order = new Orders();
            order.ShowDialog();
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

        private void Commodity_specialist_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Commodity_specialist_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
