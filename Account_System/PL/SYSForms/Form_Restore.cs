using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Account_System.BL.SYSForms
{
    public partial class Form_Restore : Form
    {
        DAL.connectDB Conn = new DAL.connectDB();
        public Form_Restore()
        {
            InitializeComponent();
        }

        private void btn_restore_bak_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog File = new OpenFileDialog();
                File.Filter = "Restore File (*.bak)|*.bak";

                if (File.ShowDialog() == DialogResult.OK)
                {
                    string fileName = File.FileName + "-" + DateTime.Now.ToShortDateString().Replace("/", "-") + DateTime.Now.ToShortTimeString().Replace(":", "-") + ".bak";
                    string CmdText = "alter database AccDB set offline with rollback immediate; restore database AccDB from disk='" + fileName + "'";
                    Conn.openConnection();
                    Conn.ExcuteText(CmdText);
                    Conn.closeConnection();
                }
                //Conn.ExcuteText();
            }
            catch (Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }

        private void btn_exit_bak_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
