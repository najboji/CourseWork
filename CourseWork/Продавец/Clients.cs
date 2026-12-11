using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;


namespace WindowsFormsApp1
{
    public partial class Clients : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Clients()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            button2.Enabled = false;
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }
        string connect = Data.connect;
        string command = @"SELECT ClientId,
                        ClientFIO AS ФИО,
                        ClientNumber AS Телефон
                        FROM Client;";

        public void Fill_DataGridView()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    dataGridView1.DataSource = null;
                    con.Open();
                    MySqlCommand cmd1 = new MySqlCommand("SELECT COUNT(*) FROM Client", con);
                    int count = Convert.ToInt32(cmd1.ExecuteScalar());
                    label6.Text = count.ToString();

                    MySqlCommand cmd = new MySqlCommand(command, con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["ClientId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }
        }

        private void Clients_Load(object sender, EventArgs e)
        {
            Fill_DataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Manager manager = new Manager();
            manager.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    string add = @"INSERT INTO Client
                                (ClientFIO,
                                ClientNumber)
                                VALUES
                                (@ClientFIO,
                                @ClientNumber)";
                    if (maskedTextBox1.Text.Length != 16){
                        MessageBox.Show("Неккоректный номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string checkLoginQuery = @"SELECT COUNT(*) FROM Client WHERE ClientNumber=@ClientNumber;";
                    con.Open();
                    MySqlCommand cmdCheck = new MySqlCommand(checkLoginQuery, con);
                    cmdCheck.Parameters.AddWithValue("@ClientNumber", maskedTextBox1.Text);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Ошибка! - Такой номер телефона уже существует", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        MySqlCommand cmd = new MySqlCommand(add, con);
                        cmd.Parameters.AddWithValue("@ClientFIO", textBox1.Text);
                        cmd.Parameters.AddWithValue("@ClientNumber", maskedTextBox1.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Добавлена запись");


                        textBox1.Text = null;
                        maskedTextBox1.Text = null;

                        Fill_DataGridView();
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
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования!");
                return;
            }
            if (maskedTextBox1.Text.Length != 16)
            {
                MessageBox.Show("Неккоректный номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int id = (int)dataGridView1.CurrentRow.Cells["ClientId"].Value;
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = @"UPDATE Client 
                                   SET ClientFIO = @ClientFIO,
                                   ClientNumber = @ClientNumber
                                   WHERE ClientId = @ClientId";
                    if (dataGridView1.CurrentRow.Cells["ФИО"].Value.ToString() == textBox1.Text
                        && dataGridView1.CurrentRow.Cells["Телефон"].Value.ToString() == maskedTextBox1.Text)
                    {
                        MessageBox.Show("Отредактируйте запись!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ClientFIO", textBox1.Text);
                    cmd.Parameters.AddWithValue("@ClientNumber", maskedTextBox1.Text);
                    cmd.Parameters.AddWithValue("@ClientId", id);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные обновлены!");
                    textBox1.Text = null;
                    maskedTextBox1.Text = null;

                    Fill_DataGridView();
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
                textBox1.Text = row.Cells["ФИО"].Value?.ToString();
                maskedTextBox1.Text = row.Cells["Телефон"].Value?.ToString();
                button2.Enabled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Выберите запись для удаления!");
                    return;
                }
                int id = (int)dataGridView1.CurrentRow.Cells["ClientId"].Value;
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = "DELETE FROM Client WHERE ClientId = @ClientId";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ClientId", id);
                    DialogResult result = MessageBox.Show("Вы действительно хотите удалить?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись удалена!");
                    }
                    textBox1.Text = null;
                    maskedTextBox1.Text = null;

                    Fill_DataGridView();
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

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Телефон"].Index && e.Value != null)
            {
                string phone = e.Value.ToString();

                int digitsStart = phone.IndexOf('(');
                if (digitsStart >= 0)
                {
                    string prefix = phone.Substring(0, digitsStart);

                    int visibleDigits = Math.Min(phone.Length - digitsStart, 5);
                    string maskedPart = new string('*', phone.Length - prefix.Length - visibleDigits);
                    string lastDigits = phone.Substring(digitsStart + maskedPart.Length);

                    e.Value = $"{prefix}{maskedPart}{lastDigits}";
                    e.FormattingApplied = true;
                }
            }
            if (e.ColumnIndex == dataGridView1.Columns["ФИО"].Index && e.Value != null)
            {
                string FIO = e.Value.ToString();
                string[] arrayFIO = FIO.Split(' ');
                string surname = arrayFIO[0];
                string name = arrayFIO[1];
                string patronymic = arrayFIO[2];
                string initials = " ";

                if (!string.IsNullOrEmpty(name)) {
                    initials += name[0] + ".";
                }
                if (!string.IsNullOrEmpty(patronymic))
                {
                    initials += patronymic[0] + ".";
                }
                e.Value = $"{surname}{initials}";
                e.FormattingApplied = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void Clients_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Clients_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
