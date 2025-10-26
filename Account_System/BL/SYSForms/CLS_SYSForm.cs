using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Account_System.BL.SYSForms
{
    class CLS_SYSForm
    {
        #region Company

        public void AddCompany(string aname, string ename, string apos, string epos, string telephone, string fax, string email, string website, byte[] image) 
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[9];
            parametar[0] = new SqlParameter("@C_ARNAME", SqlDbType.NVarChar, 50);
            parametar[0].Value = aname;

            parametar[1] = new SqlParameter("@C_ENNAME", SqlDbType.NVarChar, 50);
            parametar[1].Value = ename;

            parametar[2] = new SqlParameter("@C_APOS", SqlDbType.NVarChar, 120);
            parametar[2].Value = apos;

            parametar[3] = new SqlParameter("@C_EPOS", SqlDbType.NVarChar, 120);
            parametar[3].Value = epos;

            parametar[4] = new SqlParameter("@C_TEL", SqlDbType.NVarChar, 20);
            parametar[4].Value = telephone;

            parametar[5] = new SqlParameter("@C_FAX", SqlDbType.NVarChar, 20);
            parametar[5].Value = fax;

            parametar[6] = new SqlParameter("@C_EMAIL", SqlDbType.NVarChar, 20);
            parametar[6].Value = email;

            parametar[7] = new SqlParameter("@C_WEBSITE", SqlDbType.NVarChar, 100);
            parametar[7].Value = email;

            parametar[8] = new SqlParameter("@C_LOGO", SqlDbType.Image);
            parametar[8].Value = image;

            Conn.ExecuteCmd("Comp_Add", parametar);
            Conn.closeConnection();
        }
        

        public DataTable GetAllCompanyData()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable("Data Company");
            DT = Conn.SelectData("Get_Comp_Alone", null);
            return DT;
        }

             public void EditCompany(int c_no, string aname, string ename, string apos, string epos, string telephone, string fax, string email, string website, byte[] image)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[10];

            parametar[0] = new SqlParameter("@C_NO", SqlDbType.Int);
            parametar[0].Value = c_no;

            parametar[1] = new SqlParameter("@C_ARNAME", SqlDbType.NVarChar, 50);
            parametar[1].Value = aname;

            parametar[2] = new SqlParameter("@C_ENNAME", SqlDbType.NVarChar, 50);
            parametar[2].Value = ename;

            parametar[3] = new SqlParameter("@C_APOS", SqlDbType.NVarChar, 120);
            parametar[3].Value = apos;

            parametar[4] = new SqlParameter("@C_EPOS", SqlDbType.NVarChar, 120);
            parametar[4].Value = epos;

            parametar[5] = new SqlParameter("@C_TEL", SqlDbType.NVarChar, 20);
            parametar[5].Value = telephone;

            parametar[6] = new SqlParameter("@C_FAX", SqlDbType.NVarChar, 20);
            parametar[6].Value = fax;

            parametar[7] = new SqlParameter("@C_EMAIL", SqlDbType.NVarChar, 20);
            parametar[7].Value = email;

            parametar[8] = new SqlParameter("@C_WEBSITE", SqlDbType.NVarChar, 100);
            parametar[8].Value = email;

            parametar[9] = new SqlParameter("@C_LOGO", SqlDbType.Image);
            parametar[9].Value = image;

            Conn.ExecuteCmd("Comp_Update", parametar);
            Conn.closeConnection();
        }

        public void DeleteCompany(int C_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[1];
            parametar[0] = new SqlParameter("C_NO", SqlDbType.Int);
            parametar[0].Value = C_NO;

            Conn.ExecuteCmd("Comp_Delete", parametar);
            Conn.closeConnection();
        }

        #endregion

        #region Funds








        #endregion
        #region Banks


        public DataTable Get_All_Cash(int Test)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@cash_test", SqlDbType.Int);
            parameter[0].Value = Test;


            DataTable DT = new DataTable();
            DT = Conn.SelectData("Cash_Get_All_Cash", parameter);
            Conn.closeConnection();

            return DT;
        }

        public void Add_Cash(int ACC_NO, string ACC_NAME, int Test)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[3];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;

            parameter[1] = new SqlParameter("@ACC_ANAME", SqlDbType.NVarChar, 50);
            parameter[1].Value = ACC_NAME;

            parameter[2] = new SqlParameter("@ACC_Test", SqlDbType.Int);
            parameter[2].Value = Test;

            Conn.ExecuteCmd("Cash_add", parameter);

            Conn.closeConnection();


        }






        #endregion
        #region Curr

        public DataTable Get_All_Curr()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_All_Curr", null);
            Conn.closeConnection();

            return DT;
        }

        public void Curr_Add(string aname, string symbol, double exch, string part, int type)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[5];
            //parameter[0] = new SqlParameter("@Curr_ENAME", SqlDbType.NVarChar);
            //parameter[0].Value = ename;

            parameter[0] = new SqlParameter("@Curr_ANAME", SqlDbType.NVarChar);
            parameter[0].Value = aname;

            parameter[1] = new SqlParameter("@Curr_Symbol", SqlDbType.NVarChar);
            parameter[1].Value = symbol;

            parameter[2] = new SqlParameter("@Curr_Exch", SqlDbType.Money);
            parameter[2].Value = exch;

            parameter[3] = new SqlParameter("@Curr_Part", SqlDbType.NVarChar);
            parameter[3].Value = part;

            parameter[4] = new SqlParameter("@Curr_Type", SqlDbType.Int);
            parameter[4].Value = type;

            Conn.ExecuteCmd("Curr_Add", parameter);
            Conn.closeConnection();
        }

        public void Curr_Edit(int Curr_NO, string aname, string symbol, double exch, string part, int type)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[6];
            //parameter[0] = new SqlParameter("@Curr_ENAME", SqlDbType.NVarChar);
            //parameter[0].Value = ename;

            parameter[0] = new SqlParameter("@Curr_ANAME", SqlDbType.NVarChar);
            parameter[0].Value = aname;

            parameter[1] = new SqlParameter("@Curr_Symbol", SqlDbType.NVarChar);
            parameter[1].Value = symbol;

            parameter[2] = new SqlParameter("@Curr_Exch", SqlDbType.Money);
            parameter[2].Value = exch;

            parameter[3] = new SqlParameter("@Curr_Part", SqlDbType.NVarChar);
            parameter[3].Value = part;

            parameter[4] = new SqlParameter("@Curr_Type", SqlDbType.Int);
            parameter[4].Value = type;

            parameter[5] = new SqlParameter("@Curr_NO", SqlDbType.Int);
            parameter[5].Value = Curr_NO;

            Conn.ExecuteCmd("Curr_Update", parameter);
            Conn.closeConnection();
        }

        public void Curr_Delete(int Curr_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Curr_NO", SqlDbType.Int);
            parameter[0].Value = Curr_NO;

            Conn.ExecuteCmd("Curr_Delete", parameter);
            Conn.closeConnection();
        }


        public DataTable Get_Curr_Exch(string ANAME)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Curr_ANAME", SqlDbType.NVarChar, 25);
            parameter[0].Value = ANAME;

            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_Curr_Exch", parameter);
            Conn.closeConnection();

            return DT;
        }


        #endregion


        #region cash

            public DataTable Get_All_Cashes()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_All_Cashes", null);
            Conn.closeConnection();

            return DT;
        }

        public DataTable Get_Cash_ACC_NO(string Aname)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@C_ACC_ANAME", SqlDbType.NVarChar);
            parameter[0].Value = Aname;

            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_Cash_Acc_NO", parameter);
            Conn.closeConnection();

            return DT;
        }


        #endregion

    }
}
