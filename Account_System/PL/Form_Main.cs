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

namespace Account_System.PL
{
    public partial class Form_Main : Form
    {
        PL.Bonds.Form_Bonds FB = new Bonds.Form_Bonds();
        BL.Accounts.CLS_Account BACA = new BL.Accounts.CLS_Account();
        public Form_Main()
        {
            InitializeComponent();
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = BACA.Get_All_Accounts();
            dgv_acc_list.DataSource = DT;
            User.Text = Program.userName;
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void connectDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Delete Conn_FRM = new PL.SYSForms.Delete();
            Conn_FRM.ShowDialog();
        }

        private void copmanyDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Form_Company company = new PL.SYSForms.Form_Company();
            company.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.Users.Form_Users Form_Users = new Users.Form_Users();
            Form_Users.ShowDialog();
        }

        private void accountManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.Account.Form_Accounts FA = new Account.Form_Accounts();
            FA.ShowDialog();
        }

        private void boxiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Form_Cash Cash1 = new SYSForms.Form_Cash();
            Cash1.Text = "Boxes";
            Cash1.grp_cash_cash.Text = "Boxes";
            Cash1.txt_cash_acc_function.Text = "1";
            Cash1.ShowDialog();
        }

        private void banksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Form_Cash Cash2 = new SYSForms.Form_Cash();
            Cash2.Text = "Banks";
            Cash2.grp_cash_cash.Text = "Bankss";
            Cash2.txt_cash_acc_function.Text = "2";
            Cash2.ShowDialog();
        }

        private void currencyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.curr CR = new SYSForms.curr();
            CR.ShowDialog();
        }

        private void قيداليوميةالعامToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Journal.Form_Journal FJ = new BL.Journal.Form_Journal();
            FJ.ShowDialog();
        }

        private void exchangeBondToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FB.Text = "The Bill Of Exchange";
            FB.grp_bonds.Text = "The Bill Of Exchange";
            FB.txt_bond_type.Text = "2";
            FB.ShowDialog();
        }

        private void ستدالقبضToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FB.Text = "Receipt Voucher";
            FB.grp_bonds.Text = "Data Receipt Voucher";
            FB.txt_bond_type.Text = "3";
            FB.ShowDialog();
        }

        private void createBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.SYSForms.Form_Backup FS = new BL.SYSForms.Form_Backup();
            FS.ShowDialog();

        }

        private void restoreBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.SYSForms.Form_Restore FS = new BL.SYSForms.Form_Restore();
            FS.ShowDialog();
        }

        private void printAccountingManuallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument RDC = new ReportDocument();
                RDC.Load(Application.StartupPath + @"\Report\chartOfAccountSys.rpt");
                PL.Report.Form_Report FRM_RPT = new PL.Report.Form_Report();
                FRM_RPT.CRV.ReportSource = RDC;
                FRM_RPT.ShowDialog();
            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error Print Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void accountStatementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Form_Acc_Query FAQ = new SYSForms.Form_Acc_Query();
            FAQ.ShowDialog();
        }

        private void حركةالصندوقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.SYSForms.Form_Trail_Balance FRB = new SYSForms.Form_Trail_Balance();
            FRB.ShowDialog();
        }

        private void الميزانيةالعموميةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.Report.Form_End_Balance FEB = new Report.Form_End_Balance();
            FEB.txt_ptype.Text = "1";
            FEB.Text = "الميزانية العمومية";
            FEB.ShowDialog();
        }

        private void الأرباحوالخسائرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PL.Report.Form_End_Balance FEB = new Report.Form_End_Balance();
            FEB.txt_ptype.Text = "2";
            FEB.Text = "الأرباح والخسائر";
            FEB.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
