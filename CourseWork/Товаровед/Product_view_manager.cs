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

namespace WindowsFormsApp1
{
    public partial class Product_view_manager : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        int Id = 0;
        public Product_view_manager(int ID)
        {
            InitializeComponent();
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            label2.Text = Data.UserFIO;
            label10.Text += ID;
            Id = ID;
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
                    MySqlCommand cmd = new MySqlCommand(command + Id +";", con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.Columns["CompositionOrderId"].Visible = false;

                    MySqlCommand cmd1 = new MySqlCommand("SELECT DateOfRegistration FROM `Order` WHERE `OrderId` = " + Id + ";", con);

                    object result = cmd1.ExecuteScalar();
                    label5.Text = result is DateTime dt? dt.ToString("dd.MM.yyyy") : "";


                    MySqlCommand cmd2 = new MySqlCommand("SELECT OrderCost FROM `Order` WHERE `OrderId` = " + Id + ";", con);
                    label7.Text += cmd2.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка! " + ex.Message.ToString());
            }
        }
        private void Product_view_manager_Load(object sender, EventArgs e)
        {
            Fill_DataGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Orders orders = new Orders();
            orders.ShowDialog();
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

        private void Product_view_manager_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Product_view_manager_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
