using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrystalDecisions.CrystalReports.Engine;
using System.Windows.Forms;
using System.Globalization;

namespace Account_System.PL.Report
{
    public partial class Form_End_Balance : Form
    {
        BL.SYSForms.CLS_SYSForm CSF = new BL.SYSForms.CLS_SYSForm();
        BL.Accounts.CLS_Account CLA = new BL.Accounts.CLS_Account();
        public Form_End_Balance()
        {
            InitializeComponent();
        }

        private void Form_End_Balance_Load(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CSF.Get_All_Curr();
            cb_curr.DataSource = DT;
            cb_curr.DisplayMember = "Curr_ANAME";
            cb_curr.ValueMember = "Curr_NO";

            if (txt_total.Text != "0")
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

            if (DT.Rows.Count > 0)
            {
                txt_exch.Text = DT.Rows[0][2].ToString();
            }
            else
            {
                txt_exch.Text = "<No Currency>";
            }
        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CLA.Get_End_Balance(Convert.ToDouble(txt_exch.Text), Convert.ToDateTime(dtp_start.Text), Convert.ToDateTime(dtp_end.Text), Convert.ToInt32(txt_ptype.Text));

            double Balance_debit = 0;
            double Balance_Credit = 0;

            if (DT.Rows.Count > 0)
            {
                dgv_acc_end.DataSource = DT;

                for (int k = 0; k < dgv_acc_end.Rows.Count; k++)
                {
                    Balance_debit += Convert.ToDouble(dgv_acc_end.Rows[k].Cells[2].Value);
                    Balance_Credit += Convert.ToDouble(dgv_acc_end.Rows[k].Cells[3].Value);
                }

                txt_debit.Text = Balance_debit.ToString("0.00");
                txt_credit.Text = Balance_Credit.ToString("0.00");
                txt_total.Text = (Balance_debit - Balance_Credit).ToString("0.00");

            }
            else
            {
                MessageBox.Show("No Data Source", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_print_Click(object sender, EventArgs e)
        {

            PL.Report.DT_Acc_Report DS = new DT_Acc_Report();
            CultureInfo culture = CultureInfo.InvariantCulture;

            try
            {
                for (int j = 0; j < dgv_acc_end.Rows.Count; j++)
                {
                    DS.End_Balance.Rows.Add(
                        Convert.ToDateTime(dtp_start.Text),
                        Convert.ToDateTime(dtp_end.Text),
                        cb_curr.Text,
                        double.Parse(txt_exch.Text, culture),
                        txt_ptype.Text,
                        Convert.ToString(dgv_acc_end.Rows[j].Cells[4].Value),
                        Convert.ToString(dgv_acc_end.Rows[j].Cells[0].Value),
                        double.Parse(dgv_acc_end.Rows[j].Cells[2].Value.ToString(), culture),
                        double.Parse(dgv_acc_end.Rows[j].Cells[3].Value.ToString(), culture),
                        double.Parse(dgv_acc_end.Rows[j].Cells[5].Value.ToString(), culture),
                        double.Parse(txt_debit.Text, culture),
                        double.Parse(txt_credit.Text, culture),
                        double.Parse(txt_total.Text, culture),
                        Convert.ToString(dgv_acc_end.Rows[j].Cells[1].Value)
                    );
                }

                ReportDocument RDOC = new ReportDocument();
                RDOC.Load(Application.StartupPath + @"\Report\rpt_end_balance.rpt");

                RDOC.SetDataSource(DS);

                PL.Report.Form_Report FRR = new Report.Form_Report();
                FRR.CRV.ReportSource = RDOC;
                FRR.ShowDialog();

            }
            catch (Exception Error)
            {
                MessageBox.Show("فشل في عرض التقرير. تأكد من صحة تنسيق التاريخ والأرقام (التفاصيل: " + Error.Message + ")",
                                "خطأ حرج", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
