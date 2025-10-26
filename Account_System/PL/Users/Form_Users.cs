using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace Account_System.PL.Users
{
    public partial class Form_Users : Form
    {
        BL.Users.CLS_User CLS_User = new BL.Users.CLS_User();
        public Form_Users()
        {
            InitializeComponent();
            Show_Data();
        }

        void Show_Data()
        {
            dgv_users.DataSource = CLS_User.Get_All_Users();
            dgv_users.Columns[0].HeaderText = "User No.";
            dgv_users.Columns[1].Visible = false;
            dgv_users.Columns[2].HeaderText = "User Name";
            dgv_users.Columns[3].Visible = false;
            dgv_users.Columns[4].HeaderText = "Phone No.";
            dgv_users.Columns[5].Visible = false;
            dgv_users.Columns[6].Visible = false;
            dgv_users.Columns[7].Visible = false;
            dgv_users.Columns[8].Visible = false;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void btn_users_new_Click(object sender, EventArgs e)
        {
            foreach(var control in this.group_user.Controls)
            {
                if(control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                    ((TextBox)control).Enabled = true;
                }
            }
            txt_users_no.Enabled = false;
            txt_users_no.Text = CLS_User.Generate_User_ID().Rows[0][0].ToString();
            pb_users.Image = null;
            btn_users_save.Enabled = true;
            btn_users_browse.Enabled = true;
            btn_users_clear.Enabled = true;
            txt_users_fullName.Focus();
        }

        private void group_user_Enter(object sender, EventArgs e)
        {

        }

        private void textBox6_Validated(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^\w+([._-]\w+)*@\w+([-.]\w+)*\.\w+$");
            if (!reg.IsMatch(label_txt_users_email.Text))
            {
                MessageBox.Show("Invaled Data Email", "Error Field Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label_txt_users_email.Focus();
            }
        }

        private void btn_users_browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.FileName = "All File|*.jpg;*.png";
            if(OFD.ShowDialog() == DialogResult.OK)
            {
                pb_users.Image = Image.FromFile(OFD.FileName);
            }
        }

        private void btn_users_clear_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do You Delete Logo?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
            pb_users.Image = null;

            } 
        }

        private void btn_users_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_users_save_Click(object sender, EventArgs e)
        {

            byte[] BinaryImg;
            int Status;
            int User;


            try
            {
                    if (chk_users_status_user.Checked)
                {
                    Status = 0;
                } else
                {
                    Status = 1;
                }

                if (rb_admin.Checked)
                {
                    User = 1;
                }
                else
                {
                    User = 0;
                }

                MemoryStream MS = new MemoryStream();
                pb_users.Image.Save(MS, pb_users.Image.RawFormat);
                BinaryImg = MS.ToArray();

                CLS_User.Add_Users(Convert.ToInt32(txt_users_no.Text),
                txt_users_fullName.Text,
                txt_users_user.Text,
                txt_users_password.Text,
                txt_users_phone.Text,
                txt_users_email.Text,
                BinaryImg,
                Status,
                User);

                MessageBox.Show("DATA SAVED TO DATABASE", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Update Data In data grid View
                Show_Data();

          

            }
            catch (Exception Ex)
            {
                MessageBox.Show("Error -->" + Ex);
            }
        }

        private void btn_users_edit_Click(object sender, EventArgs e)
        {
            byte[] BinaryImg;
            int Status;
            int User;


            try
            {
                if (chk_users_status_user.Checked)
                {
                    Status = 0;
                }
                else
                {
                    Status = 1;
                }

                if (rb_admin.Checked)
                {
                    User = 1;
                }
                else
                {
                    User = 0;
                }

                MemoryStream MS = new MemoryStream();
                pb_users.Image.Save(MS, pb_users.Image.RawFormat);
                BinaryImg = MS.ToArray();

                CLS_User.Editers(Convert.ToInt32(txt_users_no.Text),
                txt_users_fullName.Text,
                txt_users_user.Text,
                txt_users_password.Text,
                txt_users_phone.Text,
                txt_users_email.Text,
                BinaryImg,
                Status,
                User);

                MessageBox.Show("Data Edit Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Show_Data();



            }
            catch (Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }

        private void dgv_users_DoubleClick(object sender, EventArgs e)
        {
            txt_users_no.Text = dgv_users.CurrentRow.Cells[0].Value.ToString();
            txt_users_fullName.Text = dgv_users.CurrentRow.Cells[1].Value.ToString();
            txt_users_user.Text = dgv_users.CurrentRow.Cells[2].Value.ToString();
            txt_users_password.Text = dgv_users.CurrentRow.Cells[3].Value.ToString();
            txt_users_phone.Text = dgv_users.CurrentRow.Cells[4].Value.ToString();
            txt_users_email.Text = dgv_users.CurrentRow.Cells[5].Value.ToString();

            if (dgv_users.CurrentRow.Cells[6].Value.ToString() == "")
            {
                pb_users.Image = null;
            }
            else
            {
                byte[] BinaryImage = (byte[])dgv_users.CurrentRow.Cells[6].Value;
                MemoryStream MS = new MemoryStream(BinaryImage);
                pb_users.Image = Image.FromStream(MS);
            }

            if (Convert.ToInt32(dgv_users.CurrentRow.Cells[8].Value) == 1)
            {
                rb_admin.Checked = true;
            }
            else
            {
                rb_users_limit.Checked = true;
            }

            if (Convert.ToInt32(dgv_users.CurrentRow.Cells[7].Value) == 0)
            {
                chk_users_status_user.Checked = true;
            }
            else
            {
                chk_users_status_user.Checked = false;
            }
            btn_users_edit.Enabled = true;
            btn_users_browse.Enabled = true;
            btn_users_clear.Enabled = true;
            btn_users_delete.Enabled = true;

            foreach (var control in this.group_user.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Enabled = true;
                }
            }

        }

        private void btn_users_delete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do You Delete These User?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                CLS_User.Delete_User(Convert.ToInt32(txt_users_no.Text));
                Show_Data();
                MessageBox.Show("User Ws deleted!");
            }
        }

        private void Form_Users_Load(object sender, EventArgs e)
        {

        }

        private void dgv_users_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
