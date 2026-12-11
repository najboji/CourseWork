using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Product_view_commodity_specialist : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        int Id = 0;
        public Product_view_commodity_specialist(int ID)
        {
            InitializeComponent();
            label2.Text = Data.UserFIO;
            label10.Text += ID;
            Id = ID;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }
        string connect = Data.connect;
        string command = $@"SELECT CompositionOrderId,
                        ProductName AS Продукты,
                        CompositionOrder.ProductCount AS Количество,
                        ProductCost AS Цена
                        FROM Compositionorder
                        INNER JOIN Product
                        ON CompositionOrder.Product = Product.ArticleProduct
                        WHERE `Order` = ";

        public void Fill_DataGridView()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(command + Id + ";", con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["CompositionOrderId"].Visible = false;
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }
        }
        private void LoadStatus(){
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT StatusOrderId, StatusOrderName FROM StatusOrder", con);
                DataTable table = new DataTable();
                da.Fill(table);
                comboBox1.DataSource = table;
                comboBox1.DisplayMember = "StatusOrderName";
                comboBox1.ValueMember = "StatusOrderId";
                MySqlCommand cmd = new MySqlCommand("SELECT StatusOrder FROM `Order` WHERE `OrderId` = " + Id + ";", con);
                comboBox1.SelectedIndex = Convert.ToInt32(cmd.ExecuteScalar()) - 1;
                if (comboBox1.SelectedIndex != 1){
                    comboBox1.Enabled = true;
                }
            }
        }
        private void LoadDate(){
            using (MySqlConnection con = new MySqlConnection(connect)){
                con.Open();
                MySqlCommand cmd1 = new MySqlCommand("SELECT DateOfRegistration FROM `Order` WHERE `OrderId` = " + Id + ";", con);
                object result = cmd1.ExecuteScalar();
                label5.Text = result is DateTime dt ? dt.ToString("dd.MM.yyyy") : "";

                MySqlCommand cmd2 = new MySqlCommand("SELECT OrderCost FROM `Order` WHERE `OrderId` = " + Id + ";", con);
                label7.Text += cmd2.ExecuteScalar().ToString();
            }
        }
        private void Product_view_commodity_specialist_Load(object sender, EventArgs e)
        {
            Fill_DataGridView();
            LoadStatus();
            LoadDate();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Orders_view order = new Orders_view();
            order.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    string query = @"UPDATE `Order` 
                                   SET StatusOrder = @StatusOrder
                                   WHERE OrderId = @OrderId;";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@StatusOrder", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@OrderId", Id);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Данные обновлены!");

                    Fill_DataGridView();
                    dataGridView1.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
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

        private void Product_view_commodity_specialist_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Product_view_commodity_specialist_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
