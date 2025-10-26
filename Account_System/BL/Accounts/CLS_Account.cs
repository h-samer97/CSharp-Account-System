using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Account_System.DAL;

namespace Account_System.BL.Accounts
{
    class CLS_Account
    {
        public DataTable Get_All_FinalACC()
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_FinalACC", null);

            return DT;
        }

        public DataTable Get_All_AccType()
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_AllType", null);

            return DT;
        }

        public DataTable Get_All_Accounts()
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            DT = Conn.SelectData("Get_All_Accounts", null);
            Conn.closeConnection();

            return DT;
        }

        public DataTable Get_Account_Alone(int ACC_NO)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;
            DT = Conn.SelectData("Get_Alone_Account", parameter);
            Conn.closeConnection();

            return DT;
        }

        public void Edit_Account(
            int ACC_NO,
            int ACC_PARENT_NO,
            string ACC_ANAME,
            int ACC_TYPE,
            int ACC_REPORT,
            int ACC_LEVEL,
            double ACC_DEBIT,
            double ACC_CREDIT,
            double ACC_BALANCE)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[9];

            parameter[0] = new SqlParameter("@ACC_PARENT_NO", SqlDbType.Int);
            parameter[0].Value = ACC_PARENT_NO;

            parameter[1] = new SqlParameter("@ACC_ANAME", SqlDbType.NVarChar);
            parameter[1].Value = ACC_ANAME;

            parameter[2] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[2].Value = ACC_NO;

            parameter[3] = new SqlParameter("@ACC_TYPE", SqlDbType.Int);
            parameter[3].Value = ACC_TYPE;

            parameter[4] = new SqlParameter("@ACC_REPORT", SqlDbType.Int);
            parameter[4].Value = ACC_REPORT;

            parameter[5] = new SqlParameter("@ACC_LEVEL", SqlDbType.Int);
            parameter[5].Value = ACC_LEVEL;

            parameter[6] = new SqlParameter("@ACC_DEBIT", SqlDbType.Money);
            parameter[6].Value = ACC_DEBIT;

            parameter[7] = new SqlParameter("@ACC_CREDIT", SqlDbType.Money);
            parameter[7].Value = ACC_CREDIT;
        
            parameter[8] = new SqlParameter("@ACC_BALANCE", SqlDbType.Money);
            parameter[8].Value = ACC_BALANCE;

            Conn.ExecuteCmd("Accounts_Update", parameter);
            Conn.closeConnection();
        }

        public void Add_Account(int ACC_PARENT_NO,
            string ACC_ANAME,
            int ACC_TYPE,
            int ACC_REPORT,
            int ACC_LEVEL,
            double ACC_DEBIT,
            double ACC_CREDIT,
            double ACC_BALANCE)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[8];

            parameter[0] = new SqlParameter("@ACC_PARENT_NO", SqlDbType.Int);
            parameter[0].Value = ACC_PARENT_NO;

            parameter[1] = new SqlParameter("@ACC_ANAME", SqlDbType.NVarChar);
            parameter[1].Value = ACC_ANAME;

            //parameter[3] = new SqlParameter("@ACC_ENAME", SqlDbType.NVarChar);
            //parameter[3].Value = ACC_NO;

            parameter[2] = new SqlParameter("@ACC_TYPE", SqlDbType.Int);
            parameter[2].Value = ACC_TYPE;

            parameter[3] = new SqlParameter("@ACC_REPORT", SqlDbType.Int);
            parameter[3].Value = ACC_REPORT;

            parameter[4] = new SqlParameter("@ACC_LEVEL", SqlDbType.Int);
            parameter[4].Value = ACC_LEVEL;

            parameter[5] = new SqlParameter("@ACC_DEBIT", SqlDbType.Money);
            parameter[5].Value = ACC_DEBIT;

            parameter[6] = new SqlParameter("@ACC_CREDIT", SqlDbType.Money);
            parameter[6].Value = ACC_CREDIT;

            parameter[7] = new SqlParameter("@ACC_BALANCE", SqlDbType.Money);
            parameter[7].Value = ACC_BALANCE;

            Conn.ExecuteCmd("Acc_Add", parameter);
            Conn.closeConnection();
        }

        public void Delete_Account(int ACC_NO)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;
            Conn.ExecuteCmd("Accounts_Delete", parameter);
            Conn.closeConnection();
        }

        public DataTable Account_Test(int ACC_NO)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;
            DT = Conn.SelectData("Account_Test", parameter);
            Conn.closeConnection();

            return DT;
        }

        public DataTable Journal_Test(int ACC_NO)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;
            DT = Conn.SelectData("Journal_Test", parameter);
            Conn.closeConnection();

            return DT;
        }

        public DataTable Search_In_Account(string text)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
            DataTable DT = new DataTable();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@txt", SqlDbType.NVarChar, 20);
            parameter[0].Value = text;
            DT = Conn.SelectData("Search_In_Account", parameter);
            Conn.closeConnection();

            return DT;
        }

        public void Delete_Cash(int ACC_NO, int test)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();
           

            SqlParameter[] parameter = new SqlParameter[2];

            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = ACC_NO;

            parameter[1] = new SqlParameter("@Test", SqlDbType.Int);
            parameter[1].Value = test;

            Conn.ExecuteCmd("Cash_Delete", parameter);
            Conn.closeConnection();

        }

        public DataTable Get_Trail_Balance(double Exch, DateTime FromDate, DateTime ToDate)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[3];

            parameter[0] = new SqlParameter("@curr_exch", SqlDbType.Money);
            parameter[0].Value = Exch;

            parameter[1] = new SqlParameter("@from_date", SqlDbType.Date);
            parameter[1].Value = FromDate;

            parameter[2] = new SqlParameter("@to_date", SqlDbType.Date);
            parameter[2].Value = ToDate;

            DataTable DT = new DataTable();
            DT = Conn.SelectData("Trail_Balance", parameter);
            Conn.closeConnection();
            return DT;
        }

        public DataTable Get_End_Balance(double Exch, DateTime FromDate, DateTime ToDate, int ReportType)
        {
            connectDB Conn = new connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[4];

            parameter[0] = new SqlParameter("@curr_exch", SqlDbType.Money);
            parameter[0].Value = Exch;

            parameter[1] = new SqlParameter("@from_date", SqlDbType.Date);
            parameter[1].Value = FromDate;

            parameter[2] = new SqlParameter("@to_date", SqlDbType.Date);
            parameter[2].Value = ToDate;

            parameter[3] = new SqlParameter("@ptype", SqlDbType.Int);
            parameter[3].Value = ReportType;

            DataTable DT = new DataTable();
            DT = Conn.SelectData("End_Balance", parameter);
            Conn.closeConnection();
            return DT;
        }

    }
}
