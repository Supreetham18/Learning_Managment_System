    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Data;
    using System.Data.SqlClient;
    using System.Configuration;


    namespace FLMWebFormsApp.Data.Dao
    {
        public abstract class LmsDao : ILmsDao
        {
            private readonly string _connString;
            protected SqlConnection con; // create connection with sql server db
            protected SqlCommand cmd;    // to execute the query for save, update, delete
            protected SqlDataAdapter da; // select query execution and fill the data in dataset or datatable

            public LmsDao()
            {
                _connString = "server = localhost; initial catalog =lms; integrated security=true";
                //"server =.; initial catalog =lms; integrated security=true";
                con = new SqlConnection(_connString);
                cmd = con.CreateCommand();
            }

            protected int PerformSaveUpdateDelete(string query)//Connection Oriented Architecture
            {
                int rowsAffected = 0;
                try
                {
                    //if you are not created cmd above in constructor then uncomment below line
                    //cmd = new SqlCommand(query, con);
                    //then next two lines cannot be used
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = query;
                    con.Open();
                    //return cmd.ExecuteNonQuery(); or // it will return number of rows affected
                    rowsAffected = cmd.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error in executing the query :" + ex.Message);
                }
                finally
                {
                    if (con.State.ToString() == "Open")
                    {
                        con.Close();
                    }
                }
                return rowsAffected;
            }

            protected DataTable GetData(string query) //Disconneted Oriented Architecture 
            {
                DataTable dt = null;
                try
                {
                    da = new SqlDataAdapter(query, con);
                    dt = new DataTable();
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error in executing the query :" + ex.Message);
                }
                return dt;
            }

            public abstract int SaveUpdateDelete(object model, string operation);
            public abstract DataTable GetAllRecords();
            public abstract DataTable GetOneRecord(int id);
        }
    }