using System;
using System.Configuration;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Manager : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Manager()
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

        private void button1_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Products_manager prod = new Products_manager();
            prod.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Clients clients = new Clients();
            clients.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            New_order new_Order = new New_order();
            new_Order.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Orders_view orders = new Orders_view();
            orders.ShowDialog();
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

        private void Manager_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Manager_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
