using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Configuration;

namespace WindowsFormsApp1.Администратор
{
    public partial class Category : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Category()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            button1.Enabled = false;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            textBox1.TextChanged += ValidateForm;
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }
        string connect = Data.connect;
        string command = @"SELECT CategoryId,
                        CategoryName AS Категория
                        FROM Category;";


        private void ValidateForm(object sender, EventArgs e)
        {
            bool category = !string.IsNullOrWhiteSpace(textBox1.Text);

            button1.Enabled = category;
        }
        public void Fill_DataGridview()
        {
            try
            {
                dataGridView1.DataSource = null;
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlCommand cmd1 = new MySqlCommand("SELECT COUNT(*) FROM Category", con);
                    int count = Convert.ToInt32(cmd1.ExecuteScalar());
                    MySqlCommand cmd = new MySqlCommand(command, con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["CategoryId"].Visible = false;
                    label6.Text = count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }

        }

        private void Category_Load(object sender, EventArgs e)
        {
            Fill_DataGridview();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Administrator admin = new Administrator(true);
            admin.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    string add = @"INSERT INTO Category
                                (CategoryName)
                                VALUES
                                (@CategoryName)";
                    string checkLoginQuery = @"SELECT COUNT(*) FROM Category WHERE CategoryName=@CategoryName;";
                    con.Open();
                    MySqlCommand cmdCheck = new MySqlCommand(checkLoginQuery, con);
                    cmdCheck.Parameters.AddWithValue("@CategoryName", textBox1.Text);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Ошибка! - Такая категория уже существует", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        MySqlCommand cmd = new MySqlCommand(add, con);
                        cmd.Parameters.AddWithValue("@CategoryName", textBox1.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Добавлена запись");

                        textBox1.Text = null;

                        Fill_DataGridview();
                        dataGridView1.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Выберите запись для редактирования!");
                    textBox1.Text = null;
                    return;
                }
                int id = (int)dataGridView1.CurrentRow.Cells["CategoryId"].Value;

                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string checkLoginQuery = @"SELECT COUNT(*) FROM Category WHERE CategoryName=@CategoryName;";
                    MySqlCommand cmdCheck = new MySqlCommand(checkLoginQuery, con);
                    cmdCheck.Parameters.AddWithValue("@CategoryName", textBox1.Text);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Ошибка! - Такая категория уже существует", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string query = @"UPDATE Category 
                                   SET CategoryName = @CategoryName
                                   WHERE CategoryId = @CategoryId";

                    if (dataGridView1.CurrentRow.Cells["Категория"].Value.ToString() == textBox1.Text)
                    {
                        MessageBox.Show("Отредактируйте запись!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CategoryName", textBox1.Text);
                    cmd.Parameters.AddWithValue("@CategoryId", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные обновлены!");
                    textBox1.Text = null;
                    Fill_DataGridview();
                    dataGridView1.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["Категория"].Value?.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Выберите запись для удаления!");
                    textBox1.Text = null;
                    return;
                }
                int id = (int)dataGridView1.CurrentRow.Cells["CategoryId"].Value;
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = "DELETE FROM Category WHERE CategoryId = @CategoryId";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CategoryId", id);
                    DialogResult result = MessageBox.Show("Вы действительно хотите удалить?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись удалена!");
                    }
                    textBox1.Text = null;
                    Fill_DataGridview();
                    dataGridView1.ClearSelection();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Вы не можете удалить запись\nтак как эта запись является внешним ключом для родительской таблицы", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 'А' &&  e.KeyChar <= 'Я')
            || (e.KeyChar >= 'а' && e.KeyChar <= 'я'))
            && !char.IsSeparator(e.KeyChar)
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

        private void Category_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Category_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
