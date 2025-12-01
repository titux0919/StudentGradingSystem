using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentGradingSystem.Models;
using StudentGradingSystem.Interfaces;

namespace StudentGradingSystem.Repositories
{
    public class DalykasRepository : IDalykasRepository
    {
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

        // ⭐ ŠITĄ METODĄ PRIDEDAM – DĖL JO IR PYKSTA
        public Dalykas GetById(int id)
        {
            Dalykas dalykas = null;

            using (var conn = new MySqlConnection(Database.ConnectionString))
            {
                conn.Open();

                string sql = @"SELECT Id, Pavadinimas FROM dalykai WHERE Id = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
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

        // Jeigu turi šituos metodus – palik savo versijas,
        // jei neturi – gali kol kas dėti NotImplementedException (ar parašyti normaliai)
        public void Add(Dalykas dalykas)
        {
            throw new NotImplementedException();
        }

        public void Update(Dalykas dalykas)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
