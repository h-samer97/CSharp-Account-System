using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Account_System.PL.SYSForms
{
    public partial class Form_Acc_Query : Form
    {
        BL.SYSForms.CLS_SYSForm BSC = new BL.SYSForms.CLS_SYSForm();
        PL.Account.Form_Search FSR = new Account.Form_Search();
        DAL.connectDB Conn = new DAL.connectDB();
        public Form_Acc_Query()
        {
            InitializeComponent();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            string ProcessNumber = "tbl_Journal_HDR.P_Number=0";

            DateTime StartDate = new DateTime(dtp_from.Value.Year, dtp_from.Value.Month, dtp_from.Value.Day);
            DateTime EndDate = new DateTime(dtp_to.Value.Year, dtp_to.Value.Month, dtp_to.Value.Day);
            int Acc_Number = Convert.ToInt32(txt_acc_number.Text);

            if (chk_daily.Checked == false && chk_exch.Checked == false && chk_Receipt.Checked == false)
            {
                MessageBox.Show("At least one process must be selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {
                if (txt_acc_number.Text == "")
                {
                    MessageBox.Show("Account Number is empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                else
                {
                  
                    string Query = @"SELECT dbo.tbl_Journal_HDR.J_DATE AS Date,
                                        dbo.tbl_prossces.p_name AS Process,
                                        dbo.tbl_Journal_Details.J_ACC_NO AS [Account Number],
                                        dbo.tbl_Journal_Details.ACC_DEBIT AS Debit,
                                        dbo.tbl_Journal_Details.J_NOTE AS Note, 
                                        dbo.tbl_Journal_Details.ACC_CREDIT AS Credit,
                                        dbo.tbl_Accounts.ACC_ANAME AS[Account Name],
                                        dbo.tbl_Journal_HDR.J_POST AS Post
                                        FROM dbo.tbl_Journal_HDR INNER JOIN
                                        dbo.tbl_Journal_Details ON dbo.tbl_Journal_HDR.J_NO = dbo.tbl_Journal_Details.J_NO INNER JOIN
                                        dbo.tbl_prossces ON dbo.tbl_Journal_HDR.P_Number = dbo.tbl_prossces.p_number CROSS JOIN
                                        dbo.tbl_Accounts
                                        WHERE dbo.tbl_Journal_HDR.J_POST = 0 AND dbo.tbl_Journal_Details.J_ACC_NO = @Acc_no AND (dbo.tbl_Journal_HDR.J_DATE BETWEEN @StartDate AND @EndDate)";

                    SqlCommand Commend = new SqlCommand(Query, Conn.Connect);

                    Commend.Parameters.AddWithValue("@Acc_no", Acc_Number);
                    Commend.Parameters.AddWithValue("@StartDate", StartDate);
                    Commend.Parameters.AddWithValue("@EndDate", EndDate);

                    SqlDataAdapter da = new SqlDataAdapter(Commend);
                    DataTable DT = new DataTable();
                    da.Fill(DT);

                    if (DT.Rows.Count > 0)
                    {
                        PL.SYSForms.Form_Acc_Sheet SFS = new Form_Acc_Sheet();
                        SFS.txt_acc_no.Text = txt_acc_number.Text;
                        SFS.txt_acc_name.Text = txt_acc_name.Text;
                        SFS.dtp_start.Value = dtp_from.Value;
                        SFS.dtp_end.Value = dtp_to.Value;
                        SFS.cb_curr.Text = cb_curr.Text;
                        SFS.txt_exch.Text = txt_curr.Text;
                        SFS.dgv_acc_check.DataSource = DT;

                        double debit = 0;
                        double credit = 0;
                        double total = 0;
                        double exch = Convert.ToDouble(txt_curr.Text);

                        for (int i = 0; i < SFS.dgv_acc_check.Rows.Count; i++)
                        {
                            debit += Convert.ToDouble(SFS.dgv_acc_check.Rows[i].Cells[3].Value);
                            credit += Convert.ToDouble(SFS.dgv_acc_check.Rows[i].Cells[5].Value);
                        }

                        debit = debit / exch;
                        credit = credit / exch;
                        total = debit - credit;
                        SFS.txt_debit.Text = debit.ToString();
                        SFS.txt_credit.Text = credit.ToString();
                        SFS.txt_total.Text = total.ToString();
                        SFS.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("No Data!", "Data Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void Form_Acc_Query_Load(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT.Clear();
            DT = BSC.Get_All_Curr();
            cb_curr.DataSource = DT;
            cb_curr.DisplayMember = "Curr_ANAME";
            cb_curr.ValueMember = "Curr_NO";
        }

        private void cb_curr_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                DataTable DT = new DataTable();
                DT.Clear();
                DT = BSC.Get_Curr_Exch(cb_curr.Text);
                txt_curr.Text = DT.Rows[0][2].ToString();

            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }

        private void btn_acc_number_Click(object sender, EventArgs e)
        {
            FSR.txt_search.Text = txt_acc_number.Text;
            FSR.ShowDialog();
            txt_acc_number.Text = FSR.dgv_search.CurrentRow.Cells[0].Value.ToString();
            txt_acc_name.Text = FSR.dgv_search.CurrentRow.Cells[2].Value.ToString();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
