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
    public partial class avtorization : Form
    {
        public avtorization()
        {
            InitializeComponent();
        }

        private void avtorization_Load(object sender, EventArgs e)
        {
            if (MyConnection.OpenBd() == false)
            {
                this.Close();
            }
        }

        private void avtorization_FormClosing(object sender, FormClosingEventArgs e)
        {
            MyConnection.CloseBd();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClassUsers.Avtorization(loginTxt.Text, passTxt.Text);
            ClassUsers.GetFioUser(loginTxt.Text, passTxt.Text);
            switch (MyConnection.roll)
            {
                case "0":
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case "1":
                    this.Hide();
                    allTovar allTovar = new allTovar();
                    allTovar.Show();
                    break;
            }
        }
    }
}
