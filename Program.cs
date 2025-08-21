using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppADONetDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string query = "select * from Student";
            // DBConnections.SqlDataReader(query);
            DBConnections.ShowDataFromStudent();
        }
    }
}
