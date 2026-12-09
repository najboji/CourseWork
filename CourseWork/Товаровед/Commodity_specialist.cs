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
    public partial class Commodity_specialist : Form
    {
        public Commodity_specialist()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products prod = new Products();
            prod.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Orders order = new Orders();
            order.ShowDialog();
        }
    }
}
