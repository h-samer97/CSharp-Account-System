using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Account_System.DAL
{
    public class connectDB
    {
        public SqlConnection Connect;
        public SqlCommand Cmd = new SqlCommand();
        public connectDB()
        {
            
           // string Mode = Properties.Settings.Default.Mode;
            //string Mode = "win";

            /*if (Mode == "win")
            {

                try
                {
                    Connect = new SqlConnection("server=" + Properties.Settings.Default.Server + ";database=" + Properties.Settings.Default.DB + ";integrated security=true;");
                } catch(Exception e)
                {
                    Connect = new SqlConnection("server=DESKTOP-HBPF0NE\\H_SAMER97;database=AccDB;integrated security=true;");
                } finally
                {
                    MessageBox.Show("تم اختيار اتصال بديل ");
                }

            } else
            {
                Connect = new SqlConnection("server=" + Properties.Settings.Default.Server + ";database=" + Properties.Settings.Default.DB + ";integrated security=false;user id="+Properties.Settings.Default.User+";password="+Properties.Settings.Default.Password+"");
            }*/
            Connect = new SqlConnection("server=DESKTOP-HBPF0NE\\H_SAMER97;database=AccDB;integrated security=true;");

        }
        public void openConnection()
        {
            if(Connect.State != ConnectionState.Open)
            {
                Connect.Open();
            }
        }


        public void closeConnection()
        {
            if (Connect.State == ConnectionState.Open)
            {
                Connect.Close();
            }
        }


        public void ExecuteCmd(string storedProc, SqlParameter[] parametar)
        {
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.CommandText = storedProc;
            Cmd.Connection = Connect;
            if(parametar != null)
            {
                Cmd.Parameters.AddRange(parametar);
            }
            Cmd.ExecuteNonQuery();
        }

        public DataTable SelectData(string storedProc, SqlParameter[] parametar)
        {
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.CommandText = storedProc;
            Cmd.Connection = Connect;

            if (parametar != null)
            {
                for(int i = 0; i < parametar.Length; i++)
                {
                    Cmd.Parameters.Add(parametar[i]);
                }
            }
            SqlDataAdapter SDA = new SqlDataAdapter(Cmd);
            DataTable DT = new DataTable();

            try
            {
                DT.Clear();
                SDA.Fill(DT);

            }catch(Exception Error)
            {
                MessageBox.Show("Samethink Wrong" + Convert.ToString(Error));
            }

            

            return DT;
        }

        public DataTable SelectData(string Query)
        {
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.CommandText = Query;

            
            SqlDataAdapter SDA = new SqlDataAdapter(Query, Connect);
            DataTable DT = new DataTable();

            try
            {
                DT.Clear();
                SDA.Fill(DT);

            }
            catch (Exception Error)
            {
                MessageBox.Show("Somethink Wrong" + Convert.ToString(Error));
            }

            return DT;
        }


        public void ExcuteText(string text)
        {
            Cmd.CommandType = CommandType.Text;
            Cmd.CommandText = text;
            Cmd.Connection = Connect;

            Cmd = new SqlCommand(text, Connect);
            Cmd.ExecuteNonQuery();
        }


    }
}
