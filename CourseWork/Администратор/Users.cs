using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Configuration;

namespace WindowsFormsApp1
{
    public partial class Users : Form
    {
        string connect = Data.connect;
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Users()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            button2.Enabled = false;
            button5.Enabled = false;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            textBox1.TextChanged += ValidateForm;
            textBox2.TextChanged += ValidateForm;
            textBox3.TextChanged += ValidateForm;
            comboBox1.TextChanged += ValidateForm;
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }

        string command = @"SELECT UserId,
                        UserFIO AS ФИО,
                        UserLogin AS Логин,
                        UserPassword AS Пароль,
                        RoleName AS Роль
                        FROM User
                        INNER JOIN Role
                        ON User.Role = Role.RoleID;";

        private void ValidateForm(object sender, EventArgs e)
        {
            bool FIO = !string.IsNullOrWhiteSpace(textBox1.Text);
            bool login = !string.IsNullOrWhiteSpace(textBox2.Text);
            bool password = !string.IsNullOrWhiteSpace(textBox3.Text);
            bool role = comboBox1.SelectedIndex != -1;

            button5.Enabled = FIO && login && password && role;
        }
        public void Fill_DataGridView()
        {
            try
            {
                dataGridView1.DataSource = null;
                using (MySqlConnection con = new MySqlConnection(connect)){
                    con.Open();
                    MySqlCommand cmd1 = new MySqlCommand("SELECT COUNT(*) FROM User", con);
                    int count = Convert.ToInt32(cmd1.ExecuteScalar());
                    MySqlCommand cmd = new MySqlCommand(command, con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["UserId"].Visible = false;
                    label9.Text = count.ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Пароль"].Index && e.Value != null)
            {
                string password = e.Value.ToString();

                e.Value = new string('*', password.Length);
                e.FormattingApplied = true;
            }
            if (e.ColumnIndex == dataGridView1.Columns["ФИО"].Index && e.Value != null)
            {
                string FIO = e.Value.ToString();
                string[] arrayFIO = FIO.Split(' ');
                if (arrayFIO.Length == 1)
                {
                    string surname = arrayFIO[0];
                    e.Value = $"{surname}";
                }
                else if (arrayFIO.Length == 2)
                {
                    string surname = arrayFIO[0];
                    string name = arrayFIO[1];
                    string initials = " ";
                    if (!string.IsNullOrEmpty(name))
                    {
                        initials += name[0] + ".";
                    }
                    e.Value = $"{surname}{initials}";
                }
                else
                {
                    string surname = arrayFIO[0];
                    string name = arrayFIO[1];
                    string patronymic = arrayFIO[2];
                    string initials = " ";
                    if (!string.IsNullOrEmpty(name))
                    {
                        initials += name[0] + ".";
                    }
                    if (!string.IsNullOrEmpty(patronymic))
                    {
                        initials += patronymic[0] + ".";
                    }
                    e.Value = $"{surname}{initials}";
                }
                e.FormattingApplied = true;
            }
        }
        private void Users_Load(object sender, EventArgs e)
        {
            LoadRole();
            Fill_DataGridView();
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
            if (button1.Tag?.ToString() == "closed")
            {
                textBox3.PasswordChar = '\0';
                button1.Image = Properties.Resources.open_eye;
                button1.Tag = "open";
            }
            else
            {
                textBox3.PasswordChar = '*';
                button1.Image = Properties.Resources.eye;
                button1.Tag = "closed";
            }
        }
        string GetHashPass(string password)
        {
            byte[] bytesPass = Encoding.UTF8.GetBytes(password);
            SHA256Managed hashstring = new SHA256Managed();
            byte[] hash = hashstring.ComputeHash(bytesPass);
            string hashPasswd = string.Empty;
            foreach (byte x in hash)
            {
                hashPasswd += String.Format("{0:x2}", x);
            }
            hashstring.Dispose();

            return hashPasswd;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    string add = @"INSERT INTO User
                                (UserFIO,
                                UserLogin,
                                UserPassword,
                                Role)
                                VALUES
                                (@UserFIO,
                                @UserLogin,
                                @UserPassword,
                                @Role)";
                    string checkLoginQuery = @"SELECT COUNT(*) FROM User WHERE UserLogin=@UserLogin;";
                    con.Open();
                    MySqlCommand cmdCheck = new MySqlCommand(checkLoginQuery, con);
                    cmdCheck.Parameters.AddWithValue("@UserLogin", textBox2.Text);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count > 0){
                        MessageBox.Show("Ошибка! - Такой логин уже существует", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox1.Text = null;
                        textBox2.Text = null;
                        textBox3.Text = null;
                        comboBox1.SelectedIndex = -1;
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(textBox1.Text)
                    || string.IsNullOrWhiteSpace(textBox2.Text)
                    || string.IsNullOrWhiteSpace(textBox3.Text)
                    || comboBox1.SelectedIndex == -1)
                    {
                        MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        MySqlCommand cmd = new MySqlCommand(add, con);
                        cmd.Parameters.AddWithValue("@UserFIO", textBox1.Text);
                        cmd.Parameters.AddWithValue("@UserLogin", textBox2.Text);
                        cmd.Parameters.AddWithValue("@UserPassword", GetHashPass(textBox3.Text));
                        cmd.Parameters.AddWithValue("@Role", comboBox1.SelectedValue);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Добавлена запись");

                        textBox1.Text = null;
                        textBox2.Text = null;
                        textBox3.Text = null;
                        comboBox1.SelectedIndex = -1;
                        Fill_DataGridView();
                        dataGridView1.ClearSelection();
                        textBox3.PasswordChar = '*';
                        button1.Image = Properties.Resources.open_eye;
                        button1.Tag = "open";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}!");
            }
        }
        void LoadRole()
        {
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT RoleId, RoleName FROM Role", con);
                DataTable table = new DataTable();
                da.Fill(table);
                comboBox1.DataSource = table;
                comboBox1.DisplayMember = "RoleName";
                comboBox1.ValueMember = "RoleId";
                comboBox1.SelectedIndex = -1;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0){
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["ФИО"].Value?.ToString();
                textBox2.Text = row.Cells["Логин"].Value?.ToString();
                comboBox1.Text = row.Cells["Роль"].Value.ToString();
                button2.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования!");
                textBox1.Text = null;
                textBox2.Text = null;
                textBox3.Text = null;
                comboBox1.SelectedIndex = -1;
                return;
            }
            int id = (int)dataGridView1.CurrentRow.Cells["UserId"].Value;
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = @"UPDATE User 
                                   SET UserFIO = @UserFIO,
                                   UserLogin = @UserLogin,
                                   UserPassword = @UserPassword,
                                   Role = @Role
                                   WHERE UserId = @UserId";
                    if (dataGridView1.CurrentRow.Cells["ФИО"].Value.ToString() == textBox1.Text
                        && dataGridView1.CurrentRow.Cells["Логин"].Value.ToString() == textBox2.Text
                        && dataGridView1.CurrentRow.Cells["Пароль"].Value.ToString() == textBox3.Text
                        && dataGridView1.CurrentRow.Cells["Роль"].Value.ToString() == comboBox1.Text)
                    {
                        MessageBox.Show("Отредактируйте запись!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if(string.IsNullOrWhiteSpace(textBox1.Text)
                        || string.IsNullOrWhiteSpace(textBox2.Text)
                        || comboBox1.SelectedIndex == -1)
                    {
                        MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string password = dataGridView1.CurrentRow.Cells["Пароль"].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(textBox3.Text)){
                    password = textBox3.Text;
                    }
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserFIO", textBox1.Text);
                    cmd.Parameters.AddWithValue("@UserLogin", textBox2.Text);
                    cmd.Parameters.AddWithValue("@UserPassword", GetHashPass(password));
                    cmd.Parameters.AddWithValue("@Role", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@UserId", id);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Данные обновлены!");

                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox3.Text = null;
                    comboBox1.SelectedIndex = -1;
                    button2.Enabled = false;
                    Fill_DataGridView();
                    dataGridView1.ClearSelection();
                    textBox3.PasswordChar = '*';
                    button1.Image = Properties.Resources.open_eye;
                    button1.Tag = "open";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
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
                    textBox2.Text = null;
                    textBox3.Text = null;
                    comboBox1.SelectedIndex = -1;
                    return;
                }
                int id = (int)dataGridView1.CurrentRow.Cells["UserId"].Value;
                if (id == Data.UserID)
                {
                    MessageBox.Show("Вы не можете удалить пользователя под которым находитесь!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox3.Text = null;
                    comboBox1.SelectedIndex = -1;
                    return;
                }
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = "DELETE FROM User WHERE UserId = @UserId";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserId", id);
                    DialogResult result = MessageBox.Show("Вы действительно хотите удалить?","Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(result == DialogResult.Yes){
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись удалена!");
                    }
                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox3.Text = null;
                    comboBox1.SelectedIndex = -1;
                    Fill_DataGridView();
                    dataGridView1.ClearSelection();
                    textBox3.PasswordChar = '*';
                    button1.Image = Properties.Resources.open_eye;
                    button1.Tag = "open";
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
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'Я')
            || (e.KeyChar >= 'а' && e.KeyChar <= 'я'))
            && !char.IsSeparator(e.KeyChar)
            && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)
            && !char.IsControl(e.KeyChar)
            && !char.IsSymbol(e.KeyChar)
            && !char.IsPunctuation(e.KeyChar)
            && !((e.KeyChar >= 'A' && e.KeyChar <= 'Z')
            || (e.KeyChar >= 'a' && e.KeyChar <= 'z')))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)
            && !char.IsControl(e.KeyChar)
            && !char.IsSymbol(e.KeyChar)
            && !char.IsPunctuation(e.KeyChar)
            &&
            !((e.KeyChar >= 'A' && e.KeyChar <= 'Z')
            || (e.KeyChar >= 'a' && e.KeyChar <= 'z')))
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

        private void Users_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Users_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
