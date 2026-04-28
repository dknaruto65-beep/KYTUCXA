using System.Data.SqlClient;

namespace Quanlykytucxa
{
    public class Database
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
@"Data Source=DESKTOP-8MHB0PQ\SQLEXPRESS;Initial Catalog=KYTUCXA;Integrated Security=True");
        }
    }
}