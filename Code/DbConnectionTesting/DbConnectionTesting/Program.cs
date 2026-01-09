using System.Data;
using System.Data.SqlClient;

DBConnectionStatus();
static bool DBConnectionStatus()
{
    try
    {
        using (SqlConnection sqlConn =
            new SqlConnection(@"Data Source=DESKTOP-I5LLE3S\SQLEXPRESS;Initial Catalog=Asp_DOT_NetCore_DB;TrustServerCertificate=True;Trusted_Connection=true;"))
        {
            sqlConn.Open();
            return (sqlConn.State == ConnectionState.Open);
        }
    }
    catch (SqlException)
    {
        return false;
    }
    catch (Exception)
    {
        return false;
    }
}