using System.Collections.Generic;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    public interface IDalykasRepository
    {
        List<Dalykas> GetAll();
        Dalykas GetById(int id);  // ⭐ ŠITAS TRŪKO
        void Add(Dalykas dalykas);
        void Update(Dalykas dalykas);
        void Delete(int id);
    }
}
