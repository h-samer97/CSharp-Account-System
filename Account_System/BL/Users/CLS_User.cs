using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Account_System.BL.Users
{
    class CLS_User
    {
        public DataTable Generate_User_ID()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Generate_User_ID", null);
            Conn.closeConnection();

            return DT;
        }

        public DataTable Get_All_Users()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_All_Users", null);
            Conn.closeConnection();
            return DT;
        }

        public void Add_Users(int U_NO, string U_FNAME, string U_UNAME, string U_PWD, string U_TEL, string U_EMAIL, byte[] U_IMG, int U_Status, int U_Type)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[9];

            parametar[0] = new SqlParameter("@U_NO", SqlDbType.Int);
            parametar[0].Value = U_NO;

            parametar[1] = new SqlParameter("@U_FNAME", SqlDbType.NVarChar);
            parametar[1].Value = U_FNAME;

            parametar[2] = new SqlParameter("@U_UNAME", SqlDbType.NVarChar);
            parametar[2].Value = U_UNAME;

            parametar[3] = new SqlParameter("@U_PWD", SqlDbType.NVarChar);
            parametar[3].Value = U_PWD;

            parametar[4] = new SqlParameter("@U_TEL", SqlDbType.NVarChar);
            parametar[4].Value = U_TEL;

            parametar[5] = new SqlParameter("@U_EMAIL", SqlDbType.NVarChar);
            parametar[5].Value = U_EMAIL;

            parametar[6] = new SqlParameter("@U_IMG", SqlDbType.Image);
            parametar[6].Value = U_IMG;

            parametar[7] = new SqlParameter("@U_Status", SqlDbType.Int);
            parametar[7].Value = U_Status;

            parametar[8] = new SqlParameter("@U_Type", SqlDbType.Int);
            parametar[8].Value = U_Type;

            Conn.ExecuteCmd("User_Add", parametar);
            Conn.closeConnection();
        }
        public void Editers(int U_NO, string U_FNAME, string U_UNAME, string U_PWD, string U_TEL, string U_EMAIL, byte[] U_IMG, int U_Status, int U_Type)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[9];

            parametar[0] = new SqlParameter("@U_NO", SqlDbType.Int);
            parametar[0].Value = U_NO;

            parametar[1] = new SqlParameter("@U_FNAME", SqlDbType.NVarChar);
            parametar[1].Value = U_FNAME;

            parametar[2] = new SqlParameter("@U_UNAME", SqlDbType.NVarChar);
            parametar[2].Value = U_UNAME;

            parametar[3] = new SqlParameter("@U_PWD", SqlDbType.NVarChar);
            parametar[3].Value = U_PWD;

            parametar[4] = new SqlParameter("@U_TEL", SqlDbType.NVarChar);
            parametar[4].Value = U_TEL;

            parametar[5] = new SqlParameter("@U_EMAIL", SqlDbType.NVarChar);
            parametar[5].Value = U_EMAIL;

            parametar[6] = new SqlParameter("@U_IMG", SqlDbType.Image);
            parametar[6].Value = U_IMG;

            parametar[7] = new SqlParameter("@U_Status", SqlDbType.Int);
            parametar[7].Value = U_Status;

            parametar[8] = new SqlParameter("@U_Type", SqlDbType.Int);
            parametar[8].Value = U_Type;

            Conn.ExecuteCmd("User_Update", parametar);
            Conn.closeConnection();
        }

        public void Delete_User(int U_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();
            SqlParameter[] parametar = new SqlParameter[1];

            parametar[0] = new SqlParameter("@U_NO", SqlDbType.Int);
            parametar[0].Value = U_NO;
            Conn.ExecuteCmd("User_Delete", parametar);
            Conn.closeConnection();
        }
    }
}
