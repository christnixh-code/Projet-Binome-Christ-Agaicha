using Microsoft.Data.SqlClient;

namespace BiblioGest
{
    internal static class Connexion
    {
        private const string ConnectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DataBase;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TesterConnexion(out string message)
        {
            try
            {
                using SqlConnection con = GetConnection();
                con.Open();
                message = "Connexion à la base de données réussie.";
                return true;
            }
            catch (SqlException ex)
            {
                message = $"Erreur de connexion : {ex.Message}";
                return false;
            }
        }
    }
}