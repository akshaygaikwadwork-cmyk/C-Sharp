using System.Data.SqlClient;

string connectionString = "Server=3.108.21.243;Database=BluestarCpsd;User ID=csatuser;Password=Umesh@321;Encrypt=True;TrustServerCertificate=True;";

using (var connection = new SqlConnection(connectionString))
{
    try
    {
        connection.Open();
        Console.WriteLine("Connection successful!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        File.AppendAllText("log.txt", $"{DateTime.Now}: {ex.Message}{Environment.NewLine}");
    }
}