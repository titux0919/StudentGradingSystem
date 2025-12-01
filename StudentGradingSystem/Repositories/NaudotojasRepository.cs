using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using StudentGradingSystem.Interfaces;


namespace StudentGradingSystem.Repositories
{
    public class NaudotojasRepository : INaudotojasRepository
    {
        private readonly string _connectionString = Database.ConnectionString;

        // ---- LOGIN ----
        public Naudotojas? GetByNameAndPassword(string prisijungimoVardas, string slaptazodis)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"
SELECT Id, PrisijungimoVardas, Vardas, Pavarde, Slaptazodis, Role, GrupeId
FROM naudotojai
WHERE PrisijungimoVardas = @name AND Slaptazodis = @pass
LIMIT 1;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", prisijungimoVardas);
                    cmd.Parameters.AddWithValue("@pass", slaptazodis);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new Naudotojas
                        {
                            Id = reader.GetInt32("Id"),
                            PrisijungimoVardas = reader.GetString("PrisijungimoVardas"),
                            Vardas = reader.GetString("Vardas"),
                            Pavarde = reader.GetString("Pavarde"),
                            Slaptazodis = reader.GetString("Slaptazodis"),
                            Role = reader.GetString("Role"),
                            GrupeId = reader.IsDBNull(reader.GetOrdinal("GrupeId"))
                                ? (int?)null
                                : reader.GetInt32("GrupeId")
                        };
                    }
                }
            }
        }

        // ---- GET ALL (jei reikės) ----
        public List<Naudotojas> GetAll()
        {
            var list = new List<Naudotojas>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"
SELECT Id, PrisijungimoVardas, Vardas, Pavarde, Slaptazodis, Role, GrupeId
FROM naudotojai;";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Naudotojas
                        {
                            Id = reader.GetInt32("Id"),
                            PrisijungimoVardas = reader.GetString("PrisijungimoVardas"),
                            Vardas = reader.GetString("Vardas"),
                            Pavarde = reader.GetString("Pavarde"),
                            Slaptazodis = reader.GetString("Slaptazodis"),
                            Role = reader.GetString("Role"),
                            GrupeId = reader.IsDBNull(reader.GetOrdinal("GrupeId"))
                                ? (int?)null
                                : reader.GetInt32("GrupeId")
                        });
                    }
                }
            }

            return list;
        }

        // ---- ADD ----
        public void Add(Naudotojas naudotojas)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"
INSERT INTO naudotojai
(PrisijungimoVardas, Vardas, Pavarde, Slaptazodis, Role, GrupeId)
VALUES (@login, @vardas, @pavarde, @pass, @role, @grupeId);";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", naudotojas.PrisijungimoVardas);
                    cmd.Parameters.AddWithValue("@vardas", naudotojas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", naudotojas.Pavarde);
                    cmd.Parameters.AddWithValue("@pass", naudotojas.Slaptazodis);
                    cmd.Parameters.AddWithValue("@role", naudotojas.Role);

                    if (naudotojas.GrupeId.HasValue)
                        cmd.Parameters.AddWithValue("@grupeId", naudotojas.GrupeId.Value);
                    else
                        cmd.Parameters.AddWithValue("@grupeId", DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ---- UPDATE (jei reikėtų) ----
        public void Update(Naudotojas naudotojas)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"
UPDATE naudotojai
SET PrisijungimoVardas = @login,
    Vardas = @vardas,
    Pavarde = @pavarde,
    Slaptazodis = @pass,
    Role = @role,
    GrupeId = @grupeId
WHERE Id = @id;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", naudotojas.Id);
                    cmd.Parameters.AddWithValue("@login", naudotojas.PrisijungimoVardas);
                    cmd.Parameters.AddWithValue("@vardas", naudotojas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", naudotojas.Pavarde);
                    cmd.Parameters.AddWithValue("@pass", naudotojas.Slaptazodis);
                    cmd.Parameters.AddWithValue("@role", naudotojas.Role);

                    if (naudotojas.GrupeId.HasValue)
                        cmd.Parameters.AddWithValue("@grupeId", naudotojas.GrupeId.Value);
                    else
                        cmd.Parameters.AddWithValue("@grupeId", DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ---- DELETE PAGAL ID ----
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"DELETE FROM naudotojai WHERE Id = @id;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ---- DELETE STUDENT USER (kai trinam studentą) ----
        public void DeleteStudentUser(string vardas, string pavarde, int grupeId)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                const string sql = @"
DELETE FROM naudotojai
WHERE Role = 'Studentas'
  AND Vardas = @vardas
  AND Pavarde = @pavarde
  AND GrupeId = @grupeId;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", vardas);
                    cmd.Parameters.AddWithValue("@pavarde", pavarde);
                    cmd.Parameters.AddWithValue("@grupeId", grupeId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
