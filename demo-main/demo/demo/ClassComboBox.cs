using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo
{
    internal class ClassComboBox
    {
        static public void GetComboBox(ComboBox cmb, string table, string name, string id, bool addAll = false)
        {
            try
            {
                MyConnection.mycommand.CommandText = $@"Select * from {table} order by {name}";
                DataTable dt = new DataTable();
                MyConnection.myadapter.Fill(dt);
                if (addAll)
                {
                    DataRow dr = dt.NewRow();
                    dr[id] = 0;
                    dr[name] = "Все записи";
                    dt.Rows.InsertAt(dr, 0);
                }
                cmb.DataSource = dt;
                cmb.DisplayMember = name;
                cmb.ValueMember = id;
                cmb.SelectedIndex = 0;
            }
            catch
            {
                
            }
        }

    }
}
