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

namespace Account_System.PL.SYSForms
{
    public partial class Form_Trail_Balance : Form
    {
        BL.SYSForms.CLS_SYSForm CSF = new BL.SYSForms.CLS_SYSForm();
        BL.Accounts.CLS_Account CLA = new BL.Accounts.CLS_Account();
        public Form_Trail_Balance()
        {
            InitializeComponent();
        }

        private void txt_debit_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form_trail_balance_Load(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CSF.Get_All_Curr();
            cb_curr.DataSource = DT;
            cb_curr.DisplayMember = "Curr_ANAME";
            cb_curr.ValueMember = "Curr_NO";

                if(txt_total.Text != "0")
            {
                txt_total.ForeColor = Color.Red; // Text Color
                txt_total.BackColor = ColorTranslator.FromHtml("#333"); // BackGround Color
            }
            else
            {
                txt_total.ForeColor = Color.Green; // Text Color
                txt_total.BackColor = ColorTranslator.FromHtml("#333"); // BackGround Color
            }

        }

        private void cb_curr_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CSF.Get_Curr_Exch(cb_curr.Text);

            if(DT.Rows.Count > 0)
            {
                txt_exch.Text = DT.Rows[0][2].ToString();
            } else
            {
                txt_exch.Text = "<No Currency>";
            }
        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CLA.Get_Trail_Balance(Convert.ToDouble(txt_exch.Text), Convert.ToDateTime(dtp_start.Text), Convert.ToDateTime(dtp_end.Text));

            double Balance_debit    = 0;
            double Balance_Credit   = 0;
                if(DT.Rows.Count > 0)
                {
                    dgv_acc_check.DataSource = DT;

                    for(int k = 0; k < dgv_acc_check.Rows.Count; k++)
                    {
                        Balance_debit += Convert.ToDouble(dgv_acc_check.Rows[k].Cells[2].Value);
                        Balance_Credit += Convert.ToDouble(dgv_acc_check.Rows[k].Cells[3].Value);
                    }

                    txt_debit.Text = Balance_debit.ToString("0.00");
                    txt_credit.Text = Balance_Credit.ToString("0.00");
                    txt_total.Text = (Balance_debit - Balance_Credit).ToString("0.00");

               



            } else
                {
                    MessageBox.Show("No Data Source", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            DataTable DT2 = new DataTable();

            DT2.Columns.Add("from_date");
            DT2.Columns.Add("to_date");
            DT2.Columns.Add("curr_name");
            DT2.Columns.Add("curr_exch");
            DT2.Columns.Add("acc_no");
            DT2.Columns.Add("acc_name");
            DT2.Columns.Add("acc_debit");
            DT2.Columns.Add("acc_credit");
            DT2.Columns.Add("total_debit");
            DT2.Columns.Add("total_credit");
            DT2.Columns.Add("total_balance");

            for (int j = 0; j < dgv_acc_check.Rows.Count; j++)
            {
                DT2.Rows.Add(
                    dtp_start.Value,
                    dtp_end.Value,
                    cb_curr.Text,
                    txt_exch.Text,
                    dgv_acc_check.Rows[j].Cells[0].Value,
                    dgv_acc_check.Rows[j].Cells[1].Value,
                    dgv_acc_check.Rows[j].Cells[2].Value,
                    dgv_acc_check.Rows[j].Cells[3].Value,
                    txt_debit.Text,
                    txt_credit.Text,
                    txt_total.Text);
            }

            PL.Report.DT_Acc_Report DS = new Report.DT_Acc_Report();
            DS.Trail_Balance.Merge(DT2);

            ReportDocument RDOC = new ReportDocument();
            RDOC.Load(Application.StartupPath + @"\Report\\rpt_trail_balance.rpt");
            PL.Report.Form_Report FRR = new Report.Form_Report();
            RDOC.SetDataSource(DS);
            FRR.CRV.ReportSource = RDOC;
            FRR.ShowDialog();
        }
    }
}
