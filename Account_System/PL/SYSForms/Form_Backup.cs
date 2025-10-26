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
    public partial class Form_Backup : Form
    {
        DAL.connectDB Conn = new DAL.connectDB();
        public Form_Backup()
        {
            InitializeComponent();
        }

        private void btn_create_bak_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog File = new SaveFileDialog();
                File.Filter = "backup(*.bak)|*.bak";

                if (File.ShowDialog() == DialogResult.OK)
                {
                    string fileName = File.FileName + "-" + DateTime.Now.ToShortDateString().Replace("/", "-") + DateTime.Now.ToShortTimeString().Replace(":", "-") + ".bak";
                    string CmdText = "backup database AccDB to disk='" + fileName + "'";
                    Conn.openConnection();
                    Conn.ExcuteText(CmdText);
                    Conn.closeConnection();
                }
            } catch(Exception Error)
            {
                MessageBox.Show(Convert.ToString(Error));
            }
        }
    }
}
