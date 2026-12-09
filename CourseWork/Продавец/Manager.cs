using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Manager : Form
    {
        public Manager()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products_manager prod = new Products_manager();
            prod.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clients clients = new Clients();
            clients.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            New_order new_Order = new New_order();
            new_Order.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Orders_view orders = new Orders_view();
            orders.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
