using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using StudentGradingSystem.Interfaces;

namespace StudentGradingSystem.Repositories
{
    // Repozitorija pažymių duomenų prieigai
    public class PazymysRepository : IPazymysRepository
    {
        // Gauti visus pažymius pagal studentą
        public List<Pazymys> GetByStudentId(int studentasId)
        {
            var list = new List<Pazymys>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                // Pazymys stulpelį pervadinam į PazymysReiksme, kad atitiktų modelį
                string sql = @"
SELECT Id, StudentasId, DalykasId, Pazymys AS PazymysReiksme
FROM pazymiai
WHERE StudentasId = @studId;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // Parametras – saugus filtravimas pagal studentą
                    cmd.Parameters.AddWithValue("@studId", studentasId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Skaitom visus pažymius ir kuriam objektus
                        while (reader.Read())
                        {
                            list.Add(new Pazymys
                            {
                                Id = reader.GetInt32("Id"),
                                StudentasId = reader.GetInt32("StudentasId"),
                                DalykasId = reader.GetInt32("DalykasId"),
                                PazymysReiksme = reader.GetInt32("PazymysReiksme")
                            });
                        }
                    }
                }
            }

            return list;
        }

        // Prideda naują pažymį
        public void Add(Pazymys pazymys)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"
INSERT INTO pazymiai (StudentasId, DalykasId, Pazymys)
VALUES (@studId, @dalykasId, @pazymys);";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@studId", pazymys.StudentasId);
                    cmd.Parameters.AddWithValue("@dalykasId", pazymys.DalykasId);
                    cmd.Parameters.AddWithValue("@pazymys", pazymys.PazymysReiksme);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Atnaujinti esamą pažymį pagal ID
        public void Update(Pazymys pazymys)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"
UPDATE pazymiai
SET StudentasId = @studId,
    DalykasId   = @dalykasId,
    Pazymys     = @pazymys
WHERE Id = @id;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@studId", pazymys.StudentasId);
                    cmd.Parameters.AddWithValue("@dalykasId", pazymys.DalykasId);
                    cmd.Parameters.AddWithValue("@pazymys", pazymys.PazymysReiksme);
                    cmd.Parameters.AddWithValue("@id", pazymys.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ištrinti pažymį pagal ID
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = "DELETE FROM pazymiai WHERE Id = @id;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
