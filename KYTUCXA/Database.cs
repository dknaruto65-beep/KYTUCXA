using System.Data.SqlClient;

namespace KYTUCXA
{
    class Database
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Server=DESKTOP-8MHB0PQ\SQLEXPRESS;Database=KYTUCXA;Trusted_Connection=True;"
            );
        }
    }
}