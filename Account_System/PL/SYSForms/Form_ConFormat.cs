using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Account_System.PL.SYSForms
{
    public partial class Delete : Form
    {
        public Delete()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form_ConFormat_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_DB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txt_ConnMode_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_ServerName.Focus();
            }
        }

        private void txt_ServerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_DB.Focus();
            }
        }

        private void txt_DB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_UserDB.Focus();
            }
        }

        private void txt_PassDB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_SaveServer.Focus();
            }
        }

        private void txt_UserDB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_PassDB.Focus();
            }
        }

        private void btn_BrowseServer_Click(object sender, EventArgs e)
        {
            txt_ConnMode.Text   = Properties.Settings.Default.Mode;
            txt_ServerName.Text = Properties.Settings.Default.Server;
            txt_DB.Text         = Properties.Settings.Default.DB;
            txt_UserDB.Text     = Properties.Settings.Default.User;
            txt_PassDB.Text     = Properties.Settings.Default.Password;
        }

        private void btn_SaveServer_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Mode        = txt_ConnMode.Text;
            Properties.Settings.Default.Server      = txt_ServerName.Text;
            Properties.Settings.Default.DB          = txt_DB.Text;
            Properties.Settings.Default.User        = txt_UserDB.Text;
            Properties.Settings.Default.Password    = txt_PassDB.Text;

            Properties.Settings.Default.Save();
            MessageBox.Show("Data Was Saved, Done!");
        }

        private void btn_NewServer_Click(object sender, EventArgs e)
        {
            txt_ConnMode.Enabled = true;
            txt_ConnMode.Text = "";

            txt_ServerName.Enabled = true;
            txt_ServerName.Text = "";

            txt_DB.Enabled = true;
            txt_DB.Text = "";

            txt_UserDB.Enabled = true;
            txt_UserDB.Text = "";

            txt_PassDB.Enabled = true;
            txt_PassDB.Text = "";

            btn_SaveServer.Enabled = true;

            txt_ConnMode.Focus();

        }

        private void btn_ExitServer_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Mode        = null;
            Properties.Settings.Default.Server      = null;
            Properties.Settings.Default.DB          = null;
            Properties.Settings.Default.User        = null;
            Properties.Settings.Default.Password    = null;

            MessageBox.Show("Data Was Deleted!");

        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_ConnMode_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
