using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Configuration;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Special_capabilities : Form
    {
        int InactivityTimeoutSeconds;
        Timer inactivityTimer;
        DateTime lastActivity;
        string sqlPath = "";
        string connect = Data.connect;
        public Special_capabilities(bool enabled)
        {
            InitializeComponent();
            button1.Enabled = false;
            button2.Enabled = false;
            lastActivity = DateTime.Now;
            inactivityTimer = new Timer { Interval = 1000 };
            inactivityTimer.Tick += timer1_Tick;
            inactivityTimer.Start();
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            InactivityTimeoutSeconds = Convert.ToInt32(currentConfig.AppSettings.Settings["inactive"].Value);
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (enabled == false)
            {
                button3.Enabled = false;
                return;
            }
            Load_Tables();
            comboBox1.TextChanged += ValidateForm;
            comboBox2.TextChanged += ValidateForm;
        }
        private void ValidateForm(object sender, EventArgs e)
        {
            bool import = comboBox1.SelectedIndex != -1;
            bool export = comboBox2.SelectedIndex != -1;
            button1.Enabled = import;
            button2.Enabled = export;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            this.Hide();
            Administrator admin = new Administrator(true);
            admin.ShowDialog();
        }

        public void Load_Tables()
        {
            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SHOW TABLES", con);
                DataTable dataTable = new DataTable();
                da.Fill(dataTable);

                string column = $"Tables_in_{Data.db}";

                comboBox1.DataSource = dataTable.Copy();
                comboBox1.DisplayMember = column;
                comboBox1.ValueMember = column;
                comboBox1.SelectedIndex = -1;

                comboBox2.DataSource = dataTable.Copy();
                comboBox2.DisplayMember = column;
                comboBox2.ValueMember = column;
                comboBox2.SelectedIndex = -1;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "SQL файлы (*.sql)|*.sql|Все файлы (*.*)|*.*";
                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;
                sqlPath = openFileDialog.FileName;
            }

            try
            {
                string sqlText = File.ReadAllText(sqlPath, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(sqlText))
                {
                    MessageBox.Show("Файл пуст.", "Ошибка импорта",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                sqlText = System.Text.RegularExpressions.Regex.Replace(
                    sqlText, @"\bINSERT\s+INTO\b", "REPLACE INTO",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                sqlText = "SET FOREIGN_KEY_CHECKS=0;\n" + sqlText;

                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    MySqlScript script = new MySqlScript(con, sqlText);
                    script.Execute();

                    MessageBox.Show("Импорт завершён.", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                comboBox1.SelectedIndex = -1;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка MySQL: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string savePath = "";
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "SQL файлы (*.sql)|*.sql|Все файлы (*.*)|*.*";
                saveFileDialog.FileName = comboBox2.Text + ".sql";
                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;
                savePath = saveFileDialog.FileName;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();

                    string tableName = comboBox2.Text;

                    DataTable schema = new DataTable();
                    MySqlDataAdapter schemaDa = new MySqlDataAdapter(
                        $"SELECT * FROM `{tableName}` LIMIT 1;", con);
                    schemaDa.Fill(schema);

                    if (schema.Columns.Count == 0)
                    {
                        MessageBox.Show("Не удалось получить структуру таблицы.",
                            "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine($"DROP TABLE IF EXISTS `{tableName}`;");
                    sql.Append($"CREATE TABLE `{tableName}` (\n");

                    var columnsInfo = new List<string>();
                    MySqlCommand colsCmd = new MySqlCommand(
                        @"SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE, COLUMN_KEY, EXTRA
                  FROM INFORMATION_SCHEMA.COLUMNS
                  WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @tbl
                  ORDER BY ORDINAL_POSITION;", con);
                    colsCmd.Parameters.AddWithValue("@db", con.Database);
                    colsCmd.Parameters.AddWithValue("@tbl", tableName);

                    List<string> columnNames = new List<string>();
                    using (MySqlDataReader reader = colsCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString("COLUMN_NAME");
                            string type = reader.GetString("COLUMN_TYPE");
                            string nullable = reader.GetString("IS_NULLABLE") == "YES" ? "NULL" : "NOT NULL";
                            string extra = reader.GetString("EXTRA");
                            string key = reader.GetString("COLUMN_KEY");

                            string line = $"  `{name}` {type} {nullable}";
                            if (extra.Contains("auto_increment"))
                                line += " AUTO_INCREMENT";
                            if (key == "PRI")
                                line += " PRIMARY KEY";
                            columnsInfo.Add(line);
                            columnNames.Add(name);
                        }
                    }
                    sql.Append(string.Join(",\n", columnsInfo));
                    sql.Append("\n) CHARACTER SET utf8mb4;\n\n");

                    MySqlCommand dataCmd = new MySqlCommand($"SELECT * FROM `{tableName}`;", con);
                    using (MySqlDataReader reader = dataCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var values = new List<string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i))
                                {
                                    values.Add("NULL");
                                }
                                else
                                {
                                    object val = reader.GetValue(i);

                                    if (val is string || val is DateTime)
                                    {
                                        values.Add("'" + val.ToString()
                                            .Replace("\\", "\\\\")
                                            .Replace("'", "\\'") + "'");
                                    }
                                    else
                                    {
                                        values.Add(val.ToString());
                                    }
                                }
                            }
                            sql.Append($"INSERT INTO `{tableName}` " +
                                $"({string.Join(", ", columnNames.Select(c => $"`{c}`"))}) " +
                                $"VALUES ({string.Join(", ", values)});\n");
                        }
                    }

                    File.WriteAllText(savePath, sql.ToString(), Encoding.UTF8);

                    MessageBox.Show("Экспорт завершён успешно!",
                        "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                comboBox2.SelectedIndex = -1;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка MySQL: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "SQL файлы (*.sql)|*.sql";
            sfd.FileName = "backup_smirnov.sql";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();
                    File.WriteAllText(sfd.FileName, BuildDump(con), Encoding.UTF8);
                }

                MessageBox.Show("Резервная копия создана:\n" + sfd.FileName,
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка копирования: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string BuildDump(MySqlConnection con)
        {
            var sql = new StringBuilder();

            sql.AppendLine($"DROP DATABASE IF EXISTS `{con.Database}`;");
            sql.AppendLine($"CREATE DATABASE `{con.Database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;");
            sql.AppendLine($"USE `{con.Database}`;");
            sql.AppendLine();

            var tables = new List<string>();
            using (MySqlCommand cmd = new MySqlCommand("SHOW TABLES", con))
            using (MySqlDataReader reader = cmd.ExecuteReader())
                while (reader.Read())
                    tables.Add(reader.GetString(0));

            foreach (string table in tables)
            {
                var cols = new List<string>();
                var colNames = new List<string>();

                using (MySqlCommand cmd = new MySqlCommand(
                    @"SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE, COLUMN_KEY, EXTRA
          FROM INFORMATION_SCHEMA.COLUMNS
          WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @tbl
          ORDER BY ORDINAL_POSITION", con))
                {
                    cmd.Parameters.AddWithValue("@db", con.Database);
                    cmd.Parameters.AddWithValue("@tbl", table);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                        {
                            string part = $"  `{reader.GetString(0)}` {reader.GetString(1)} " +
                                          (reader.GetString(2) == "YES" ? "NULL" : "NOT NULL");
                            if (reader.GetString(4).Contains("auto_increment"))
                                part += " AUTO_INCREMENT";
                            if (reader.GetString(3) == "PRI")
                                part += " PRIMARY KEY";
                            cols.Add(part);
                            colNames.Add(reader.GetString(0));
                        }
                }

                string colsList = string.Join(", ", colNames.Select(c => $"`{c}`"));

                sql.AppendLine($"DROP TABLE IF EXISTS `{table}`;");
                sql.AppendLine($"CREATE TABLE `{table}` (\n{string.Join(",\n", cols)}\n) CHARACTER SET utf8mb4;");

                using (MySqlCommand cmd = new MySqlCommand($"SELECT * FROM `{table}`", con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                    while (reader.Read())
                    {
                        var values = Enumerable.Range(0, reader.FieldCount).Select(i =>
                        {
                            if (reader.IsDBNull(i)) return "NULL";
                            object val = reader.GetValue(i);
                            if (val is string)
                                return "'" + val.ToString().Replace("\\", "\\\\").Replace("'", "\\'") + "'";
                            if (val is DateTime)
                                return "'" + ((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss") + "'";
                            return Convert.ToString(val, System.Globalization.CultureInfo.InvariantCulture);
                        });
                        sql.AppendLine($"INSERT INTO `{table}` ({colsList}) VALUES ({string.Join(", ", values)});");
                    }

                sql.AppendLine();
            }

            return sql.ToString();
        }
    

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "SQL файлы (*.sql)|*.sql";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            if (MessageBox.Show("Восстановление перезапишет текущие данные.\n\nПродолжить?",
                "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {

                using (MySqlConnection con = new MySqlConnection(connect))
                {
                    con.Open();

                    new MySqlCommand(
                        "CREATE DATABASE IF NOT EXISTS `smirnov` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;",
                        con).ExecuteNonQuery();

                    string scriptText = File.ReadAllText(ofd.FileName, Encoding.UTF8);

                    if (!scriptText.Contains("USE `smirnov`"))
                        scriptText = "USE `smirnov`;\n" + scriptText;

                    new MySqlScript(con, scriptText).Execute();
                }

                MessageBox.Show("База данных восстановлена.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Load_Tables();
                button3.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка восстановления: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Special_capabilities_Load(object sender, EventArgs e)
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

        private void Special_capabilities_MouseMove(object sender, MouseEventArgs e)
        {
            lastActivity = DateTime.Now;
        }

        private void Special_capabilities_KeyDown(object sender, KeyEventArgs e)
        {
            lastActivity = DateTime.Now;
        }
    }
}
