using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Администратор;

namespace WindowsFormsApp1
{
    public partial class Administrator : Form
    {
        string connect = null;
        public Administrator()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            connect = Data.connect;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Users user = new Users();
            user.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            category.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Special_capabilities spec = new Special_capabilities(connect);
            spec.ShowDialog();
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
