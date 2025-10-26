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
    public partial class Form_Accounts : Form
    {
        BL.Accounts.CLS_Account CA = new BL.Accounts.CLS_Account();
        public Form_Accounts()
        {
            InitializeComponent();
            Fill_ComboBox();
        }
        public void Fill_ComboBox()
        {
            Create_Node();
            cb_account_report.DataSource = CA.Get_All_FinalACC();
            cb_account_report.ValueMember = "ACC_REPORT_NO";
            cb_account_report.DisplayMember = "ACC_REPORT_ANAME";

            cb_account_type.DataSource = CA.Get_All_AccType();
            cb_account_type.ValueMember = "ACC_TYPE_NO";
            cb_account_type.DisplayMember = "ACC_ANAME";
        }

        private void Create_Node()
        {
            TreeNode TN = new TreeNode();
            treeview_acc.Nodes.Clear();
            DataView DV = new DataView(CA.Get_All_Accounts());
            DV.RowFilter = "ACC_PARENT_NO=0";

            foreach (DataRowView DRV in DV)
            {
                TN = new TreeNode(DRV["ACC_NO"].ToString() + " " + DRV["ACC_ANAME"].ToString());
                TN.Tag = DRV["ACC_NO"].ToString();
                treeview_acc.Nodes.Add(TN);
            }
            foreach (TreeNode Tree_Node in treeview_acc.Nodes)
            {
                Node_Child(Tree_Node);
            }
        }

        private void Node_Child(TreeNode ND)
        {
            TreeNode CTN;
            DataView DV = new DataView(CA.Get_All_Accounts());
            DV.RowFilter = "ACC_PARENT_NO=" + Convert.ToInt32(ND.Tag);

            foreach (DataRowView DRV in DV)
            {
                CTN = new TreeNode(DRV["ACC_NO"].ToString() + " " + DRV["ACC_ANAME"].ToString());
                CTN.Tag = DRV["ACC_NO"].ToString();
                ND.Nodes.Add(CTN);
                Node_Child(CTN);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void grp_acc_buttons_Enter(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btn_acc_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void Clearnce()
        {
            foreach (var control in grp_acc_inputs.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                    ((TextBox)control).Enabled = true;
                    btn_acc_save.Enabled = true;

                }
            }
        }

        private void btn_acc_new_Click(object sender, EventArgs e)
        {
            Clearnce();
            txt_acc_account_no.Enabled = true;
            txt_acc_account_no.Focus();
            btn_acc_save.Enabled = true;
            cb_account_type.Enabled = true;
            cb_account_report.Enabled = true;
            txt_acc_account_no.Enabled = false;
        }

        private void treeview_acc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            txt_account_tag.Text = treeview_acc.SelectedNode.Tag.ToString();
            btn_acc_save.Enabled = false;

            foreach(var control in this.grp_acc_inputs.Controls)
            {
                if(control is TextBox)
                {
                    ((TextBox)control).Enabled = true;
                }
                    txt_acc_account_no.Enabled = false;
            }

        }

        private void txt_account_tag_TextChanged(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CA.Get_Account_Alone(Convert.ToInt32(txt_account_tag.Text));
            if (DT.Rows.Count > 0)
            {
                txt_acc_account_no.Text = DT.Rows[0][0].ToString();
                txt_acc_parent_no.Text = DT.Rows[0][1].ToString();
                txt_acc_account_name.Text = DT.Rows[0][2].ToString();
                txt_acc_account_level.Text = DT.Rows[0][3].ToString();
                txt_acc_account_debit.Text = DT.Rows[0][4].ToString();
                txt_acc_account_creadit.Text = DT.Rows[0][5].ToString();
                txt_acc_account_balance.Text = DT.Rows[0][6].ToString();
                cb_account_report.SelectedValue = DT.Rows[0][7].ToString();
                cb_account_type.SelectedValue = DT.Rows[0][8].ToString();
            }
        }

        private void txt_acc_account_no_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_acc_account_no_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= 48 && e.KeyChar <= 57)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void btn_acc_save_Click(object sender, EventArgs e)
        {
            try
            {
                CA.Add_Account(
                    Convert.ToInt32(txt_acc_parent_no.Text),
                    txt_acc_account_name.Text,
                    Convert.ToInt32(cb_account_type.SelectedValue),
                    Convert.ToInt32(cb_account_report.SelectedValue),
                    Convert.ToInt32(txt_acc_account_level.Text),
                    Convert.ToDouble(txt_acc_account_debit.Text),
                    Convert.ToDouble(txt_acc_account_creadit.Text),
                    Convert.ToDouble(txt_acc_account_balance.Text));

                Create_Node();
                btn_acc_save.Enabled = false;
                MessageBox.Show("These Account Was Saved!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            }
            catch (Exception Error)
            {
                MessageBox.Show("Error " + Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_acc_edit_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable DT = new DataTable();
                DT = CA.Account_Test(Convert.ToInt32(txt_acc_account_no.Text));
                if (DT.Rows.Count > 0)
                {
                    MessageBox.Show("This Record Merge on Account", "Delete Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataTable DTJ = new DataTable();
                DTJ = CA.Journal_Test(Convert.ToInt32(txt_acc_account_no.Text));
                if (DT.Rows.Count > 0)
                {
                    MessageBox.Show("This Record Merge on Account", "Delete Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                CA.Edit_Account(
                    Convert.ToInt32(txt_acc_account_no.Text),
                    Convert.ToInt32(txt_acc_parent_no.Text),
                    txt_acc_account_name.Text,
                    Convert.ToInt32(cb_account_type.SelectedValue),
                    Convert.ToInt32(cb_account_report.SelectedValue),
                    Convert.ToInt32(txt_acc_account_level.Text),
                    Convert.ToDouble(txt_acc_account_debit.Text),
                    Convert.ToDouble(txt_acc_account_creadit.Text),
                    Convert.ToDouble(txt_acc_account_balance.Text));


                Create_Node();
                btn_acc_save.Enabled = false;
                MessageBox.Show("These Account Was Edited!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            }
            catch (Exception Error)
            {
                MessageBox.Show("Error " + Error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_acc_delete_Click(object sender, EventArgs e)
        {
            DataTable DT = new DataTable();
            DT = CA.Account_Test(Convert.ToInt32(txt_acc_account_no.Text));
            if (DT.Rows.Count > 0)
            {
                MessageBox.Show("This Record Merge on Account", "Delete Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataTable DTJ = new DataTable();
            DTJ = CA.Journal_Test(Convert.ToInt32(txt_acc_account_no.Text));
            if (DT.Rows.Count > 0)
            {
                MessageBox.Show("This Record Merge on Account", "Delete Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Do You Want Delete This Record?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            { 
                CA.Delete_Account(Convert.ToInt32(txt_acc_account_no.Text));
                Create_Node();
                MessageBox.Show("This Record Was Deleted", "Delete Account", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Empty Fields 

                foreach(var control in this.grp_acc_inputs.Controls)
                {
                    if(control is TextBox)
                    {
                        ((TextBox)control).Text = "";
                    }
                }


            }

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
