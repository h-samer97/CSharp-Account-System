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
    public partial class Form_Cash : Form
    {
        BL.SYSForms.CLS_SYSForm SF = new BL.SYSForms.CLS_SYSForm();
        public Form_Cash()
        {
            InitializeComponent();
        }

        public void Show()
        {
            dgv_cash_cash.DataSource = SF.Get_All_Cash(Convert.ToInt32(txt_cash_acc_function.Text));
            dgv_cash_cash.Columns[0].HeaderText = "Account Number";
            dgv_cash_cash.Columns[1].HeaderText = "Account Name";
            //dgv_cash_cash.Columns[2].Visible = false;
        }

        private void btn_cash_vshow_Click(object sender, EventArgs e)
        {
            Show();
        }

        private void btn_cash_new_Click(object sender, EventArgs e)
        {
            txt_cash_acc_name.Text = string.Empty;
            txt_cash_acc_no.Text = string.Empty;
            txt_cash_acc_no.Enabled = true;
            txt_cash_acc_no.Focus();
        }

        private void btn_cash_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_cash_acc_no_KeyDown(object sender, KeyEventArgs e)
        {
            PL.Account.Form_Search FS = new Account.Form_Search();

            if (e.KeyCode == Keys.Enter) { 

                FS.txt_search.Text = txt_cash_acc_no.Text;
                FS.ShowDialog();
            }

            if (FS.Is_OK == true)
            {
                txt_cash_acc_no.Text = FS.dgv_search.CurrentRow.Cells[0].Value.ToString();
                txt_cash_acc_name.Text = FS.dgv_search.CurrentRow.Cells[2].Value.ToString();
                btn_cash_save.Focus();
            }
        }

        private void txt_cash_acc_no_TextChanged(object sender, KeyEventArgs e)
        {

        }

        private void txt_cash_acc_function_TextChanged(object sender, EventArgs e)
        {
           
        }

        public void btn_cash_delete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Delete Account?", "Delete Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                try
                {
                    BL.Accounts.CLS_Account DA = new BL.Accounts.CLS_Account();
                    DA.Delete_Cash(Convert.ToInt32(txt_cash_acc_no.Text), Convert.ToInt32(txt_cash_acc_function.Text));
                    MessageBox.Show("Account Was Deleted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception error)
                {

                    MessageBox.Show(Convert.ToString(error), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void dgv_cash_cash_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_cash_acc_no.Text = dgv_cash_cash.CurrentRow.Cells[0].Value.ToString();
            txt_cash_acc_name.Text = dgv_cash_cash.CurrentRow.Cells[1].Value.ToString();
        }

        private void Form_Cash_Load(object sender, EventArgs e)
        {
            Show();
        }

        private void txt_cash_acc_no_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_cash_save_Click(object sender, EventArgs e)
        {
            try
            {
                SF.Add_Cash(Convert.ToInt32(txt_cash_acc_no.Text), txt_cash_acc_name.Text, Convert.ToInt32(txt_cash_acc_function.Text));

                MessageBox.Show("These Record Was Saved", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Show();

            } catch(Exception error)
            {
                MessageBox.Show(Convert.ToString(error), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_cash_cash_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
