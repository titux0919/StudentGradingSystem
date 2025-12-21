using System.Collections.Generic;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    //Interfeisas dalykų duomenų prieigai
    public interface IDalykasRepository
    {
        // grąžina visus dalykus
        List<Dalykas> GetAll();
        // grąžina dalyką pagal ID
        Dalykas GetById(int id);
        // prideda naują dalyką
        void Add(Dalykas dalykas);
        // atnaujina esamą dalyką
        void Update(Dalykas dalykas);
        // ištrina dalyką pagal ID
        void Delete(int id);
    }
}
