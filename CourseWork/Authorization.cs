using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace WindowsFormsApp1
{
    public partial class Authorization : Form
    {
        string Role = "";
        string FIO = "";
        int count = 2;
        bool captcha = false;
        string connect = Data.connect;
        bool TrueCaptha = true;
        Random rnd = new Random();
        Image[] ArrayOfImages = {
    Properties.Resources._1,
    Properties.Resources._2,
    Properties.Resources._3,
    Properties.Resources._4,
    Properties.Resources._5,};


        public Authorization()
        {
            InitializeComponent();
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

        }
        private void Load_comboBox1()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    using (MySqlCommand cmd1 = new MySqlCommand(
                    "SELECT SCHEMA_NAME FROM information_schema.SCHEMATA " +
                    "WHERE SCHEMA_NAME = @db;", con))
                    {
                        cmd1.Parameters.AddWithValue("@db", Data.db);
                        if (cmd1.ExecuteScalar() == null)
                        {
                            comboBox1.Items.Add(Data.DefaultName);
                            comboBox1.SelectedIndex = -1;
                            return;
                        }
                    }
                }
                Data.connect += $"database={Data.db};";
                connect = Data.connect;
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT UserLogin, UserFIO FROM User", con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "UserFIO";
                    comboBox1.ValueMember = "UserLogin";
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки - " + ex.Message.ToString(), "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("ФИО является обязательным", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (textBox2.Text == "")
                {
                    MessageBox.Show("Пароль является обязательным для заполнения", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string login = "";
                    string hashPassword = "";
                    string hashPasswordInDB = "";
                    using (MySqlConnection con = new MySqlConnection(connect))
                    {
                        con.Open();
                        using (MySqlCommand cmd1 = new MySqlCommand(
                        "SELECT SCHEMA_NAME FROM information_schema.SCHEMATA " +
                        "WHERE SCHEMA_NAME = @db;", con))
                        {
                            cmd1.Parameters.AddWithValue("@db", "smirnov");
                            if (cmd1.ExecuteScalar() == null)
                            {
                                if (comboBox1.Text == Data.DefaultName && textBox2.Text == Data.DefaultPassword)
                                {
                                    Administrator admin = new Administrator(false);
                                    admin.ShowDialog();
                                }
                            }
                            else
                            {
                                login = comboBox1.SelectedValue.ToString();
                                using (MySqlCommand cmd = new MySqlCommand($"SELECT * FROM User WHERE UserLogin = '{@login}';", con))
                                {
                                    cmd.Parameters.AddWithValue("@login", login);
                                    cmd.CommandType = CommandType.Text;
                                    using (MySqlDataReader reader = cmd.ExecuteReader())
                                    {
                                if (captcha)
                                {
                                    if (pictureBox1.Image == ArrayOfImages[0])
                                    {
                                        if (textBox3.Text == "6xt83")
                                        {
                                            TrueCaptha = true;
                                        }
                                    }
                                    else if (pictureBox1.Image == ArrayOfImages[1])
                                    {
                                        if (textBox3.Text == "a0zk7")
                                        {
                                            TrueCaptha = true;
                                        }
                                    }
                                    else if (pictureBox1.Image == ArrayOfImages[2])
                                    {
                                        if (textBox3.Text == "qp5vl")
                                        {
                                            TrueCaptha = true;
                                        }
                                    }
                                    else if (pictureBox1.Image == ArrayOfImages[4])
                                    {
                                        if (textBox3.Text == "c67fh")
                                        {
                                            TrueCaptha = true;
                                        }
                                    }
                                    else
                                    {
                                        if (textBox3.Text == "usew2")
                                        {
                                            TrueCaptha = true;
                                        }
                                    }
                                    textBox3.Clear();
                                }
                                        if (reader.Read())
                                        {
                                            hashPasswordInDB = reader["UserPassword"].ToString();
                                            FIO = reader["UserFio"].ToString();
                                            Role = reader["Role"].ToString();
                                            hashPassword = GetHashPass(textBox2.Text);
                                            Data.UserFIO = FIO;
                                            Data.UserRole = Role;
                                            Data.UserID = Convert.ToInt32(reader["userId"]);
                                            if (hashPassword == hashPasswordInDB && TrueCaptha)
                                            {
                                                count = 2;
                                                comboBox1.SelectedIndex = -1;
                                                textBox2.Clear();
                                                pictureBox1.Visible = false;
                                                textBox3.Visible = false;
                                                button4.Visible = false;
                                                this.Hide();
                                                if (Role == "1")
                                                {
                                                    Administrator admin = new Administrator(true);
                                                    admin.ShowDialog();
                                                }
                                                else if (Role == "2")
                                                {
                                                    Commodity_specialist spec = new Commodity_specialist();
                                                    spec.ShowDialog();
                                                }
                                                else
                                                {
                                                    Manager manager = new Manager();
                                                    manager.ShowDialog();
                                                }
                                            }
                                            else if (!TrueCaptha)
                                            {
                                                MessageBox.Show("Введена неверная каптча", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                int random = rnd.Next(0, ArrayOfImages.Length);
                                                pictureBox1.Image = ArrayOfImages[random];
                                                --count;
                                                if (count == 1)
                                                {
                                                    CreateImage();
                                                }
                                                else
                                                {
                                                    MessageBox.Show("Система заблокирована на 10 секунд");
                                                }
                                            }
                                            else
                                            {
                                                MessageBox.Show("Неверный пароль", "Ошибка входа",
                                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                --count;
                                                if (count == 1)
                                                {
                                                    CreateImage();
                                                }
                                                else
                                                {
                                                    MessageBox.Show("Система заблокирована на 10 секунд");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Неверный логин", "Ошибка входа",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            --count;
                                            if (count == 1)
                                            {
                                                CreateImage();
                                            }
                                            else
                                            {
                                                MessageBox.Show("Система заблокирована на 10 секунд");
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message.ToString());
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

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Authorization_Load(object sender, EventArgs e)
        {
            Load_comboBox1();
        }
        public void CreateImage(){
            button4.Visible = true;
            label3.Visible = true;
            textBox3.Visible = true;
            pictureBox1.Visible = true;
            captcha = true;
            TrueCaptha = false;
            pictureBox1.Image = ArrayOfImages[rnd.Next(0, ArrayOfImages.Length)];
        }
        public void Sleep(){
            Thread.Sleep(10000);
        }


        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            if (count < 1)
            {
                Sleep();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.Tag?.ToString() == "closed")
            {
                textBox2.PasswordChar = '\0';
                button3.Image = Properties.Resources.open_eye;
                button3.Tag = "open";
            }
            else{
                textBox2.PasswordChar = '*';
                button3.Image = Properties.Resources.eye;
                button3.Tag = "closed";
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)
            && !char.IsControl(e.KeyChar)
            && !((e.KeyChar >= 'A' && e.KeyChar <= 'Z')
            || (e.KeyChar >= 'a' && e.KeyChar <= 'z')
            || (e.KeyChar == '.')
            || (e.KeyChar == '-')
            || (e.KeyChar == '_')
            || (e.KeyChar == '@')
            || (e.KeyChar == '!')
            || (e.KeyChar == '#')
            || (e.KeyChar == '$')
            || (e.KeyChar == '%')
            || (e.KeyChar == '&')
            || (e.KeyChar == '*')
            || (e.KeyChar == '+')
            || (e.KeyChar == '/')
            || (e.KeyChar == '=')
            || (e.KeyChar == '<')
            || (e.KeyChar == '>')
            || (e.KeyChar == '?')
            || (e.KeyChar == '^')
            || (e.KeyChar == '~')
            || (e.KeyChar == '|')))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            pictureBox1.Image = ArrayOfImages[rnd.Next(0, ArrayOfImages.Length)];
        }
    }
}
