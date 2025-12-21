using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using StudentGradingSystem.Interfaces;

namespace StudentGradingSystem.Repositories
{
    // Repozitorija dalykų duomenų prieigai
    public class DalykasRepository : IDalykasRepository
    {
        // Gauti visus dalykus
        public List<Dalykas> GetAll()
        {
            var list = new List<Dalykas>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"SELECT Id, Pavadinimas FROM dalykai";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Skaitome visas eiles iš DB
                    while (reader.Read())
                    {
                        list.Add(new Dalykas
                        {
                            Id = reader.GetInt32("Id"),
                            Pavadinimas = reader.GetString("Pavadinimas")
                        });
                    }
                }
            }

            return list;
        }

        // Grąžina vieną dalyką pagal ID (jeigu neranda - grąžina null)
        public Dalykas GetById(int id)
        {
            Dalykas dalykas = null;

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"SELECT Id, Pavadinimas FROM dalykai WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // perduodam ID saugiai per parametrą
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // jeigu rado, sukuriam objektą
                        if (reader.Read())
                        {
                            dalykas = new Dalykas
                            {
                                Id = reader.GetInt32("Id"),
                                Pavadinimas = reader.GetString("Pavadinimas")
                            };
                        }
                    }
                }
            }

            return dalykas;
        }

        // Prideda naują dalyką
        public void Add(Dalykas dalykas)
        {
            // Apsauga nuo null reikšmės
            if (dalykas == null)
                throw new ArgumentNullException(nameof(dalykas));

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO dalykai (Pavadinimas) VALUES (@pav)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pav", dalykas.Pavadinimas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Atnaujina dalyko pavadinimą pagal ID
        public void Update(Dalykas dalykas)
        {
            if (dalykas == null)
                throw new ArgumentNullException(nameof(dalykas));

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"UPDATE dalykai 
                               SET Pavadinimas = @pav 
                               WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pav", dalykas.Pavadinimas);
                    cmd.Parameters.AddWithValue("@id", dalykas.Id);

                    int affected = cmd.ExecuteNonQuery();

                    // Jei nieko neatnaujino – reiškia ID nerastas (naudinga debug'ui)
                    if (affected == 0)
                        throw new Exception("Dalykas nerastas (nepavyko atnaujinti, nes nėra tokio Id).");
                }
            }
        }

        // Ištrina dalyką pagal ID
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"DELETE FROM dalykai WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int affected = cmd.ExecuteNonQuery();

                    // Jei nieko neištrynė – reiškia ID nerastas
                    if (affected == 0)
                        throw new Exception("Dalykas nerastas (nepavyko ištrinti, nes nėra tokio Id).");
                }
            }
        }
    }
}
