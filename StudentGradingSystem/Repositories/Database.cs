using MySql.Data.MySqlClient;

namespace StudentGradingSystem.Repositories
{
    // bendra duomenų bazės konfigūracija
    public static class Database
    {
        // duomenų bazės prisijungimo eilutė
        public static string ConnectionString =
            "Server=localhost;Database=AkademineIS;Uid=root;Pwd=;";
    }
}
