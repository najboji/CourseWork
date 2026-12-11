using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Products : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Products()
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            button1.Enabled = false;
            button2.Enabled = false;
            textBox1.TextChanged += ValidateForm;
            textBox2.TextChanged += ValidateForm;
            textBox3.TextChanged += ValidateForm;
            textBox4.TextChanged += ValidateForm;
            textBox6.TextChanged += ValidateForm;
            comboBox1.TextChanged += ValidateForm;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }
        string ImagePath = null;
        string connect = Data.connect;
        string command = @"SELECT
                        ArticleProduct AS Артикул,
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
        string Photo = "";
        string FileSafe = "";

        private void ValidateForm(object sender, EventArgs e)
        {
            bool article = !string.IsNullOrWhiteSpace(textBox6.Text);
            bool name = !string.IsNullOrWhiteSpace(textBox1.Text);
            bool category = comboBox1.SelectedIndex != -1;
            bool opis = !string.IsNullOrWhiteSpace(textBox2.Text);
            bool count = !string.IsNullOrWhiteSpace(textBox3.Text);
            bool price = !string.IsNullOrWhiteSpace(textBox4.Text);
            button1.Enabled = article && name && category && opis && count && price;
        }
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
        private void Products_Load(object sender, EventArgs e)
        {
            DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
            imageColumn.Name = "MyPhoto";
            imageColumn.HeaderText = "Фото";
            imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dataGridView1.Columns.Add(imageColumn);
            pictureBox1.ImageLocation = "Resources/photo/picture.png";
            LoadCategory();
            LoadData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Commodity_specialist spec = new Commodity_specialist();
            spec.ShowDialog();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells["Название"].Value?.ToString();
                textBox2.Text = row.Cells["Описание"].Value?.ToString();
                textBox3.Text = row.Cells["Количество"].Value?.ToString();
                int price = Convert.ToInt32(row.Cells["Цена"].Value);
                textBox4.Text = price.ToString();
                textBox6.Text = row.Cells["Артикул"].Value?.ToString();
                comboBox1.Text = row.Cells["Категория"].Value.ToString();
                Photo = row.Cells["ProductPhoto"].Value.ToString();
                button2.Enabled = true;
                if (!string.IsNullOrEmpty(Photo))
                {
                    ImagePath = "Resources/photo/" + Photo;
                    pictureBox1.ImageLocation = ImagePath;
                }
                else
                {
                    pictureBox1.ImageLocation = "Resources/photo/picture.png";
                    Photo = "picture.png";
                }
            }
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
            int totalFilteredRecords = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Visible)
                {
                    totalFilteredRecords++;
                }
            }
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

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = comboBox3.SelectedIndex;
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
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
        public void LoadCategory()
        {
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT CategoryId, CategoryName FROM Category", con);
                DataTable table = new DataTable();
                da.Fill(table);
                comboBox1.DataSource = table;
                comboBox1.DisplayMember = "CategoryName";
                comboBox1.ValueMember = "CategoryId";
                comboBox1.SelectedIndex = -1;
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    string add = @"INSERT INTO Product
                        (ArticleProduct,
                        Category,
                        ProductName,
                        ProductDescription,
                        ProductCount,
                        ProductPrice,
                        ProductPhoto)
                        VALUES
                        (@ArticleProduct,
                        @Category,
                        @ProductName,
                        @ProductDescription,
                        @ProductCount,
                        @ProductPrice,
                        @ProductPhoto)";
                    string checkLoginQuery = @"SELECT COUNT(*) FROM Product WHERE ArticleProduct=@ArticleProduct;";
                    con.Open();
                    MySqlCommand cmdCheck = new MySqlCommand(checkLoginQuery, con);
                    cmdCheck.Parameters.AddWithValue("@ArticleProduct", textBox6.Text);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Ошибка! - Такое артикул уже существует", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(textBox1.Text)
                    || string.IsNullOrWhiteSpace(textBox2.Text)
                    || string.IsNullOrWhiteSpace(textBox3.Text)
                    || string.IsNullOrWhiteSpace(textBox4.Text)
                    || string.IsNullOrWhiteSpace(textBox6.Text)
                    || comboBox1.SelectedIndex == -1)
                    {
                        MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if(textBox6.Text.Length != 6){
                        MessageBox.Show("Артикул имеет неверный формат!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        MySqlCommand cmd = new MySqlCommand(add, con);
                        cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedValue);
                        cmd.Parameters.AddWithValue("@ProductName", textBox1.Text);
                        cmd.Parameters.AddWithValue("@ProductDescription", textBox2.Text);
                        cmd.Parameters.AddWithValue("@ProductCount", textBox3.Text);
                        cmd.Parameters.AddWithValue("@ProductPrice", textBox4.Text);
                        cmd.Parameters.AddWithValue("@ArticleProduct", textBox6.Text);
                        cmd.Parameters.AddWithValue("@ProductPhoto", Photo);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Добавлена запись");

                        textBox1.Text = null;
                        textBox2.Text = null;
                        textBox3.Text = null;
                        textBox4.Text = null;
                        textBox6.Text = null;
                        comboBox1.SelectedIndex = -1;
                        pictureBox1.Image = null;
                        LoadData();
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
                    return;
                }
                string article = (string)dataGridView1.CurrentRow.Cells["Артикул"].Value;

                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();

                    if (string.IsNullOrWhiteSpace(textBox1.Text)
                    || string.IsNullOrWhiteSpace(textBox2.Text)
                    || string.IsNullOrWhiteSpace(textBox3.Text)
                    || string.IsNullOrWhiteSpace(textBox4.Text)
                    || comboBox1.SelectedIndex == -1)
                    {
                        MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string query = @"UPDATE Product 
                                   SET Category = @Category,
                                    ProductName = @ProductName,
                                    ProductDescription = @ProductDescription,
                                    ProductCount = @ProductCount,
                                    ProductPrice = @ProductPrice,
                                    ProductPhoto = @ProductPhoto
                                   WHERE ArticleProduct = @ArticleProduct";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@ProductName", textBox1.Text);
                    cmd.Parameters.AddWithValue("@ProductDescription", textBox2.Text);
                    cmd.Parameters.AddWithValue("@ProductCount", textBox3.Text);
                    cmd.Parameters.AddWithValue("@ProductPrice", textBox4.Text);
                    cmd.Parameters.AddWithValue("@ProductPhoto", Photo);
                    cmd.Parameters.AddWithValue("@ArticleProduct", article);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные обновлены!");
                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox3.Text = null;
                    textBox4.Text = null;
                    textBox6.Text = null;
                    comboBox1.SelectedIndex = -1;
                    pictureBox1.Image = null;
                    LoadData();
                    dataGridView1.ClearSelection();
                    button2.Enabled = true;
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
                    return;
                }
                string article = (string)dataGridView1.CurrentRow.Cells["Артикул"].Value;
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = "DELETE FROM product WHERE ArticleProduct = @ArticleProduct";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ArticleProduct", article);
                    DialogResult result = MessageBox.Show("Вы действительно хотите удалить?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Запись удалена!");
                    }
                    textBox1.Text = null;
                    textBox2.Text = null;
                    textBox3.Text = null;
                    textBox4.Text = null;
                    textBox6.Text = null;
                    comboBox1.SelectedIndex = -1;
                    pictureBox1.Image = null;
                    LoadData();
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

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult result = openFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                Photo = openFileDialog1.FileName;
                FileSafe = openFileDialog1.SafeFileName;
                pictureBox1.ImageLocation = Photo;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = "Resources/photo/picture.png";
            Photo = "picture.png";
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'Я')
            || (e.KeyChar >= 'а' && e.KeyChar <= 'я'))
            && !char.IsSeparator(e.KeyChar)
            && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 'A' && e.KeyChar <= 'Z')
            || (e.KeyChar >= 'a' && e.KeyChar <= 'z'))
            && !char.IsDigit(e.KeyChar)
            && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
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
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'Я')
            || (e.KeyChar >= 'а' && e.KeyChar <= 'я'))
            && !char.IsSeparator(e.KeyChar)
            && !char.IsDigit(e.KeyChar)
            && !char.IsPunctuation(e.KeyChar)
            && !char.IsSymbol(e.KeyChar)
            && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)
                && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)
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

        private void Products_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Products_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
