using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;//Sql server client lib
using System.Data;
using System.Data.SqlTypes;//needed for Dataset

namespace ConsoleAppADONetDemo
{
    internal class DBConnections
    {
        static String connectionString = @"Data Source=IBM-FNZ3SB4\SQLEXPRESS;Initial Catalog=StudentManagementSystemContext;Integrated Security=True";

        public static void ShowConnectionString()
        {
            Console.WriteLine(connectionString);
        }
        public static void SqlDataReader(string query) //Disconnected Architecture
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader sdr = cmd.ExecuteReader();
                    Console.WriteLine($"{sdr.GetName(0)}                {sdr.GetName(1)}                    {sdr.GetName(2)}");
                    Console.WriteLine("-------------------------------------------------------------------------------");
                    while (sdr.Read())
                    {
                        Console.WriteLine($"{sdr[0]}                     {sdr[1]}                        {sdr[2]}");
                    }
                    sdr.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message );
                }
                   
            }

        } 
        public static void ShowDataFromStudent()
        {
            try
            {
                using(SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand()
                    {
                        Connection = connection,
                        CommandText = "dbo.pr_ShowAllStudents",
                        CommandType = CommandType.StoredProcedure
                    };
                    using(SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataSet dataset = new DataSet();
                        adapter.Fill(dataset);
                        adapter.Update(dataset);

                        foreach(DataRow row in dataset.Tables[0].Rows)
                        {
                            Console.WriteLine($"Student id: {row[0]}, name: {row[1]}, email : {row[2]}, address : {row[3]}");

                        }
                    }
                }
            }catch(Exception ex)
            {
                Console.WriteLine (ex.Message); 
            }
        }

    }
}
