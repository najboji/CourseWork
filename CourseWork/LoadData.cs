using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class LoadData
    {
        const string DatabaseName = "smirnov";
        const string DumpFileName = "dump.sql";

        public static void EnsureDatabaseExists()
        {
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            string h = currentConfig.AppSettings.Settings["host"].Value;
            string u = currentConfig.AppSettings.Settings["uid"].Value;
            string p = currentConfig.AppSettings.Settings["pwd"].Value;

            Data.connect = $"host={h};uid={u};pwd={p};";
            string connect = Data.connect;

            using (MySqlConnection con = new MySqlConnection(connect))
            {
                try
                {
                    con.Open();

                    MessageBox.Show($"СУБД доступна по адресу {h}");

                    con.Close();
                }
                catch (Exception)
                {
                    DialogResult res = MessageBox.Show($"Ошибка подключения\nНастроить подключение?", "ОШИБКА", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                    if (res != DialogResult.Yes)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        Settings settings = new Settings();
                        settings.ShowDialog();
                    }
                }
            }


            using (MySqlConnection con = new MySqlConnection(connect))
            {
                con.Open();

                using (MySqlCommand cmd = new MySqlCommand(
                    "SELECT SCHEMA_NAME FROM information_schema.SCHEMATA " +
                    "WHERE SCHEMA_NAME = @db;", con))
                {
                    cmd.Parameters.AddWithValue("@db", DatabaseName);
                    if (cmd.ExecuteScalar() != null)
                        return;
                }
                DialogResult res1 = MessageBox.Show($"База данных не обнаружена.\nВосстановить ее?", "Ошибка БД", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (res1 == DialogResult.Yes)
                {
                    string dumpPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Resources", "dump", DumpFileName);

                    if (!File.Exists(dumpPath))
                    {
                        MessageBox.Show("База данных не найдена, а файл восстановления \"" +
                            DumpFileName + "\" отсутствует.\n\nПриложение не может запуститься.",
                            "Нет базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Environment.Exit(1);
                        return;
                    }

                    string scriptText = File.ReadAllText(dumpPath, Encoding.UTF8);

                    if (scriptText.Length > 0 && scriptText[0] == '\uFEFF')
                        scriptText = scriptText.Substring(1);

                    if (!scriptText.TrimStart().StartsWith("USE", StringComparison.OrdinalIgnoreCase))
                        scriptText = "USE `" + DatabaseName + "`;\n" + scriptText;

                    using (MySqlCommand createCmd = new MySqlCommand(
                        "CREATE DATABASE IF NOT EXISTS `" + DatabaseName +
                        "` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;", con))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    MySqlScript script = new MySqlScript(con, scriptText);

                    script.Delimiter = ";";
                    script.Execute();
                }
            }
        }
    }
}
