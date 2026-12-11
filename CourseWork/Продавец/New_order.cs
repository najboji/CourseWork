using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace WindowsFormsApp1
{
    public partial class New_order : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        string connect = Data.connect;
        string commandProduct = @"SELECT ArticleProduct AS Артикул,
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

        public New_order()
        {
            InitializeComponent();
            dataGridView2.Columns.Add("Артикул", "Артикул");
            dataGridView2.Columns.Add("Название", "Название");
            dataGridView2.Columns.Add("Количество", "Количество");
            dataGridView2.Columns.Add("Цена", "Цена");
            dataGridView2.Columns.Add("Сумма", "Сумма");
            dataGridView2.Columns.Add("Остаток", "Остаток");
            dataGridView2.Columns["Остаток"].Visible = false;
            dataGridView2.Columns["Количество"].ValueType = typeof(int);
            dataGridView2.Columns["Цена"].ValueType = typeof(decimal);
            dataGridView2.Columns["Сумма"].ValueType = typeof(decimal);
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM `Order`;", con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                label5.Text = (count + 1).ToString();
            }
            label2.Text = Data.UserFIO;
            pictureBox1.ImageLocation = "Resources/photo/picture.png";
            label7.Text = System.DateTime.Now.ToString("dd.MM.yyyy");
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }

        private void New_order_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadClient();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Manager manager = new Manager();
            manager.ShowDialog();
        }
        private void LoadProduct(string command)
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
                    dataGridView1.Columns["Категория"].Visible = false;
                    dataGridView1.Columns["Описание"].Visible = false;
                    dataGridView1.Columns["ProductPhoto"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message.ToString());
            }
        }
        private void LoadClient()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT ClientId, ClientFIO, ClientNumber FROM Client", con);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    comboBox1.DataSource = table;
                    comboBox1.DisplayMember = "ClientFIO";
                    comboBox1.ValueMember = "ClientId";
                    comboBox1.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message.ToString());
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || comboBox1.SelectedIndex == 0) return;
            string SelectedId = comboBox1.SelectedIndex.ToString();
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT ClientNumber FROM Client WHERE ClientId = @Id", con);
                cmd.Parameters.AddWithValue("@Id", SelectedId);
                var result = cmd.ExecuteScalar();
                textBox3.Text = MaskPhone(result?.ToString());
            }
        }
        private string MaskPhone(string phone)
        {
            int digitsStart = phone.IndexOf('(');
            if (digitsStart >= 0)
            {
                string prefix = phone.Substring(0, digitsStart);

                int visibleDigits = Math.Min(phone.Length - digitsStart, 5);
                string maskedPart = new string('*', phone.Length - prefix.Length - visibleDigits);
                string lastDigits = phone.Substring(digitsStart + maskedPart.Length);

                return $"{prefix}{maskedPart}{lastDigits}";
            }
            return phone;
        }

        private void LoadData()
        {
            string finalSql = commandProduct;
            List<string> conditions = new List<string>();
            if (!string.IsNullOrWhiteSpace(currentPoisk))
                conditions.Add(currentPoisk);
            if (conditions.Count > 0)
            {
                finalSql += " WHERE " + string.Join(" AND ", conditions);
            }

            dataGridView1.DataSource = null;
            LoadProduct(finalSql);
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchStr = textBox1.Text.Trim();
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
        private void RecalculateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Сумма"].Value);
            }
            label24.Text = total.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var row = dataGridView1.CurrentRow;
                var article = row.Cells["Артикул"].Value.ToString();
                var name = row.Cells["Название"].Value.ToString();
                var price = Convert.ToDecimal(row.Cells["Цена"].Value);
                var stock = Convert.ToInt32(row.Cells["Количество"].Value);
                if (stock == 0)
                {
                    MessageBox.Show("Товар закончился на складе.");
                    return;
                }
                foreach (DataGridViewRow r in dataGridView2.Rows)
                {
                    if (r.Cells["Артикул"].Value.ToString() == article)
                    {
                        MessageBox.Show("Товар уже в корзине.");
                        return;
                    }
                }
                dataGridView2.Rows.Add(article, name, 1, price, price, stock);
                dataGridView2.ClearSelection();
                dataGridView2.CurrentCell = null;
                textBox2.Text = null;
                pictureBox1.Image = null;
                RecalculateTotal();
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentCell != null)
            {
                var qty = (int)numericUpDown1.Value;
                var stock = Convert.ToInt32(dataGridView2.CurrentRow.Cells["Остаток"].Value);
                if (qty > stock)
                {
                    MessageBox.Show($"Нельзя добавить больше {stock} шт.");
                    numericUpDown1.Value = 0;
                    return;
                }
                if (qty == 0)
                {
                    dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
                    RecalculateTotal();
                    return;
                }
                var price = Convert.ToDecimal(dataGridView2.CurrentRow.Cells["Цена"].Value);
                dataGridView2.CurrentRow.Cells["Количество"].Value = qty;
                dataGridView2.CurrentRow.Cells["Сумма"].Value = price * qty;
                RecalculateTotal();
                numericUpDown1.Value = 0;
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
                RecalculateTotal();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox2.Text = row.Cells["Описание"].Value?.ToString();
                string photo = row.Cells["ProductPhoto"].Value.ToString();
                if (!string.IsNullOrEmpty(photo))
                {
                    string ImagePath = "Resources/photo/" + photo;
                    pictureBox1.ImageLocation = ImagePath;
                }
                else
                {
                    pictureBox1.ImageLocation = "Resources/photo/picture.png";
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте товары в корзину!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите клиента!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();

                    int client = Convert.ToInt32(comboBox1.SelectedValue);
                    int user = Data.UserID;

                    MySqlCommand cmdOrder = new MySqlCommand(
                        @"INSERT INTO `Order`
            (OrderId,
            Client,
            User,
            StatusOrder,
            DateOfRegistration,
            OrderCost)
            VALUES
            (@id,
            @client,
            @user,
            3,
            @date,
            @cost)", con);
                    cmdOrder.Parameters.AddWithValue("@id", label5.Text);
                    cmdOrder.Parameters.AddWithValue("@client", client);
                    cmdOrder.Parameters.AddWithValue("@user", user);
                    cmdOrder.Parameters.AddWithValue("@date", DateTime.Now);
                    cmdOrder.Parameters.AddWithValue("@cost", Convert.ToDecimal(label24.Text));
                    cmdOrder.ExecuteNonQuery();

                    int compId = 0;
                    MySqlCommand cmdCompMax = new MySqlCommand(
                        "SELECT COUNT(CompositionOrderId) FROM CompositionOrder", con);
                    compId = Convert.ToInt32(cmdCompMax.ExecuteScalar());

                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        compId++;
                        MySqlCommand cmdComp = new MySqlCommand(
                            @"INSERT INTO CompositionOrder (CompositionOrderId,
                `Order`,
                Product,
                ProductCount,
                ProductCost)
                VALUES
                (@cid,
                @oid,
                @prod,
                @cnt,
                @cost)", con);
                        cmdComp.Parameters.AddWithValue("@cid", compId);
                        cmdComp.Parameters.AddWithValue("@oid", label5.Text);
                        cmdComp.Parameters.AddWithValue("@prod", row.Cells["Артикул"].Value.ToString());
                        cmdComp.Parameters.AddWithValue("@cnt", Convert.ToInt32(row.Cells["Количество"].Value));
                        cmdComp.Parameters.AddWithValue("@cost", Convert.ToDecimal(row.Cells["Цена"].Value));
                        cmdComp.ExecuteNonQuery();

                        MySqlCommand cmdStock = new MySqlCommand(
                            @"UPDATE Product SET ProductCount = ProductCount - @cnt WHERE ArticleProduct = @prod", con);
                        cmdStock.Parameters.AddWithValue("@cnt", Convert.ToInt32(row.Cells["Количество"].Value));
                        cmdStock.Parameters.AddWithValue("@prod", row.Cells["Артикул"].Value.ToString());
                        cmdStock.ExecuteNonQuery();
                    }
                    string templatePath = Path.Combine(Application.StartupPath, "Resources", "Чек.docx");
                    string savePath = Path.Combine(Application.StartupPath, "Resources", $"Чек_№{label5.Text}.docx");

                    Word.Application wordApp = new Word.Application();
                    wordApp.Visible = false;
                    Word.Document doc = wordApp.Documents.Open(templatePath);
                    try
                    {
                        ReplaceBookmarkText(doc, "OrderID", label5.Text);
                        ReplaceBookmarkText(doc, "OrderDate", DateTime.Now.ToString());
                        ReplaceBookmarkText(doc, "Client", comboBox1.Text);
                        ReplaceBookmarkText(doc, "User", Data.UserFIO);
                        ReplaceBookmarkText(doc, "TotalSum", label24.Text);

                        var rows = new List<DataGridViewRow>();
                        foreach (DataGridViewRow row in dataGridView2.Rows)
                        {
                            if (row.IsNewRow) continue;
                            rows.Add(row);
                        }

                        if (doc.Bookmarks.Exists("Items"))
                        {
                            Word.Range rng = doc.Bookmarks["Items"].Range;
                            Word.Table tbl = doc.Tables.Add(rng, rows.Count + 1, 5);
                            tbl.Borders.Enable = 1;
                            tbl.Range.Font.Name = "Times New Roman";
                            tbl.Range.Font.Size = 11;

                            float[] widths = { 75f, 195f, 50f, 70f, 70f };
                            for (int i = 1; i <= 5; i++)
                                tbl.Columns[i].Width = widths[i - 1];

                            string[] headers = { "Артикул", "Название товара", "Кол-во", "Цена", "Сумма" };
                            for (int i = 0; i < 5; i++)
                            {
                                Word.Cell cell = tbl.Cell(1, i + 1);
                                cell.Range.Text = headers[i];
                                cell.Range.Font.Bold = 1;
                                cell.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                cell.Shading.BackgroundPatternColor = (Word.WdColor)0xE8E8E8;
                            }

                            int r = 2;
                            foreach (DataGridViewRow row in rows)
                            {
                                string article = row.Cells["Артикул"].Value.ToString();
                                string name = row.Cells["Название"].Value.ToString();
                                int count = Convert.ToInt32(row.Cells["Количество"].Value);
                                decimal price = Convert.ToDecimal(row.Cells["Цена"].Value);
                                decimal totalItem = price * count;

                                tbl.Cell(r, 1).Range.Text = article;
                                tbl.Cell(r, 2).Range.Text = name;
                                tbl.Cell(r, 3).Range.Text = count.ToString();
                                tbl.Cell(r, 4).Range.Text = price.ToString("0.00");
                                tbl.Cell(r, 5).Range.Text = totalItem.ToString("0.00");

                                tbl.Cell(r, 3).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                                tbl.Cell(r, 4).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;
                                tbl.Cell(r, 5).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;
                                r++;
                            }
                        }
                        doc.SaveAs(savePath);
                        doc.Close();
                        wordApp.Quit();
                    }
                    finally
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
                    }

                }

                MessageBox.Show("Заказ успешно оформлен!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                inactivityTimer.Stop();
                this.Hide();
                Orders_view orders = new Orders_view();
                orders.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка оформления заказа! " + ex.Message,
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ReplaceBookmarkText(Word.Document doc, string bookmarkName, string text)
        {
            if (doc.Bookmarks.Exists(bookmarkName))
            {
                Word.Range range = doc.Bookmarks[bookmarkName].Range;
                range.Text = text;
                doc.Bookmarks.Add(bookmarkName, range);
            }
        }
        
        private void maskedTextBox1_TextChanged(object sender, EventArgs e)
        {
            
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

        private void New_order_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void New_order_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
