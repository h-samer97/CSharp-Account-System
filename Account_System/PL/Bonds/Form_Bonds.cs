using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace Account_System.PL.Bonds
{
    public partial class Form_Bonds : Form
    {
        BL.SYSForms.CLS_SYSForm CS = new BL.SYSForms.CLS_SYSForm();
        BL.Bonds.CLS_Bond CB = new BL.Bonds.CLS_Bond();
        BL.Journal.CLS_Journal CJ = new BL.Journal.CLS_Journal();
        public Form_Bonds()
        {
            InitializeComponent();
        }

        private void Form_Bonds_Load(object sender, EventArgs e)
        {
            txt_bond_no.Text = "2";
            txt_search.Text = Convert.ToString(1);
            txt_bond_user.Text = Program.userName;
            BL.Journal.CLS_Journal CJ = new BL.Journal.CLS_Journal();
           
            
            txt_user_bond_no.Text = CJ.Get_User_NO(Program.userName).Rows[0][0].ToString();
            Show();



        }

        public void Show()
        {
            cb_bond_curr.DataSource = CS.Get_All_Curr();
            cb_bond_curr.ValueMember = "Curr_NO";
            cb_bond_curr.DisplayMember = "Curr_Aname";

            cb_cash.DataSource = CS.Get_All_Cashes();
            cb_cash.ValueMember = "C_ACC_NO";
            cb_cash.DisplayMember = "C_ACC_ANAME";
        }
        public void Clear()
        {
            dtp_bond_datetime.Value = DateTime.Now;
            chk_journal_post.Checked = false;
            dgv_bonds.Rows.Clear();
        }

        private void cb_bond_curr_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL.SYSForms.CLS_SYSForm CR = new BL.SYSForms.CLS_SYSForm();
            DataTable DT = new DataTable();
            DT = CR.Get_Curr_Exch(cb_bond_curr.Text);
            if (DT.Rows.Count > 0)
            {
                txt_bond_exch.Text = DT.Rows[0][2].ToString();
                txt_journal_data.Focus();
            }
        }

        private void cb_cash_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();

            DT = CS.Get_Cash_ACC_NO(cb_cash.Text);

            if(DT.Rows.Count > 0)
            {
                txt_cash_accno.Text = DT.Rows[0][0].ToString();
            }
        }

        private void btn_footer_new_Click(object sender, EventArgs e)
        {
            
            txt_bond_no.Text = CB.Generate_Bond_NO(Convert.ToInt32(txt_bond_type.Text)).Rows[0][0].ToString();
            txt_journal_no.Text = CJ.Generate_Journal_NO().Rows[0][0].ToString();
        }

        private void txt_journal_acc_no_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void txt_journal_acc_no_KeyDown(object sender, KeyEventArgs e)
        {
            PL.Account.Form_Search FS = new PL.Account.Form_Search();
            if (e.KeyCode == Keys.Enter)
            {
                FS.txt_search.Text = txt_journal_acc_no.Text;
                FS.ShowDialog();
                if (FS.Is_OK == true)
                {
                    txt_journal_acc_no.Text = FS.dgv_search.CurrentRow.Cells[0].Value.ToString();
                    txt_journal_acc_name.Text = FS.dgv_search.CurrentRow.Cells[2].Value.ToString();
                    txt_amount.Focus();
                    Show();
                    Clear();
                    Row_Clear();
                }
            }
        }

        public void Edit_Row()
        {
            txt_journal_no.Text = dgv_bonds.CurrentRow.Cells[1].Value.ToString();
            txt_journal_acc_name.Text = dgv_bonds.CurrentRow.Cells[2].Value.ToString();
            txt_amount.Text = dgv_bonds.CurrentRow.Cells[3].Value.ToString();
            cb_bond_curr.SelectedValue = dgv_bonds.CurrentRow.Cells[4].Value.ToString();
            txt_bond_exch.Text = dgv_bonds.CurrentRow.Cells[5].Value.ToString();
            txt_journal_data.Text = dgv_bonds.CurrentRow.Cells[6].Value.ToString();

            dgv_bonds.Rows.RemoveAt(dgv_bonds.CurrentRow.Index);
        }

        public void Row_Clear()
        {
            txt_journal_no.Text = "";
            txt_journal_acc_name.Text = "";
            txt_journal_data.Text = "";
            txt_total_amount.Text = "0.00";

            cb_bond_curr.DataSource = CS.Get_All_Curr();
            cb_bond_curr.ValueMember = "Curr_NO";
            cb_bond_curr.DisplayMember = "Curr_Aname";
        }

        public void Total_Amount()
        {
            double TA = 0.00;

            for(int i = 0; i< dgv_bonds.Rows.Count; i++)
            {
                TA = TA + Convert.ToDouble(dgv_bonds.Rows[i].Cells[8].Value);
            }

            txt_total_amount.Text = Convert.ToString(TA);
        }

        private void btn_enter_Click(object sender, EventArgs e)
        {
            if(txt_journal_acc_no.Text == "")
            {
                MessageBox.Show("well be add a number Account", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(txt_bond_exch.Text == "")
            {
                MessageBox.Show("well be add a Exch", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //if (txt_total_amount.Text == "0.00")
            //{
            //    MessageBox.Show("an amount field is Empty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            for (int i = 0; dgv_bonds.Rows.Count > i; i++)
            {
                if(dgv_bonds.Rows[i].Cells[0].Value.ToString() == txt_journal_no.Text)
                {
                    MessageBox.Show("a Cell Well be not Repeat", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            double TA = Convert.ToDouble(txt_bond_exch.Text) * Convert.ToDouble(txt_total_amount.Text);

            dgv_bonds.Rows.Add(txt_bonds_no.Text, txt_journal_acc_no.Text, txt_journal_acc_name.Text, txt_amount.Text, cb_bond_curr.SelectedValue, cb_bond_curr.Text, txt_bond_exch.Text, txt_journal_data.Text, TA);

        }

        private void dgv_journal_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Edit_Row();
            Total_Amount();
        }

        private void deleteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgv_bonds.Rows.RemoveAt(dgv_bonds.CurrentRow.Index);
            Total_Amount();
        }

        private void editRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Edit_Row();
            Total_Amount();
        }

        public void Bond_HDR_ADD()
        {
            int POST = 0;
            if(chk_journal_post.Checked == true)
            {
                POST = 1;
            } else
            {
                POST = 0;
            }

            DateTime Add_Date = DateTime.Now;

            BL.Bonds.CLS_Bond CB = new BL.Bonds.CLS_Bond();

            CB.Bond_HDR_Add(Convert.ToInt32(txt_bond_no.Text),
                Convert.ToDateTime(dtp_bond_datetime.Value),
                Convert.ToInt32(txt_bond_type.Text),
                POST,
                txt_journal_data.Text,
                Convert.ToDouble(txt_total_amount.Text),
                Convert.ToInt32(txt_cash_accno.Text),
                0,
                Convert.ToInt32(txt_bond_no.Text),
                Add_Date,
                Convert.ToInt32(txt_journal_acc_no.Text));
        }

        public void Bond_Details_ADD()
        {
          for(int j=0; j < dgv_bonds.Rows.Count; j++)
            {
                int Acc_No = Convert.ToInt32(dgv_bonds.Rows[j].Cells[1].Value);
                double Amount = Convert.ToDouble(dgv_bonds.Rows[j].Cells[3].Value);
                double curr_exch = Convert.ToDouble(dgv_bonds.Rows[j].Cells[7].Value);
                string B_Note = Convert.ToString(dgv_bonds.Rows[j].Cells[8].Value);
                int B_Curr = Convert.ToInt32(dgv_bonds.Rows[j].Cells[4].Value);
                int B_No = Convert.ToInt32(dgv_bonds.Rows[j].Cells[0].Value);

                CB.Bond_details_add(Acc_No, Amount, B_Note, B_Curr, B_No, curr_exch);
            }
            


        }

        public void Jouranl_HDR_ADD()
        {

            int POST;
            double Balance = 0;

            if(chk_journal_post.Checked == true)
            {
                POST = 1;
            } else
            {
                POST = 0;
            }

            CJ.Journal_HDR_Add(Convert.ToInt32(txt_journal_acc_no.Text), Convert.ToDateTime(dtp_bond_datetime.Value), Convert.ToInt32(txt_bond_type.Text), Convert.ToString(txt_jouranl_const_Statement.Text), POST, Convert.ToDouble(txt_amount.Text), Convert.ToDouble(txt_amount.Text), Balance, Convert.ToInt32(txt_user_bond_no.Text), Convert.ToDateTime(DateTime.Now), Convert.ToInt32(cb_bond_curr.SelectedValue), Convert.ToDouble(txt_bond_exch.Text), Convert.ToInt32(txt_bond_type.Text));
        }

        public void Journal_Details_ADD()
        {
            if(Convert.ToInt32(txt_bond_type.Text) == 2)
            {
                for(int k = 0; k < dgv_bonds.Rows.Count; k++)
                {
                    CJ.Journal_Body_Add(
                        Convert.ToInt32(dgv_bonds.Rows[k].Cells[1].Value),
                        Convert.ToDouble(dgv_bonds.Rows[k].Cells[3].Value),
                        0,
                        Convert.ToString(dgv_bonds.Rows[k].Cells[7].Value),
                        Convert.ToInt32(dgv_bonds.Rows[k].Cells[0].Value)
                    );
                }

                CJ.Journal_Body_Add(

                    Convert.ToInt32(txt_journal_acc_no.Text),
                    Convert.ToInt32(txt_amount.Text),
                    0,
                    Convert.ToString(txt_jouranl_const_Statement.Text),
                    Convert.ToInt32(txt_journal_no.Text)


                );

            } else if(Convert.ToInt32(txt_bond_type.Text) == 3)
            {
                for (int k = 0; k < dgv_bonds.Rows.Count; k++)
                {
                    CJ.Journal_Body_Add(
                        Convert.ToInt32(dgv_bonds.Rows[k].Cells[1].Value),
                        0,
                        Convert.ToDouble(dgv_bonds.Rows[k].Cells[3].Value),
                        Convert.ToString(dgv_bonds.Rows[k].Cells[7].Value),
                        Convert.ToInt32(dgv_bonds.Rows[k].Cells[0].Value)
                    );
                }

                CJ.Journal_Body_Add(

                    Convert.ToInt32(txt_journal_acc_no.Text),
                    0,
                    Convert.ToInt32(txt_amount.Text),
                    Convert.ToString(txt_jouranl_const_Statement.Text),
                    Convert.ToInt32(txt_journal_no.Text)


                );
            }
        }

        private void btn_footer_save_Click(object sender, EventArgs e)
        {
           try
            {
                Bond_Details_ADD();
                Bond_HDR_ADD();
                Jouranl_HDR_ADD();
                Journal_Details_ADD();

                MessageBox.Show("These Bone Was Added", "Data Add Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }

        private void txt_journal_no_TextChanged(object sender, EventArgs e)
        {

        }

        public void Show_Bond_HDR()
        {
            DataTable DT = new DataTable();
            DT = CB.Show_Bond_Head(Convert.ToInt32(txt_bonds_no.Text));

            if(DT.Rows.Count > 0)
            {
                txt_bond_no.Text = DT.Rows[0][0].ToString();
                dtp_bond_datetime.Text = DT.Rows[0][1].ToString();
                txt_bond_type.Text = DT.Rows[0][2].ToString();
                txt_journal_no.Text = DT.Rows[0][13].ToString();
                txt_jouranl_const_Statement.Text = DT.Rows[0][4].ToString();
                cb_cash.SelectedValue = DT.Rows[0][6].ToString();
                txt_amount.Text = DT.Rows[0][5].ToString();
                txt_user_bond_no.Text = DT.Rows[0][8].ToString();
                txt_bond_user.Text = DT.Rows[0][9].ToString();

                if (DT.Rows[0][3].ToString() == "1")
                {
                    chk_journal_post.Checked = true;
                } else
                {
                    chk_journal_post.Checked = true;
                }

            }

        }
        public void Show_Bond_Details()
        {
            DataTable DT = new DataTable();
            DT = CB.Show_Bond_Details(Convert.ToInt32(txt_bonds_no.Text));

            if(DT.Rows.Count > 0)
            { 
                dgv_bonds.Rows.Clear();

                for(int i = 0; i < dgv_bonds.Rows.Count; i++)
                {
                    dgv_bonds.Rows[i].Cells[0].Value = DT.Rows[i][7].ToString();
                    dgv_bonds.Rows[i].Cells[1].Value = DT.Rows[i][0].ToString();
                    dgv_bonds.Rows[i].Cells[2].Value = DT.Rows[i][1].ToString();
                    dgv_bonds.Rows[i].Cells[3].Value = DT.Rows[i][2].ToString();
                    dgv_bonds.Rows[i].Cells[4].Value = DT.Rows[i][3].ToString();
                    dgv_bonds.Rows[i].Cells[5].Value = DT.Rows[0][5].ToString();
                    dgv_bonds.Rows[i].Cells[6].Value = DT.Rows[0][6].ToString();
                    dgv_bonds.Rows[i].Cells[7].Value = DT.Rows[0][3].ToString();
                    dgv_bonds.Rows[i].Cells[8].Value = Convert.ToDouble(DT.Rows[i][2].ToString()) * Convert.ToDouble(DT.Rows[i][2].ToString());
                }


            }




        }

        private void txt_bonds_no_TextChanged(object sender, EventArgs e)
        {
           try
            {
                Show_Bond_HDR();
                Show_Bond_Details();
            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }

        public void Bond_HDR_Update()
        {
            int POST = 0;
            if (chk_journal_post.Checked == true)
            {
                POST = 1;
            }
            else
            {
                POST = 0;
            }

            DateTime Add_Date = DateTime.Now;

            BL.Bonds.CLS_Bond CB = new BL.Bonds.CLS_Bond();

            CB.Bond_HDR_Update(Convert.ToInt32(txt_bond_no.Text),
                Convert.ToDateTime(dtp_bond_datetime.Value),
                Convert.ToInt32(txt_bond_type.Text),
                POST,
                txt_journal_data.Text,
                Convert.ToDouble(txt_total_amount.Text),
                Convert.ToInt32(txt_cash_accno.Text),
                0,
                Convert.ToInt32(txt_bond_no.Text),
                Add_Date,
                Convert.ToInt32(txt_journal_acc_no.Text));
        }

        public void Bond_details_Delete()
        {
            CB.Bond_details_Delete(Convert.ToInt32(txt_bonds_no.Text));
        }

        public void Journal_delete()
        {
            CJ.Delete_Journal_hdr(Convert.ToInt32(txt_journal_acc_no.Text));
        }
        private void btn_footer_edit_Click(object sender, EventArgs e)
        {
            Bond_HDR_Update();
            Bond_details_Delete();
            Bond_Details_ADD();

            Jouranl_HDR_ADD();
            Journal_Details_ADD();

            MessageBox.Show("Done");
        }

        private void btn_footer_delete_Click(object sender, EventArgs e)
        {
           try
            {
                if (MessageBox.Show("Do You Want Delete ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    CJ.Delete_Journal_hdr(Convert.ToInt32(txt_journal_no.Text));
                    CB.Bond_HDR_Delete(Convert.ToInt32(txt_journal_no.Text));
                    Show();
                    Clear();
                    txt_journal_no.Text = "0";
                    txt_bonds_no.Text = "0";
                    MessageBox.Show("Delete Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_footer_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_first_Click(object sender, EventArgs e)
        {
           txt_bond_no.Text = CB.Get_Bond_Min(Convert.ToInt32(txt_bond_type.Text)).Rows[0][0].ToString();
        }

        private void btn_last_Click(object sender, EventArgs e)
        {
            txt_bond_no.Text = CB.Get_Bond_Max(Convert.ToInt32(txt_bond_type.Text)).Rows[0][0].ToString();
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            int B_Min = Convert.ToInt32(CB.Get_Bond_Min(Convert.ToInt32(txt_bonds_no.Text)).Rows[0][0]);
            MessageBox.Show(Convert.ToString(B_Min), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (Convert.ToInt32(txt_bonds_no.Text) == B_Min)
            {
                MessageBox.Show("This is First Number", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            } else
            {
                txt_bonds_no.Text = (Convert.ToInt32(txt_bonds_no.Text) + 1).ToString();
            }
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            int B_Max = Convert.ToInt32(CB.Get_Bond_Max(Convert.ToInt32(txt_bond_type.Text)).Rows[0][0]);

            if (Convert.ToInt32(txt_bonds_no.Text) == B_Max)
            {
                MessageBox.Show("This is Last Number", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                txt_bonds_no.Text = (Convert.ToInt32(txt_bonds_no.Text) - 1).ToString();
            }
        }

        private void btn_bond_print_Click(object sender, EventArgs e)
        {
            try
            {

            ReportDocument RDOC = new ReportDocument();
                RDOC.Load(Application.StartupPath + @"\Report\ReportBonds.rpt");
                PL.Report.Form_Report FRM_Report = new Report.Form_Report();
                FRM_Report.CRV.ReportSource = RDOC;
            

            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error Print Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {

        }
    }
}
