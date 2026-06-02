using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo
{
    internal class MyConnection
    {
        static public string connectionstring = @"Database=demo2; password=qwerty; user=root; charset=utf8mb4; data source=localhost";
        static public MySqlConnection myconnect;
        static public MySqlCommand mycommand;
        static public MySqlDataAdapter myadapter;
        static public string roll;
        static public string login;
        static public string fio;
        static public bool OpenBd()
        {
            try
            {
                myconnect = new MySqlConnection(connectionstring);
                myconnect.Open();
                mycommand = new MySqlCommand();
                mycommand.Connection = myconnect;
                myadapter = new MySqlDataAdapter(mycommand);
                return true;
            }
            catch
            {
                MessageBox.Show("Ошибка подключения к БД", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
      static  public void CloseBd()
        {
            myconnect.Close();
        }
    }
}
