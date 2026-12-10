using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Data
    {
        static public Dictionary<string, int> MyProject = new Dictionary<string, int>();
        static public string UserFIO, UserRole, connect;
        static public string db = "smirnov";
        static public string DefaultUser = "admin";
        static public string DefaultPassword = "admin";
        static public string DefaultName = "Администратор";
        static public int UserID;
    }
}
