using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Account_System.DAL;

namespace Account_System.BL.Users
{
    class Login
    {
        public DataTable LoginTest(string username, string password)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("U_Name", SqlDbType.NVarChar, 20);
            para[0].Value = username;
            para[1] = new SqlParameter("U_PWD", SqlDbType.NVarChar, 20);
            para[1].Value = password;

            DataTable dt = new DataTable();
            dt = Conn.SelectData("Login_Test", para);
            Conn.closeConnection();

            return dt;
        }
    }
}
