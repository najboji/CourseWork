using System;
using System.Windows.Forms;
using WindowsFormsApp1.Администратор;

namespace WindowsFormsApp1
{
    public partial class Administrator : Form
    {
        bool EnSpec = true;
        public Administrator(bool enabled)
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;

            if(enabled == false)
            {
                label2.Text = Data.DefaultName;
                EnSpec = false;
                button1.Enabled = false;
                button2.Enabled = false;
            }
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
                this.Close();
            }
        }
    }
}
