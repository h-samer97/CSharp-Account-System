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
    public partial class curr : Form
    {
        BL.SYSForms.CLS_SYSForm CR = new BL.SYSForms.CLS_SYSForm();
        public curr()
        {
            InitializeComponent();
            Show();

        }

        void Show()
        {
            dgv_curr.DataSource = CR.Get_All_Curr();
            dgv_curr.Columns[0].HeaderText = "Curr NO";
            dgv_curr.Columns[1].HeaderText = "Curr Name";
            dgv_curr.Columns[2].Visible = false;
            dgv_curr.Columns[3].Visible = false;
            dgv_curr.Columns[4].Visible = false;
            dgv_curr.Columns[5].Visible = false;
            dgv_curr.Columns[6].Visible = false;
        }

        void clearance()
        {
            btn_curr_edit.Enabled = true;
            foreach (var control in grp_curr_input.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                    ((TextBox)control).Enabled = true;
                }
            }
            txt_curr_acc_name.Focus();
            rb_curr_frign.Enabled = true;
            rb_curr_local.Enabled = true;
        }

        private void btn_cash_new_Click(object sender, EventArgs e)
        {
            clearance();
        }

        private void curr_Load(object sender, EventArgs e)
        {

        }

        private void btn_curr_save_Click(object sender, EventArgs e)
        {
            BL.SYSForms.CLS_SYSForm CC = new BL.SYSForms.CLS_SYSForm();

                
            try
            {

                int rb_type = 0;

                if (rb_curr_frign.Checked)
                {
                    rb_type = 1;
                } else if(rb_curr_local.Checked)
                {
                    rb_type = 2;
                }

                CC.Curr_Add(
                    txt_curr_acc_name.Text,
                    txt_curr_symbol.Text,
                    Convert.ToDouble(txt_curr_exch.Text),
                    txt_curr_part.Text,
                    Convert.ToInt32(rb_type)
                    );

                Show();

                MessageBox.Show("Successfully", "Process Save Curr", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch(Exception error)
            {
                MessageBox.Show(Convert.ToString(error), "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgv_curr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clearance();
            txt_curr_acc_no.Text    = dgv_curr.CurrentRow.Cells[0].Value.ToString();
            txt_curr_acc_name.Text  = dgv_curr.CurrentRow.Cells[1].Value.ToString();
            txt_curr_symbol.Text    = dgv_curr.CurrentRow.Cells[2].Value.ToString();
            txt_curr_exch.Text      = dgv_curr.CurrentRow.Cells[3].Value.ToString();
            txt_curr_part.Text      = dgv_curr.CurrentRow.Cells[4].Value.ToString();
    
                if(dgv_curr.CurrentRow.Cells[6].Value.ToString() == "1")
                {
                rb_curr_local.Checked = true;
                } else if(dgv_curr.CurrentRow.Cells[6].Value.ToString() == "2")
                {
                rb_curr_frign.Checked = true;
                }
        }

        private void btn_curr_edit_Click(object sender, EventArgs e)
        {
            BL.SYSForms.CLS_SYSForm CU = new BL.SYSForms.CLS_SYSForm();
            try
            {
                int rb_type = 0;

                if (rb_curr_frign.Checked) { rb_type = 1; }
                else if (rb_curr_local.Checked) { rb_type = 2; }

                int Curr_NO = Convert.ToInt32(dgv_curr.CurrentRow.Cells[0].Value);

                CU.Curr_Edit(
                    Curr_NO,
                    txt_curr_acc_name.Text,
                    txt_curr_symbol.Text,
                    Convert.ToDouble(txt_curr_exch.Text),
                    txt_curr_part.Text,
                    Convert.ToInt32(rb_type)
                    );
                Show();

                MessageBox.Show("Successfully", "Process Update Curr", MessageBoxButtons.OK, MessageBoxIcon.Information);

                foreach(var control in this.grp_curr_input.Controls)
                {
                    if(control is TextBox)
                    {
                        ((TextBox)control).Text = "";
                    }
                    btn_curr_edit.Enabled = false;
                }

            }
            catch (Exception error)
            {
                MessageBox.Show(Convert.ToString(error), "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_curr_delete_Click(object sender, EventArgs e)
        {
            BL.SYSForms.CLS_SYSForm CD = new BL.SYSForms.CLS_SYSForm();

            try
            {
               
                if(MessageBox.Show("Do You Want Delete This Record?", "Process Delete Curr", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    CD.Curr_Delete(Convert.ToInt32(dgv_curr.CurrentRow.Cells[0].Value));
                    Show();
                    MessageBox.Show("This Record Eas Deleted!", "Delete Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch(Exception error)
            {
                MessageBox.Show(Convert.ToString(error), "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btn_curr_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
