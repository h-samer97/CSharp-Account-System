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
    public partial class Form_Acc_Sheet : Form
    {
        public Form_Acc_Sheet()
        {
            InitializeComponent();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            // Create DataTable for Report File

            DataTable DT = new DataTable();
            DT.Clear();

            DT.Columns.Add("j_date");
            DT.Columns.Add("process_type");
            DT.Columns.Add("acc_no");
            DT.Columns.Add("acc_debit", typeof(float));
            DT.Columns.Add("note");
            DT.Columns.Add("acc_credit", typeof(float));
            DT.Columns.Add("acc_name");
            DT.Columns.Add("from_date");
            DT.Columns.Add("to_date");
            DT.Columns.Add("curr_name");
            DT.Columns.Add("curr_exch");
            DT.Columns.Add("total_debit", typeof(float));
            DT.Columns.Add("total_credit", typeof(float));
            DT.Columns.Add("total_deff", typeof(float));


            for(int i = 0; i < dgv_acc_check.Rows.Count; i++)
            {
                DT.Rows.Add(
                    dgv_acc_check.Rows[i].Cells[0].Value, // Date
                    dgv_acc_check.Rows[i].Cells[1].Value, // Process
                    dgv_acc_check.Rows[i].Cells[2].Value, // Account Number
                    dgv_acc_check.Rows[i].Cells[3].Value, // Debit
                    dgv_acc_check.Rows[i].Cells[4].Value, // Note
                    dgv_acc_check.Rows[i].Cells[5].Value, // Credit
                    dgv_acc_check.Rows[i].Cells[6].Value, // Account Name
                    dgv_acc_check.Rows[i].Cells[7].Value, // Post
                    txt_exch.Text,
                    txt_debit.Text,
                    txt_credit.Text,
                    txt_total.Text
                    );
            }

            ReportDocument RDOC = new ReportDocument();
            RDOC.Load(Application.StartupPath + @"\Report\report_acc_sheet.rpt");

            RDOC.SetDataSource(DT);

            PL.Report.Form_Report RFR = new Report.Form_Report();
            RFR.CRV.ReportSource = RDOC;
            RFR.ShowDialog();


        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_Acc_Sheet_Load(object sender, EventArgs e)
        {

        }
    }
}
