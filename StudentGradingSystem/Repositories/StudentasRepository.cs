using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using System.Collections.Generic;

namespace StudentGradingSystem.Repositories
{
    // Repozitorija studentų duomenų prieigai
    public class StudentasRepository
    {
        // Gauti visus studentus
        public List<Studentas> GetAll()
        {
            var list = new List<Studentas>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "SELECT Id, Vardas, Pavarde, GrupeId FROM studentai";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Skaitom visus studentus iš DB
                    while (reader.Read())
                    {
                        list.Add(new Studentas
                        {
                            Id = reader.GetInt32("Id"),
                            Vardas = reader.GetString("Vardas"),
                            Pavarde = reader.GetString("Pavarde"),
                            GrupeId = reader.GetInt32("GrupeId")
                        });
                    }
                }
            }

            return list;
        }

        // Gauti studentus pagal grupę (naudojama dėstytojo lange)
        public List<Studentas> GetByGrupeId(int grupeId)
        {
            var list = new List<Studentas>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"
SELECT Id, Vardas, Pavarde, GrupeId
FROM studentai
WHERE GrupeId = @grupeId";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // Parametras – saugus filtravimas pagal grupę
                    cmd.Parameters.AddWithValue("@grupeId", grupeId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Skaitom studentus priklausančius grupei
                        while (reader.Read())
                        {
                            list.Add(new Studentas
                            {
                                Id = reader.GetInt32("Id"),
                                Vardas = reader.GetString("Vardas"),
                                Pavarde = reader.GetString("Pavarde"),
                                GrupeId = reader.GetInt32("GrupeId")
                            });
                        }
                    }
                }
            }

            return list;
        }

        // Pridėti naują studentą
        public void Add(Studentas studentas)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"
INSERT INTO studentai (Vardas, Pavarde, GrupeId)
VALUES (@vardas, @pavarde, @grupeId);";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", studentas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", studentas.Pavarde);
                    cmd.Parameters.AddWithValue("@grupeId", studentas.GrupeId);

                    cmd.ExecuteNonQuery(); // vykdome INSERT
                }
            }
        }

        // Atnaujinti studentą duomenis pagal ID
        public void Update(Studentas studentas)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"
UPDATE studentai
SET Vardas = @vardas,
    Pavarde = @pavarde,
    GrupeId = @grupeId
WHERE Id = @id;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", studentas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", studentas.Pavarde);
                    cmd.Parameters.AddWithValue("@grupeId", studentas.GrupeId);
                    cmd.Parameters.AddWithValue("@id", studentas.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ištrinti studentą pagal ID
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "DELETE FROM studentai WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
