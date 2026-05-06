using System.Data.SqlClient;

namespace FootballStatsApp
{
    internal static class Database
    {
        public const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=FootballStatsDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        public static void EnsureCreated()
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();

            string[] requiredObjects =
            {
                "dbo.takimlar",
                "dbo.oyuncular",
                "dbo.transfer_gecmisi",
                "dbo.v_OyuncuDetay",
                "dbo.vw_PuanDurumu"
            };

            foreach (string objectName in requiredObjects)
            {
                using SqlCommand command = new SqlCommand("SELECT OBJECT_ID(@ObjectName)", connection);
                command.Parameters.AddWithValue("@ObjectName", objectName);

                if (command.ExecuteScalar() == DBNull.Value)
                {
                    throw new InvalidOperationException($"Gerekli veritabani nesnesi bulunamadi: {objectName}");
                }
            }
        }
    }
}
