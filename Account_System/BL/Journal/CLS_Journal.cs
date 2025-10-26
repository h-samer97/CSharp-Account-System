using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Account_System.BL.Journal
{
    class CLS_Journal
    {
        public DataTable Generate_Journal_NO()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            DT = Conn.SelectData("Generate_Journal_NO", null);

            return DT;
        }
        public DataTable Get_User_NO(string uname)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@USERNAME", SqlDbType.NVarChar, 20);
            parameter[0].Value = uname;

            DT = Conn.SelectData("Get_User_NO", parameter);

            return DT;
        }

        public void Journal_HDR_Add(int J_NO, DateTime J_DATE, int J_TYPE, string J_NOTE, int J_POST, double T_DEBIT, double T_CREDIT, double BALANCE, int User_Add, DateTime Add_DATE, int CURR_NO, double CURR_Exch, int p_type)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[13];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

            parameter[1] = new SqlParameter("@J_DATE", SqlDbType.DateTime);
            parameter[1].Value = J_DATE;

            parameter[2] = new SqlParameter("@J_NOTE", SqlDbType.NVarChar, 250);
            parameter[2].Value = J_NOTE;

            parameter[3] = new SqlParameter("@J_TYPE", SqlDbType.Int);
            parameter[3].Value = J_TYPE;

            parameter[4] = new SqlParameter("@J_POST", SqlDbType.Int);
            parameter[4].Value = J_POST;

            parameter[5] = new SqlParameter("@T_DEBIT", SqlDbType.Money);
            parameter[5].Value = T_DEBIT;

            parameter[6] = new SqlParameter("@T_CREDIT", SqlDbType.Money);
            parameter[6].Value = T_CREDIT;

            parameter[7] = new SqlParameter("@T_BALANCE", SqlDbType.Money);
            parameter[7].Value = BALANCE;

            parameter[8] = new SqlParameter("@U_ACC", SqlDbType.Int);
            parameter[8].Value = User_Add;

            parameter[9] = new SqlParameter("@ACC_DATE", SqlDbType.DateTime);
            parameter[9].Value = Add_DATE;

            parameter[10] = new SqlParameter("@Curr_NO", SqlDbType.Int);
            parameter[10].Value = CURR_NO;

            parameter[11] = new SqlParameter("@Curr_exch", SqlDbType.Money);
            parameter[11].Value = CURR_Exch;

            parameter[12] = new SqlParameter("@P_Number", SqlDbType.Int);
            parameter[12].Value = p_type;

            Conn.ExecuteCmd("Journal_Hdr_Add", parameter);

            Conn.closeConnection();

        }

        public void Journal_Body_Add(int ACC_NO, double ACC_Debit, double ACC_CREDIT, string J_NOTE, int J_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@_ID", SqlDbType.Int);
            parameter[0].Value = ACC_NO;

            parameter[1] = new SqlParameter("@J_ACC_NO", SqlDbType.Int);
            parameter[1].Value = J_NO;

            parameter[2] = new SqlParameter("@ACC_DEBIT", SqlDbType.Money);
            parameter[2].Value = ACC_Debit;

            parameter[3] = new SqlParameter("@ACC_CREDIT", SqlDbType.Money);
            parameter[3].Value = ACC_CREDIT;

            parameter[4] = new SqlParameter("@J_NOTE", SqlDbType.NVarChar, 250);
            parameter[4].Value = J_NOTE;

            Conn.ExecuteCmd("tbl_Journal_Details", parameter);

            Conn.closeConnection();

        }

        public DataTable Show_Journal_HDR(int J_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

             DT = Conn.SelectData("Show_jouranl_HDR", parameter);

            return DT;

        }

        public DataTable Show_Journal_Details(int J_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

            DT = Conn.SelectData("Show_jouranl_Details", parameter);

            return DT;

        }

        public void Journal_Hdr_Update(int J_NO, DateTime J_DATE, int J_TYPE, string J_NOTE, int J_POST, double T_DEBIT, double T_CREDIT, double BALANCE, int User_Edit, DateTime Edit_DATE, int CURR_NO, double CURR_Exch)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

            parameter[1] = new SqlParameter("@J_DATE", SqlDbType.DateTime);
            parameter[1].Value = J_DATE;

            parameter[2] = new SqlParameter("@J_NOTE", SqlDbType.NVarChar, 250);
            parameter[2].Value = J_NOTE;

            parameter[3] = new SqlParameter("@J_TYPE", SqlDbType.Int);
            parameter[3].Value = J_TYPE;

            parameter[4] = new SqlParameter("@J_POST", SqlDbType.Int);
            parameter[4].Value = J_POST;

            parameter[5] = new SqlParameter("@T_DEBIT", SqlDbType.Money);
            parameter[5].Value = T_DEBIT;

            parameter[6] = new SqlParameter("@T_CREDIT", SqlDbType.Money);
            parameter[6].Value = T_CREDIT;

            parameter[7] = new SqlParameter("@T_BALANCE", SqlDbType.Money);
            parameter[7].Value = BALANCE;

            parameter[8] = new SqlParameter("@U_EDIT", SqlDbType.Int);
            parameter[8].Value = User_Edit;

            parameter[9] = new SqlParameter("@EDIT_DATE", SqlDbType.DateTime);
            parameter[9].Value = Edit_DATE;

            parameter[10] = new SqlParameter("@Curr_NO", SqlDbType.Int);
            parameter[10].Value = CURR_NO;

            parameter[11] = new SqlParameter("@Curr_exch", SqlDbType.Money);
            parameter[11].Value = CURR_Exch;

            Conn.ExecuteCmd("journal_Hdr_Update", parameter);

            Conn.closeConnection();
        }

        public void Journal_Details_Update(int ACC_NO, double ACC_Debit, double ACC_CREDIT, string J_NOTE, int J_NO)
        {
           
         DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

                SqlParameter[] parameter = new SqlParameter[5];
                parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
                parameter[0].Value = J_NO;

                parameter[1] = new SqlParameter("@J_ACC_NO", SqlDbType.Int);
                  parameter[1].Value = ACC_NO;

                parameter[2] = new SqlParameter("@ACC_DEBIT", SqlDbType.Money);
                 parameter[2].Value = ACC_Debit;

                parameter[3] = new SqlParameter("@ACC_CREDIT", SqlDbType.Money);
                  parameter[3].Value = ACC_CREDIT;

                   parameter[4] = new SqlParameter("@J_NOTE", SqlDbType.NVarChar, 250);
                     parameter[4].Value = J_NOTE;

                Conn.ExecuteCmd("Journal_Bdy_Update", parameter);

                Conn.closeConnection();

        }

        
        public void Delete_Journal_hdr(int J_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

            Conn.ExecuteCmd("Journal_Hdr_Delete", parameter);

            Conn.closeConnection();
        }

        public void Delete_Journal_body(int J_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[12];
            parameter[0] = new SqlParameter("@J_NO", SqlDbType.Int);
            parameter[0].Value = J_NO;

            Conn.ExecuteCmd("Journal_Bdy_Delete", parameter);

            Conn.closeConnection();
        }

        public DataTable Get_Journal_First()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

           DataTable DT = Conn.SelectData("Get_Jouranl_First", null);

            Conn.closeConnection();

            return DT;
        }

        public DataTable Get_Journal_Last()
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = Conn.SelectData("Get_Jouranl_Last", null);

            Conn.closeConnection();

            return DT;
        }




    }
}
