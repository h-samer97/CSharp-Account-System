using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Account_System.DAL;
using Account_System.BL.SYSForms;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Account_System.PL.SYSForms
{
    public partial class Form_Company : Form
    {
        BL.SYSForms.CLS_SYSForm CS = new BL.SYSForms.CLS_SYSForm();
        
        public Form_Company()
        {
            InitializeComponent();
            dgv_table();
        }

        public void dgv_table()
        {
            dgv_company_data.DataSource = CS.GetAllCompanyData();
            dgv_company_data.Columns[0].Visible = false;
            dgv_company_data.Columns[1].HeaderText = "Name";
            dgv_company_data.Columns[2].Visible = false;
            dgv_company_data.Columns[3].HeaderText = "Address";
            dgv_company_data.Columns[4].Visible = false;
            dgv_company_data.Columns[5].HeaderText = "Telephon";
            dgv_company_data.Columns[6].HeaderText = "Fax";
            dgv_company_data.Columns[7].Visible = false;
            dgv_company_data.Columns[8].Visible = false;
            dgv_company_data.Columns[9].Visible = false;
        }

        public void Set_Arabic_Language()
        {
            try
            {
                InputLanguage Arabic = InputLanguage.FromCulture(new CultureInfo("ar-EG"));
                InputLanguage.CurrentInputLanguage = Arabic;
            } catch (Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error Switch Lang::AR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void Set_English_Language()
        {
            try
            {
                InputLanguage English = InputLanguage.FromCulture(new CultureInfo("en"));
                InputLanguage.CurrentInputLanguage = English;
            }
            catch (Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error), "Error Switch Lang::EN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form_Company_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            Set_English_Language();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btn_company_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_company_browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.FileName = "All file|*.gif;*.png;*.jpg;*.bmp";
            if(OFD.ShowDialog() == DialogResult.OK) // On Click OK
            {
                pb_company_logo.Image = Image.FromFile(OFD.FileName);
            }
            MessageBox.Show("Done");
        }

        private void btn_company_clear_Click(object sender, EventArgs e)
        {
            pb_company_logo.Image = null;
            if(pb_company_logo.Image == null)
            {
                MessageBox.Show("Logo Was Deleted");
            }
        }

        private void btn_company_new_Click(object sender, EventArgs e)
        {
            foreach(var control in tlp_comp.Controls)
            {
                if(control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                    ((TextBox)control).Enabled = true;
                }
            }
            pb_company_logo.Image = null;
            btn_company_browse.Enabled = true;
            btn_company_save.Enabled = true;
            txt_company_name_ar.Focus();
        }

        private void btn_company_save_Click(object sender, EventArgs e)
        {

            byte[] BinaryImage;

            if(pb_company_logo.Image == null)
            {
                MessageBox.Show("You Be Must Insert Logo","Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            } else
            {
                MemoryStream Ms = new MemoryStream();
                pb_company_logo.Image.Save(Ms, pb_company_logo.Image.RawFormat);
                BinaryImage = Ms.ToArray();
                CS.AddCompany(txt_company_name_ar.Text, txt_company_name_en.Text, txt_company_adrress_ar.Text, txt_company_adrress_en.Text, txt_company_tel.Text, txt_company_fax.Text, txt_company_email.Text, txt_company_web.Text, BinaryImage);
                dgv_table();
                MessageBox.Show("Done", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void dgv_company_data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgv_company_data.DataSource = CS.GetAllCompanyData();
        }

        private void txt_company_name_ar_Enter(object sender, EventArgs e)
        {
            Application.CurrentInputLanguage = InputLanguage.FromCulture(new CultureInfo("ar-sy"));
        }

        private void txt_company_adrress_ar_TextChanged(object sender, EventArgs e)
        {
            Set_Arabic_Language();
        }

        private void txt_company_adrress_en_TextChanged(object sender, EventArgs e)
        {
            Set_English_Language();
        }

        private void txt_company_email_TextChanged(object sender, EventArgs e)
        {
            Set_English_Language();
        }

        private void txt_company_web_TextChanged(object sender, EventArgs e)
        {
            Set_English_Language();
        }
        private void dgv_company_data_DoubleClick(object sender, EventArgs e)
        {
      
            txt_company_name_ar.Text    = dgv_company_data.CurrentRow.Cells[1].Value.ToString();
            txt_company_name_en.Text    = dgv_company_data.CurrentRow.Cells[2].Value.ToString();
            txt_company_adrress_ar.Text = dgv_company_data.CurrentRow.Cells[3].Value.ToString();
            txt_company_adrress_en.Text = dgv_company_data.CurrentRow.Cells[4].Value.ToString();
            txt_company_tel.Text        = dgv_company_data.CurrentRow.Cells[5].Value.ToString();
            txt_company_fax.Text        = dgv_company_data.CurrentRow.Cells[6].Value.ToString();
            txt_company_email.Text      = dgv_company_data.CurrentRow.Cells[7].Value.ToString();
            txt_company_web.Text        = dgv_company_data.CurrentRow.Cells[8].Value.ToString();

            byte[] BinaryImg = (byte[])dgv_company_data.CurrentRow.Cells[9].Value;
            MemoryStream MS = new MemoryStream(BinaryImg);
            pb_company_logo.Image = Image.FromStream(MS);

            foreach (var control in this.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Enabled = true;
                }
                btn_company_browse.Enabled = true;
            }

        }

        private void btn_company_update_Click(object sender, EventArgs e)
        {
            byte[] BinaryImage;

            if (pb_company_logo.Image == null)
            {
                MessageBox.Show("You Must Be Insert Image", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // Create Memory Stream Logo Campany
                MemoryStream Ms = new MemoryStream();
                pb_company_logo.Image.Save(Ms, pb_company_logo.Image.RawFormat);
                BinaryImage = Ms.ToArray();
                int C_NO = Convert.ToInt32(dgv_company_data.CurrentRow.Cells[0].Value);

                CS.EditCompany(C_NO ,txt_company_name_ar.Text, txt_company_name_en.Text, txt_company_adrress_ar.Text, txt_company_adrress_en.Text, txt_company_tel.Text, txt_company_fax.Text, txt_company_email.Text, txt_company_web.Text, BinaryImage);
                dgv_table();
                MessageBox.Show("Done", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btn_company_delete_Click(object sender, EventArgs e)
        {
            if((MessageBox.Show("Do You Delete This Record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)) == DialogResult.Yes)
            {
                BL.SYSForms.CLS_SYSForm CSF = new CLS_SYSForm();
                int C_NO = Convert.ToInt32(dgv_company_data.CurrentRow.Cells[0].Value);
                CSF.DeleteCompany(C_NO);
                dgv_table();
                MessageBox.Show("These Record Was Deleted", "Delete Record Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);


                foreach (var control in this.Controls)
                {
                    if (control is TextBox)
                    {
                        ((TextBox)control).Text = string.Empty;
                        ((TextBox)control).Enabled = false;

                    }
                    btn_company_browse.Enabled = false;
                    pb_company_logo.Image = null;
                }
            }
        }

        private void txt_company_email_Validated(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^\w+([._-]\w+)*@\w+([-.]\w+)*\.\w+$");
            if (!reg.IsMatch(txt_company_email.Text))
            {
                MessageBox.Show("Invaled Data Email","Error Field Email",MessageBoxButtons.OK,MessageBoxIcon.Error);
                txt_company_email.Focus();
            }
        }

        private void txt_company_web_Validated(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^(\w+\.)*\w+([-.]\w+)*\.\w+$");
            if (!reg.IsMatch(txt_company_web.Text))
            {
                MessageBox.Show("Invaled Data Web", "Error Field web", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_company_web.Focus();
            }
        }

        private void txt_company_name_ar_MouseClick(object sender, MouseEventArgs e)
        {
            Set_Arabic_Language();
        }

        private void txt_company_name_ar_TextChanged(object sender, EventArgs e)
        {
            Set_Arabic_Language();
        }

        private void txt_company_adrress_ar_MouseClick(object sender, MouseEventArgs e)
        {
            Set_Arabic_Language();
        }

        private void txt_company_name_en_MouseClick(object sender, MouseEventArgs e)
        {
            Set_English_Language();
        }

        private void txt_company_adrress_en_MouseClick(object sender, MouseEventArgs e)
        {
            Set_English_Language();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
