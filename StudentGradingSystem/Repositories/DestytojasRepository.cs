using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using System.Collections.Generic;

namespace StudentGradingSystem.Repositories
{
    // Repozitorija dėstytojų duomenų prieigai
    public class DestytojasRepository
    {
        // Gauti visus dėstytojus
        public List<Naudotojas> GetAll()
        {
            var list = new List<Naudotojas>();

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                // Užklausą ribojame tik dėstytojais
                string sql = @"SELECT Id, PrisijungimoVardas, Slaptazodis, Vardas, Pavarde, Role
                               FROM naudotojai
                               WHERE Role = 'Destytojas'";

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Skaityti rezultatus ir paverčiam į objektus
                    while (reader.Read())
                    {
                        list.Add(new Naudotojas
                        {
                            Id = reader.GetInt32("Id"),
                            PrisijungimoVardas = reader.GetString("PrisijungimoVardas"),
                            Slaptazodis = reader.GetString("Slaptazodis"),
                            Vardas = reader.GetString("Vardas"),
                            Pavarde = reader.GetString("Pavarde"),
                            Role = reader.GetString("Role")
                        });
                    }
                }
            }

            return list;
        }

        // Pridėti naują dėstytoją
        public void Add(Naudotojas destytojas)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                // Prisijungimo vardą generuojame automatiškai (pvz.: jonas.jonaitis)
                string login = $"{destytojas.Vardas}.{destytojas.Pavarde}".ToLower();

                string sql = @"
INSERT INTO naudotojai
(PrisijungimoVardas, Slaptazodis, Vardas, Pavarde, Role)
VALUES (@login, @pass, @vardas, @pavarde, @role);";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // Nustatome parametrus
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", destytojas.Slaptazodis);
                    cmd.Parameters.AddWithValue("@vardas", destytojas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", destytojas.Pavarde);
                    cmd.Parameters.AddWithValue("@role", "Destytojas");

                    cmd.ExecuteNonQuery(); // Vykdyti įterpimą (INSERT)
                }
            }
        }

        // Atnaujinti esamą dėstytoją (vardą ir pavardę)
        public void Update(Naudotojas destytojas)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                // Atnaujiname tik dėstytojus (pap. ROLE filtras)
                string sql = @"
UPDATE naudotojai
SET Vardas = @vardas,
    Pavarde = @pavarde
WHERE Id = @id AND Role = 'Destytojas';";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vardas", destytojas.Vardas);
                    cmd.Parameters.AddWithValue("@pavarde", destytojas.Pavarde);
                    cmd.Parameters.AddWithValue("@id", destytojas.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Ištrinti dėstytoją pagal ID
        public void Delete(int id)
        {
            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();
               
                // triname tik dėstytojus
                string sql = "DELETE FROM naudotojai WHERE Id = @id AND Role = 'Destytojas';";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
