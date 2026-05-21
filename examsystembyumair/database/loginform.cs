using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamResultSystem.Forms;

namespace examsystembyumair.database
{
    public partial class loginform : Form
    {
        public loginform()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = textBox2.Text;
            string user = textBox1.Text;
            MainForm m = new MainForm();
            if (user == "admin" && password == "1234")
            {
                m.Show();
                this.Hide();

            }
        }
    }
}
