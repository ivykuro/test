using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo
{
    public partial class allTovar : Form
    {
        public allTovar()
        {
            InitializeComponent();
            ClassComboBox.GetComboBox(comboBox1, "roll", "nameRoll", "idRoll");
        }

        private void allTovar_Load(object sender, EventArgs e)
        {

        }
    }
}
