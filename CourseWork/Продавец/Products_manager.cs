using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Products_manager : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Products_manager()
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
        string connect = Data.connect;
        string command = @"SELECT ArticleProduct AS Артикул,
                        CategoryName AS Категория,
                        ProductName AS Название,
                        ProductDescription AS Описание,
                        ProductCount AS Количество,
                        ProductPrice AS Цена,
                        ProductPhoto
                        FROM smirnov.product
                        INNER JOIN category
                        ON Product.Category = Category.CategoryId";

        private string currentPoisk = "";
        private string currentFilter = "";
        private string currentSort = "";
        public int originalTotalCount = 0;

        public void Fill_DataGridView(string command)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(command + ";", con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["ProductPhoto"].Visible = false;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string name = row.Cells["ProductPhoto"].Value.ToString();

                        if (name == "")
                        {
                            name = "picture.png";
                        }
                        row.Cells["MyPhoto"].Value = Image.FromFile(@"./Resources/photo/" + name);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }
        }

        private void Products_manager_Load(object sender, EventArgs e)
        {
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            imageColumn.Name = "MyPhoto";
            imageColumn.HeaderText = "Фото";
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dataGridView1.Columns.Add(imageColumn);
            LoadData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Manager manager = new Manager();
            manager.ShowDialog();
        }
        public void LoadData()
        {
            string finalSql = command;
            List<string> conditions = new List<string>();
            if (!string.IsNullOrWhiteSpace(currentFilter))
                conditions.Add(currentFilter);
            if (!string.IsNullOrWhiteSpace(currentPoisk))
                conditions.Add(currentPoisk);
            if (conditions.Count > 0)
            {
                finalSql += " WHERE " + string.Join(" AND ", conditions);
            }
            if (!string.IsNullOrWhiteSpace(currentSort)) finalSql += " ORDER BY " + currentSort;

            dataGridView1.DataSource = null;
            Fill_DataGridView(finalSql);

            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM product", con);
                originalTotalCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            label6.Text = originalTotalCount.ToString();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string searchStr = textBox5.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchStr))
            {
                currentPoisk = $"ProductName LIKE '%{searchStr}%'";
            }
            else
            {
                currentPoisk = "";
            }
            LoadData();
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            int i = comboBox1.SelectedIndex;
            switch (i)
            {
                case 0:
                    currentSort = "ProductPrice ASC";
                    break;
                case 1:
                    currentSort = "ProductPrice DESC";
                    break;
            }
            LoadData();
        }

        private void comboBox2_TextChanged(object sender, EventArgs e)
        {
            int i = comboBox2.SelectedIndex;
            switch (i)
            {
                case 0:
                    currentFilter = "";
                    break;
                case 1:
                    currentFilter = "ProductPrice < 50";
                    break;
                case 2:
                    currentFilter = "ProductPrice >= 50 AND ProductPrice < 100";
                    break;
                case 3:
                    currentFilter = "ProductPrice >= 100";
                    break;
            }
            LoadData();
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'Я')
            || (e.KeyChar >= 'а' && e.KeyChar <= 'я')
            || (e.KeyChar == ' '))
            && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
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

        private void Products_manager_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Products_manager_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
