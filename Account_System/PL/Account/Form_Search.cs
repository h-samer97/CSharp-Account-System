using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Account_System.PL.Account
{
    public partial class Form_Search : Form
    {
        public bool Is_OK = false;
        public Form_Search()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            BL.Accounts.CLS_Account CA = new BL.Accounts.CLS_Account();
            dgv_search.DataSource = CA.Search_In_Account(txt_search.Text);
            dgv_search.Columns[0].HeaderText = "Account Number";
            dgv_search.Columns[1].Visible = false;
            dgv_search.Columns[2].HeaderText = "Account Name";
            dgv_search.Columns[3].Visible = false;
            dgv_search.Columns[4].Visible = false;
            dgv_search.Columns[5].Visible = false;
            dgv_search.Columns[6].Visible = false;
            dgv_search.Columns[7].Visible = false;
            dgv_search.Columns[8].Visible = false;
        }

        private void dgv_search_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Is_OK = true;
            this.Close();
        }

        private void dgv_search_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
