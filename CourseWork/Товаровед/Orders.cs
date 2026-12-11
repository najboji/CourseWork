using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace WindowsFormsApp1
{
    public partial class Orders : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        public Orders()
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
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }
        string connect = Data.connect;
        string command = @"SELECT OrderId,
                        ClientFIO AS Клиент,
                        UserFIO AS Пользователь,
                        StatusOrderName AS Статус,
                        DateOfRegistration AS Дата_Оформления,
                        OrderCost AS Стоимость
                        FROM `Order`
                        INNER JOIN Client
                        ON `Order`.Client = Client.ClientId
                        INNER JOIN User
                        ON `Order`.User = User.UserId
                        INNER JOIN StatusOrder
                        ON `Order`.StatusOrder = StatusOrder.StatusOrderId";

        private string currentPoisk = "";
        private string currentFilter = "";
        private string currentSort = "";
        public int originalTotalCount = 0;
        public int ID = 0;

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
                    dataGridView1.Columns["OrderId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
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
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM product", con);
                originalTotalCount = Convert.ToInt32(cmd.ExecuteScalar());

                MySqlCommand cmd1 = new MySqlCommand("SELECT SUM(OrderCost) FROM `Order`", con);
                label15.Text = Convert.ToString(cmd1.ExecuteScalar());

            }
            label6.Text = originalTotalCount.ToString();
        }
        private void Orders_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ID != 0)
            {
                inactivityTimer.Stop();
                this.Hide();
                Product_view_commodity_specialist prod = new Product_view_commodity_specialist(ID);
                prod.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Выберите запись!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Commodity_specialist spec = new Commodity_specialist();
            spec.ShowDialog();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns["Статус"] != null)
            {
                var cellValue = dataGridView1.Rows[e.RowIndex].Cells["Статус"].Value;

                if (cellValue != null)
                {
                    string status = cellValue.ToString();

                    switch (status)
                    {
                        case "Отменен":
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Silver;
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                            break;

                        case "Выполнен":
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(0, 192, 0);
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                            break;

                        case "Выполняется":
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 0);
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                            break;

                        default:
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
                            dataGridView1.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Empty;
                            break;
                    }
                }
            }
            if ((e.ColumnIndex == dataGridView1.Columns["Клиент"].Index || e.ColumnIndex == dataGridView1.Columns["Пользователь"].Index) && e.Value != null)
            {
                string FIO = e.Value.ToString();
                string[] arrayFIO = FIO.Split(' ');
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
                e.FormattingApplied = true;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string searchStr = textBox2.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchStr))
            {
                currentPoisk = $"ClientFIO LIKE '%{searchStr}%'";
            }
            else
            {
                currentPoisk = "";
            }
            LoadData();
        }

        private void comboBox2_TextChanged(object sender, EventArgs e)
        {
            int i = comboBox2.SelectedIndex;
            switch (i)
            {
                case 0:
                    currentSort = "OrderCost ASC";
                    break;
                case 1:
                    currentSort = "OrderCost DESC";
                    break;
                case 2:
                    currentSort = "";
                    break;
            }
            LoadData();
        }
        private void SelectedStatus()
        {
            if (checkBox1.Checked && checkBox2.Checked)
            {
                currentFilter = "";
            }
            else if (checkBox1.Checked)
            {
                currentFilter = "StatusOrderName LIKE 'отменен'";
            }
            else if (checkBox2.Checked)
            {
                currentFilter = "StatusOrderName LIKE 'выполнен'";
            }
            else if (checkBox3.Checked)
            {
                currentFilter = "StatusOrderName LIKE 'выполняется'";
            }
            else
            {
                currentFilter = "";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SelectedStatus();
            LoadData();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            SelectedStatus();
            LoadData();
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            SelectedStatus();
            LoadData();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                ID = Convert.ToInt32(row.Cells["OrderId"].Value);
                button1.Enabled = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для отчёта!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Excel.Application excel = new Excel.Application();
            Excel.Workbook workbook = excel.Workbooks.Add();
            Excel.Worksheet sheet = (Excel.Worksheet)workbook.Sheets[1];
            int col = 1;
            foreach (DataGridViewColumn c in dataGridView1.Columns)
            {
                if (c.Visible)
                {
                    sheet.Cells[1, col] = c.HeaderText;
                    col++;
                }
            }
            int row = 2;
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if (!r.IsNewRow)
                {
                    col = 1;
                    foreach (DataGridViewCell cell in r.Cells)
                    {
                        if (dataGridView1.Columns[cell.ColumnIndex].Visible)
                        {
                            sheet.Cells[row, col] = cell.Value?.ToString() ?? "";
                            col++;
                        }
                    }
                    row++;
                }
            }
            sheet.Cells[1, 1].EntireRow.Font.Bold = true;
            sheet.Columns.AutoFit();

            excel.Visible = true;
        }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'Я')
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

        private void Orders_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Orders_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
