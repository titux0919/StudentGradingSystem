using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Repositories
{
    // Repozitorija grupių duomenų prieigai
    public class GrupeRepository
    {
        // Gauti visas grupes
        public List<Grupe> GetAll()
        {
            var rezultatas = new List<Grupe>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "SELECT Id, Pavadinimas FROM grupes";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Skaitome visas eiles iš DB
                    while (reader.Read())
                    {
                        rezultatas.Add(new Grupe
                        {
                            Id = reader.GetInt32("Id"),
                            Pavadinimas = reader.GetString("Pavadinimas")
                        });
                    }
                }
            }

            return rezultatas;
        }

        // Pridėti naują grupę
        public void Add(Grupe grupe)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "INSERT INTO grupes (Pavadinimas) VALUES (@pavadinimas)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // Perduodame pavadinimą per parametrą
                    cmd.Parameters.AddWithValue("@pavadinimas", grupe.Pavadinimas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Atnaujinti esamos grupės pavadinimą pagal ID
        public void Update(Grupe grupe)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "UPDATE grupes SET Pavadinimas = @pavadinimas WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pavadinimas", grupe.Pavadinimas);
                    cmd.Parameters.AddWithValue("@id", grupe.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ištrinti grupę pagal ID
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "DELETE FROM grupes WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
