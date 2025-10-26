using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Account_System.BL.Journal
{
    public partial class Form_Journal : Form
    {
        BL.SYSForms.CLS_SYSForm CR = new SYSForms.CLS_SYSForm();
        BL.Journal.CLS_Journal CJ = new CLS_Journal();
        BL.Accounts.CLS_Account CLA = new Accounts.CLS_Account();
        public Form_Journal()
        {
            InitializeComponent();
            Show();
        }


        void Show()
        {
            cb_journal_curr.DataSource = CR.Get_All_Curr();
            cb_journal_curr.DisplayMember = "Curr_ANAME";
            cb_journal_curr.ValueMember = "Curr_NO";
        }
        void EnterRow()
        {
            double TD = Convert.ToDouble(txt_journal_debit.Text) * Convert.ToDouble(txt_journal_exch.Text);
            double TC = Convert.ToDouble(txt_journal_credit.Text) * Convert.ToDouble(txt_journal_exch.Text);
            dgv_journal.Rows.Add(
                    txt_jouranl_const_no.Text,
                    txt_journal_acc_no.Text,
                    txt_journal_acc_name.Text,
                    txt_journal_debit.Text,
                    txt_journal_credit.Text,
                    cb_journal_curr.SelectedValue,
                    cb_journal_curr.SelectedText,
                    txt_journal_exch.Text,
                    txt_journal_acc_note.Text,
                    TD,
                    TC

                );
        }
        void Clear()
        {
            txt_journal_acc_no.Text = string.Empty;
            txt_journal_acc_no.Focus();
            txt_journal_acc_name.Text = string.Empty;
            txt_journal_debit.Text = "0.00";
            txt_journal_credit.Text = "0.00";
           
            txt_journal_acc_note.Text = string.Empty;
        }
        void TotalBal()
        {
            double T_Debit  = 0;
            double T_Credit = 0;

            for(int i = 0; i < dgv_journal.Rows.Count; i++)
            {
                T_Debit = T_Debit + Convert.ToDouble(dgv_journal.Rows[i].Cells[9].Value);
                T_Credit = T_Credit + Convert.ToDouble(dgv_journal.Rows[i].Cells[10].Value);
            }
            txt_total_debit.Text = T_Debit.ToString("0.00");
            txt_total_credit.Text = T_Credit.ToString("0.00");
            txt_total_deffrint.Text = (T_Debit - T_Credit).ToString("0.00");

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dgv_journal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            int Journal_Min = Convert.ToInt32(CJ.Get_Journal_First().Rows[0][0].ToString());

            if (Convert.ToInt32(txt_journal_no.Text) == Journal_Min)
            {
                MessageBox.Show("This is First Record Account", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                txt_journal_no.Text = (Convert.ToInt32(txt_journal_no.Text) - 1).ToString();
            }
        }

        private void txt_journal_acc_no_KeyDown(object sender, KeyEventArgs e)
        {
            PL.Account.Form_Search FS = new PL.Account.Form_Search();
            if(e.KeyCode == Keys.Enter)
            {
                FS.txt_search.Text = txt_journal_acc_no.Text;
                FS.ShowDialog();
                if(FS.Is_OK == true)
                {
                    txt_journal_acc_no.Text = FS.dgv_search.CurrentRow.Cells[0].Value.ToString();
                    txt_journal_acc_name.Text = FS.dgv_search.CurrentRow.Cells[2].Value.ToString();
                }
                    txt_journal_debit.Focus();
            }
        }

        private void cb_journal_curr_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CR.Get_Curr_Exch(cb_journal_curr.Text);
            if(DT.Rows.Count > 0)
            {
                txt_journal_exch.Text = DT.Rows[0][2].ToString();
                txt_journal_acc_note.Focus();
            }
        }

        public void btn_enter_Click(object sender, EventArgs e)
        {

            if (txt_journal_acc_no.Text == "")
            {
                MessageBox.Show("Invalid Data", "Error Type", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;

            }
            if (txt_journal_debit.Text == "0.00" && txt_journal_credit.Text == "0.00")
            {
                MessageBox.Show("Dont Exist Debit OR Credit", "Error Type", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txt_journal_exch.Text == "")
            {
                MessageBox.Show("Invalid Exch", "Error Type", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }

            for (int i = 0; i < dgv_journal.Rows.Count; i++)
            {
                if(dgv_journal.Rows[i].Cells[1].Value.ToString() == txt_journal_acc_no.Text)
                {
                    MessageBox.Show("This record Is Exist"); return;
                }
            }
                    CJ.Generate_Journal_NO().Rows[0][0].ToString();
                    EnterRow();
                    Clear();
                    TotalBal();
        }

        private void deleteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do You Want Delete This Record?") == DialogResult.OK)
            {
                dgv_journal.Rows.RemoveAt(dgv_journal.CurrentRow.Index);
            }
        }

        private void dgv_journal_DoubleClick(object sender, EventArgs e)
        {
            txt_journal_acc_no.Text     = dgv_journal.CurrentRow.Cells[1].Value.ToString();
            txt_journal_acc_name.Text   = dgv_journal.CurrentRow.Cells[2].Value.ToString();
            txt_journal_debit.Text      = dgv_journal.CurrentRow.Cells[3].Value.ToString();
            txt_total_credit.Text       = dgv_journal.CurrentRow.Cells[4].Value.ToString();
            cb_journal_curr.SelectedValue = dgv_journal.CurrentRow.Cells[5].Value.ToString();
            txt_journal_exch.Text       = dgv_journal.CurrentRow.Cells[6].Value.ToString();
            TotalBal();

        }

        private void editRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txt_journal_acc_no.Text     = dgv_journal.CurrentRow.Cells[1].Value.ToString();
            txt_journal_acc_name.Text   = dgv_journal.CurrentRow.Cells[2].Value.ToString();
            txt_journal_debit.Text      = dgv_journal.CurrentRow.Cells[3].Value.ToString();
            txt_total_credit.Text       = dgv_journal.CurrentRow.Cells[4].Value.ToString();
            cb_journal_curr.SelectedValue = dgv_journal.CurrentRow.Cells[5].Value.ToString();
            txt_journal_exch.Text       = dgv_journal.CurrentRow.Cells[6].Value.ToString();
            dgv_journal.Rows.RemoveAt(dgv_journal.CurrentRow.Index);
            TotalBal();
        }

        private void btn_footer_new_Click(object sender, EventArgs e)
        {
            BL.Journal.CLS_Journal CJ = new CLS_Journal();
            txt_jouranl_const_no.Text = Convert.ToString(Convert.ToInt32(CJ.Generate_Journal_NO().Rows[0][0]) + 1);
            txt_jouranl_const_note.Text = string.Empty;
            dgv_journal.Rows.Clear();
            TotalBal();
            Clear();
        }

        void Journal_HDR_Add()
        {
            DateTime DTPicker = Convert.ToDateTime(dtp_journal_datetime.Value.ToLongDateString());
            DateTime Date_ADD = DateTime.Now;
            int J_NO = Convert.ToInt32(CJ.Get_User_NO(Program.userName).Rows[0][0].ToString());
            int J_TYPE = 0;
            int J_POST = 0;
            if (rb_journal_public.Checked == true)
            {
                J_TYPE = 1;
            }
            if(rb_jouranl_privete.Checked == true)
            {
                J_TYPE = 4;
            }

            if(chk_journal_post.Checked == true)
            {
                J_POST = 1;
            } else
            {
                J_POST = 0;

            }

            int p_type = 1;

            CJ.Journal_HDR_Add(J_NO, DTPicker, J_TYPE, txt_jouranl_const_note.Text, J_POST, Convert.ToDouble(txt_journal_debit.Text), Convert.ToDouble(txt_total_credit.Text), Convert.ToDouble(txt_total_deffrint.Text), J_NO, Date_ADD, Convert.ToInt32(cb_journal_curr.SelectedValue), Convert.ToDouble(txt_journal_exch.Text), p_type);

        }
        void Journal_Details_Add()
        {
            for(int i = 0; i < dgv_journal.Rows.Count; i++)
            {
                if(dgv_journal.Rows.Count != 0)
                {
                    int Acc_No = Convert.ToInt32(dgv_journal.Rows[i].Cells[1].Value.ToString());
                    double Debit = Convert.ToDouble(dgv_journal.Rows[i].Cells[3].Value.ToString());
                    double Credit = Convert.ToDouble(dgv_journal.Rows[i].Cells[4].Value.ToString());
                    string J_NOTE = dgv_journal.Rows[i].Cells[8].Value.ToString();
                    int J_NO = Convert.ToInt32(dgv_journal.Rows[i].Cells[0].Value.ToString());

                    CJ.Journal_Body_Add(Acc_No, Debit, Credit, J_NOTE, J_NO);
                }
            }
        }
        private void btn_footer_save_Click(object sender, EventArgs e)
        {
            Journal_HDR_Add();
            Journal_Details_Add();
            Show();
            MessageBox.Show("This Record Was Added", "Added Succeefully", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
          //  txt_journal_no.Text = txt_search.Text;
        }

        public void Clear_Data()
        {
            txt_journal_no.Text = "0";
            dtp_journal_datetime.Value = DateTime.Now;
            rb_jouranl_privete.Checked = true;
            chk_journal_post.Checked = false;
            txt_journal_acc_note.Text = string.Empty;
            txt_total_credit.Text = "0.00";
            txt_total_debit.Text = "0.00";
            txt_total_deffrint.Text = "0.00";

            dgv_journal.Rows.Clear();
        }

        private void txt_journal_no_TextChanged(object sender, EventArgs e)
        {
        }
        public void Journal_HDR_Update()
        {
            DateTime DTPicker = Convert.ToDateTime(dtp_journal_datetime.Value.ToLongDateString());
            DateTime Date_Edit = DateTime.Now;
            int J_NO = Convert.ToInt32(CJ.Get_User_NO(Program.userName).Rows[0][0].ToString());
            int J_TYPE = 0;
            int J_POST = 0;
            if (rb_journal_public.Checked == true)
            {
                J_TYPE = 1;
            }
            if (rb_jouranl_privete.Checked == true)
            {
                J_TYPE = 4;
            }

            if (chk_journal_post.Checked == true)
            {
                J_POST = 1;
            }
            else
            {
                J_POST = 0;

            }

            CJ.Journal_Hdr_Update(J_NO, DTPicker, J_TYPE, txt_jouranl_const_note.Text, J_POST, Convert.ToDouble(txt_journal_debit.Text), Convert.ToDouble(txt_total_credit.Text), Convert.ToDouble(txt_total_deffrint.Text), J_NO, Date_Edit, Convert.ToInt32(cb_journal_curr.SelectedValue), Convert.ToDouble(txt_journal_exch.Text));
        }

        public void Journal_Details_Update()
        {
            for (int i = 0; i < dgv_journal.Rows.Count; i++)
            {
                if (dgv_journal.Rows.Count != 0)
                {
                    int Acc_No = Convert.ToInt32(dgv_journal.Rows[i].Cells[1].Value.ToString());
                    double Debit = Convert.ToDouble(dgv_journal.Rows[i].Cells[3].Value.ToString());
                    double Credit = Convert.ToDouble(dgv_journal.Rows[i].Cells[4].Value.ToString());
                    string J_NOTE = dgv_journal.Rows[i].Cells[8].Value.ToString();
                    int J_NO = Convert.ToInt32(dgv_journal.Rows[i].Cells[0].Value.ToString());

                    CJ.Journal_Details_Update(Acc_No, Debit, Credit, J_NOTE, J_NO);
                }
            }
        }

        private void btn_footer_edit_Click(object sender, EventArgs e)
        {
           try
            {
                if(txt_pty.Text == "Daily Bond" || txt_pty.Text == "Exch Bond" || txt_pty.Text == "Catch Bond")
                {
                    MessageBox.Show("This Proscess is NOT Valid", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); return;
                }
                if (chk_journal_post.Checked == true)
                {
                    MessageBox.Show("This Bond is Posted", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); return;
                }
                if (Convert.ToDouble(txt_total_deffrint.Text) == 0.00 && rb_journal_public.Checked == true)
                {
                    MessageBox.Show("the Deffrint NOT Equale 0.00", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); return;
                }
                Journal_HDR_Update();
                CJ.Delete_Journal_hdr(Convert.ToInt32(txt_journal_acc_no.Text));
                Journal_Details_Add();
                Show();
                MessageBox.Show("This Record Was Added", "Added Succeefully", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            } catch (Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_footer_delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_pty.Text == "Daily Bond" || txt_pty.Text == "Exch Bond" || txt_pty.Text == "Catch Bond")
                {
                    MessageBox.Show("This Proscess is NOT Valid", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); return;
                }
                if (chk_journal_post.Checked == true)
                {
                    MessageBox.Show("This Bond is Posted", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Information); return;
                }
                if (MessageBox.Show("Do You Want Delete This Record?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    CJ.Delete_Journal_hdr(Convert.ToInt32(txt_journal_acc_no.Text));
                    CJ.Delete_Journal_body(Convert.ToInt32(txt_journal_acc_no.Text));
                    MessageBox.Show("This Record Was Deleted", "Delete Succeefully", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                    Clear_Data();
                }
            }catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_footer_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_last_Click(object sender, EventArgs e)
        {
            try
            {
          
            txt_journal_no.Text = CJ.Get_Journal_First().Rows[0][0].ToString();
            } catch(Exception error)
            {
                MessageBox.Show(Convert.ToString(error));
            }
        }

        private void btn_first_Click(object sender, EventArgs e)
        {
            txt_journal_no.Text = CJ.Get_Journal_Last().Rows[0][0].ToString();
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            int Journal_Max = Convert.ToInt32(CJ.Get_Journal_Last().Rows[0][0].ToString());

            if(Convert.ToInt32(txt_journal_no.Text) == Journal_Max)
            {
                MessageBox.Show("This is Last Record Account", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            } else
            {
                txt_journal_no.Text = (Convert.ToInt32(txt_journal_no.Text)+1).ToString();
            }

        }

        private void txt_journal_acc_no_TextChanged(object sender, EventArgs e)
        {

        }

        private void grp_journal_header_Enter(object sender, EventArgs e)
        {

        }

        private void txt_search_acc_Click(object sender, EventArgs e)
        {

            DataTable DT_Head = new DataTable();
            DataTable DT_Body = new DataTable();
            DataTable DT_Account = new DataTable();
            DT_Head = CJ.Show_Journal_HDR(Convert.ToInt32(txt_journal_no.Text));
            DT_Body = CJ.Show_Journal_Details(Convert.ToInt32(txt_journal_no.Text));
            DT_Account = CLA.Get_Account_Alone(Convert.ToInt32(txt_journal_no.Text));
            //txt_journal_acc_name.Text = DT_Account.Rows[0][2].ToString();

            if (DT_Head.Rows.Count > 0)
            {
                txt_journal_acc_no.Text = DT_Head.Rows[0][0].ToString();
                dtp_journal_datetime.Text = DT_Head.Rows[0][1].ToString();

                if (DT_Head.Rows[0][4].ToString() == "1")
                {
                    rb_journal_public.Checked = true;
                }
                if (DT_Head.Rows[0][4].ToString() == "4")
                {
                    rb_jouranl_privete.Checked = true;
                }


                if (DT_Head.Rows[0][4].ToString() == "1")
                {
                    chk_journal_post.Checked = true;
                }
                else
                {
                    chk_journal_post.Checked = false;
                }

                txt_jouranl_const_note.Text = DT_Head.Rows[0][2].ToString();
                txt_journal_acc_name.Text = DT_Body.Rows[0][2].ToString();
                txt_journal_acc_no.Text = DT_Body.Rows[0][1].ToString();

                cb_journal_curr.SelectedValue = Convert.ToInt32(DT_Head.Rows[0][12].ToString());
                txt_journal_exch.Text = DT_Head.Rows[0][14].ToString();

                txt_total_debit.Text = DT_Head.Rows[0][5].ToString();
                txt_total_credit.Text = DT_Head.Rows[0][6].ToString();
                txt_total_deffrint.Text = DT_Head.Rows[0][7].ToString();
                txt_pty.Text = DT_Head.Rows[0][14].ToString();

                if (DT_Body.Rows.Count > 0)
                {
                    Console.WriteLine(DT_Body.Rows.Count);
                    dgv_journal.Rows.Clear();
                    int i = 0;
                    dgv_journal.RowCount = DT_Body.Rows.Count;

                    for (int j = 0; j < dgv_journal.Rows.Count; j++)
                    {
                        dgv_journal.Rows[i].Cells[0].Value = DT_Body.Rows[j][5].ToString(); // Journal Number
                        dgv_journal.Rows[i].Cells[1].Value = DT_Body.Rows[j][1].ToString(); // Account Number
                        dgv_journal.Rows[i].Cells[2].Value = DT_Body.Rows[j][2].ToString(); // Account Name
                        dgv_journal.Rows[i].Cells[3].Value = DT_Body.Rows[j][3].ToString(); // Debit
                        dgv_journal.Rows[i].Cells[4].Value = DT_Body.Rows[j][4].ToString(); // Credit
                        dgv_journal.Rows[i].Cells[5].Value = DT_Head.Rows[0][12].ToString(); // Curr Number
                        dgv_journal.Rows[i].Cells[6].Value = DT_Head.Rows[0][13].ToString(); // Curr Name
                        dgv_journal.Rows[i].Cells[7].Value = DT_Head.Rows[0][14].ToString(); // Curr Exch
                        dgv_journal.Rows[i].Cells[8].Value = DT_Body.Rows[j][5].ToString();

                        dgv_journal.Rows[i].Cells[9].Value = Convert.ToDouble(DT_Body.Rows[0][3].ToString()) * Convert.ToDouble(DT_Head.Rows[0][14].ToString()); // Debit * Exch

                        dgv_journal.Rows[i].Cells[10].Value = Convert.ToDouble(DT_Body.Rows[0][4].ToString()) * Convert.ToDouble(DT_Head.Rows[0][14].ToString()); // Credit * Exch

                        i++;
                    }
                }
                else
                {
                    dgv_journal.Rows.Clear();
                    MessageBox.Show("No record", "False Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }  // End DT_BODY IF

            }
            else
            {
                Clear_Data();
                MessageBox.Show("No record", "False Search", MessageBoxButtons.OK, MessageBoxIcon.Information);

            } // End DT_HEAD IF

        }

        private void Form_Journal_Load(object sender, EventArgs e)
        {
            txt_journal_no.Text = Convert.ToString(CJ.Get_Journal_Last().Rows[0][0]);
        }

        private void cms_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
