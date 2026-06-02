using demo.MyForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo
{
    internal class ClassTovar
    {
        static public void GettAllTovar(FlowLayoutPanel panel)
        {
            try
            {
                panel.Controls.Clear();
                MyConnection.mycommand.CommandText = $@"";
                using (MySqlDataReader reader = MyConnection.mycommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader[""].ToString();
                        ucTovar uctovar = new ucTovar();
                        panel.Controls.Add(uctovar);
                    }
                }

            }
            catch
            {

            }
        }
        static public bool DeleteTovar(string id)
        {
            try
            {
                MyConnection.mycommand.CommandText = $@"Select id from table where id='{id}'";
                if (MyConnection.mycommand.ExecuteScalar() != null)
                {
                    MessageBox.Show("нельзя удалить ");
                    return false;
                }
                MyConnection.mycommand.CommandText = $@"Delete from table where id='{id}' ";
                if (MyConnection.mycommand.ExecuteNonQuery() != 0)
                    {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
