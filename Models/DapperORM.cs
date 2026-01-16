using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Dapper;

namespace Dapper.Models
{
    public class DapperORM
    {
        // must be hidden
        private static readonly string connectionString = "Server=ORIGENT0126-3;Database=DapperDB;Trusted_Connection=True;"; 

        public static void ExecuteWithoutReturn(string procName, DynamicParameters param = null)
        {
            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                connection.Execute(procName, param, commandType: CommandType.StoredProcedure);
            }
        }

        
        public static T ExecuteReturnScalar<T>(string procName, DynamicParameters param = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return (T)Convert.ChangeType(
                    connection.ExecuteScalar(procName, param, commandType: CommandType.StoredProcedure),
                    typeof(T)
                );
            }
        }

        // DapperORM.ReturnList<EmployeeModel> <= IEnumerable<T>
        public static IEnumerable<T> ReturnList<T>(string procName, DynamicParameters param = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return connection.Query<T>(procName, param, commandType: CommandType.StoredProcedure);
            }
        }
    }
}