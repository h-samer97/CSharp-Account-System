using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Account_System.BL.Users;

namespace Account_System.PL
{
    public partial class Form_Login : Form
    {
        public object BL { get; private set; }

        public Form_Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public void btn_login_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            BL.Users.Login login = new Account_System.BL.Users.Login();

            dt = login.LoginTest(txt_user.Text, txt_pwd.Text);
            
            if(dt.Rows.Count > 0)
            {
                this.Hide();
                Form_Main fm = new PL.Form_Main();
                Program.userName = txt_user.Text;
                fm.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username OR Password!", "Error Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_login_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void txt_user_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form_Login_Load(object sender, EventArgs e)
        {

        }
    }
}
