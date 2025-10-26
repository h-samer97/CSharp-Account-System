using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Account_System.BL.Bonds
{
    class CLS_Bond
    {
        public DataTable Generate_Bond_NO(int B_Type )
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@Bond_type", SqlDbType.Int);
            parameter[0].Value = B_Type;

            DataTable DT = new DataTable();
            DT = Conn.SelectData("Generate_Bond_NO", parameter);
            Conn.closeConnection();

            return DT;

        }

        public void Bond_HDR_Add(int b_no,
                                DateTime b_date,
                                int b_type,
                                int b_post,
                                string b_note,
                                double acc_balance,
                                int acc_cach_no,
                                int acc_bank_no,
                                int u_add,
                                DateTime acc_date,
                                int J_NO
            )
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[11];

            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = b_no;

            parameter[1] = new SqlParameter("@B_DATE", SqlDbType.DateTime);
            parameter[1].Value = b_date;

            parameter[2] = new SqlParameter("@B_NOTE", SqlDbType.NVarChar);
            parameter[2].Value = b_note;

            parameter[3] = new SqlParameter("@B_TYPE", SqlDbType.Int);
            parameter[3].Value = b_type;
   
            parameter[4] = new SqlParameter("@B_POST", SqlDbType.Int);
            parameter[4].Value = b_post;

            parameter[5] = new SqlParameter("@ACC_BALANCE", SqlDbType.Money);
            parameter[5].Value = acc_balance;

            parameter[6] = new SqlParameter("@ACC_CACH_NO", SqlDbType.Int);
            parameter[6].Value = acc_bank_no;
      
            parameter[7] = new SqlParameter("@ACC_BANK_NO", SqlDbType.Int);
            parameter[7].Value = acc_bank_no;

            parameter[8] = new SqlParameter("@U_ADD", SqlDbType.Int);
            parameter[8].Value = u_add;

            parameter[9] = new SqlParameter("@ACC_DATE", SqlDbType.DateTime);
            parameter[9].Value = acc_date;

            parameter[10] = new SqlParameter("@J_NO", SqlDbType.DateTime);
            parameter[10].Value = J_NO;

            Conn.ExecuteCmd("Bond_Hdr_Add", parameter);

            Conn.closeConnection();
        }

        public void Bond_HDR_Update(int b_no,
                                DateTime b_date,
                                int b_type,
                                int b_post,
                                string b_note,
                                double acc_balance,
                                int acc_cach_no,
                                int acc_bank_no,
                                int u_update,
                                DateTime acc_date,
                                int J_NO
            )
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[11];

            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = b_no;

            parameter[1] = new SqlParameter("@B_DATE", SqlDbType.DateTime);
            parameter[1].Value = b_date;

            parameter[2] = new SqlParameter("@B_NOTE", SqlDbType.NVarChar);
            parameter[2].Value = b_note;

            parameter[3] = new SqlParameter("@B_TYPE", SqlDbType.Int);
            parameter[3].Value = b_type;

            parameter[4] = new SqlParameter("@B_POST", SqlDbType.Int);
            parameter[4].Value = b_post;

            parameter[5] = new SqlParameter("@ACC_BALANCE", SqlDbType.Money);
            parameter[5].Value = acc_balance;

            parameter[6] = new SqlParameter("@ACC_CACH_NO", SqlDbType.Int);
            parameter[6].Value = acc_bank_no;

            parameter[7] = new SqlParameter("@ACC_BANK_NO", SqlDbType.Int);
            parameter[7].Value = acc_bank_no;

            parameter[8] = new SqlParameter("@U_EDIT", SqlDbType.Int);
            parameter[8].Value = u_update;

            parameter[9] = new SqlParameter("@EDIT_DATE", SqlDbType.DateTime);
            parameter[9].Value = acc_date;

            parameter[10] = new SqlParameter("@J_NO", SqlDbType.DateTime);
            parameter[10].Value = J_NO;

            Conn.ExecuteCmd("Bond_Hdr_Update", parameter);

            Conn.closeConnection();
        }

        public void Bond_details_add(int acc_no, double amount, string b_note, int b_curr, int b_no, double curr_exch)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = acc_no;

            parameter[1] = new SqlParameter("@AMOUNT", SqlDbType.Money);
            parameter[1].Value = amount;

            parameter[2] = new SqlParameter("@B_NOTE", SqlDbType.NVarChar);
            parameter[2].Value = b_note;

            parameter[3] = new SqlParameter("@B_CURR", SqlDbType.Int);
            parameter[3].Value = b_curr;

            parameter[4] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[4].Value = b_no;

            parameter[5] = new SqlParameter("@Curr_Exch", SqlDbType.NVarChar, 250);
            parameter[5].Value = curr_exch;

            Conn.ExecuteCmd("Bond_Bdy_Add", parameter);

            Conn.closeConnection();

        }

        public void Bond_details_Update(int acc_no, double amount, string b_note, int b_curr, int b_no, double curr_exch)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[6];
            parameter[0] = new SqlParameter("@ACC_NO", SqlDbType.Int);
            parameter[0].Value = acc_no;

            parameter[1] = new SqlParameter("@AMOUNT", SqlDbType.Money);
            parameter[1].Value = amount;

            parameter[2] = new SqlParameter("@B_NOTE", SqlDbType.NVarChar);
            parameter[2].Value = b_note;

            parameter[3] = new SqlParameter("@B_CURR", SqlDbType.Int);
            parameter[3].Value = b_curr;

            parameter[4] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[4].Value = b_no;

            parameter[5] = new SqlParameter("@Curr_Exch", SqlDbType.NVarChar, 250);
            parameter[5].Value = curr_exch;

            Conn.ExecuteCmd("Bond_Bdy_Update", parameter);

            Conn.closeConnection();

        }

        public void Bond_details_Delete(int b_no)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = b_no;

            Conn.ExecuteCmd("Bond_Bdy_Delete", parameter);

            Conn.closeConnection();

        }



        public DataTable Show_Bond_Head(int B_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = B_NO;

           

            DT = Conn.SelectData("Show_Bond_Hdr", parameter);

            Conn.closeConnection();

            return DT;
        }

        public DataTable Show_Bond_Details(int B_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = B_NO;



            DT = Conn.SelectData("Show_Bond_Details", parameter);

            Conn.closeConnection();

            return DT;
        }

        public void Bond_HDR_Delete(int B_NO)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            SqlParameter[] parameter = new SqlParameter[1];

            parameter[0] = new SqlParameter("@B_NO", SqlDbType.Int);
            parameter[0].Value = B_NO;

            Conn.ExecuteCmd("Bond_Hdr_Delete", parameter);

            Conn.closeConnection();

        }

        public DataTable Get_Bond_Max(int B_TYPE)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@B_TYPE", SqlDbType.Int);
            parameter[0].Value = B_TYPE;



            DT = Conn.SelectData("Get_Bond_Max", parameter);

            Conn.closeConnection();

            return DT;
        }

        public DataTable Get_Bond_Min(int B_TYPE)
        {
            DAL.connectDB Conn = new DAL.connectDB();
            Conn.openConnection();

            DataTable DT = new DataTable();

            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@B_TYPE", SqlDbType.Int);
            parameter[0].Value = B_TYPE;



            DT = Conn.SelectData("Get_Bond_Min", parameter);

            Conn.closeConnection();

            return DT;
        }



    }
}
