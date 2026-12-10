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

        public static void InitialiserSchema()
        {
            using SqlConnection con = GetConnection();
            con.Open();
            const string script = @"
                IF OBJECT_ID(N'dbo.Adherents', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Adherents
                    (
                        IdAdherent INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Adherents PRIMARY KEY,
                        Nom NVARCHAR(100) NOT NULL,
                        Prenom NVARCHAR(100) NOT NULL,
                        Email NVARCHAR(200) NULL,
                        Telephone NVARCHAR(30) NULL,
                        DateInscription DATE NOT NULL CONSTRAINT DF_Adherents_DateInscription DEFAULT CAST(GETDATE() AS DATE)
                    );
                END;

                IF OBJECT_ID(N'dbo.Emprunts', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Emprunts
                    (
                        IdEmprunt INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Emprunts PRIMARY KEY,
                        IdAdherent INT NOT NULL,
                        IdLivre INT NOT NULL,
                        DateEmprunt DATE NOT NULL CONSTRAINT DF_Emprunts_DateEmprunt DEFAULT CAST(GETDATE() AS DATE),
                        DateRetourPrevue DATE NOT NULL,
                        DateRetour DATE NULL,
                        CONSTRAINT FK_Emprunts_Adherents FOREIGN KEY (IdAdherent) REFERENCES dbo.Adherents(IdAdherent),
                        CONSTRAINT FK_Emprunts_Livres FOREIGN KEY (IdLivre) REFERENCES dbo.Livres(IdLivre)
                    );
                END;";
            using SqlCommand cmd = new SqlCommand(script, con);
            cmd.ExecuteNonQuery();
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