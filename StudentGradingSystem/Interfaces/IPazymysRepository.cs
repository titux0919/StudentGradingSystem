using System.Collections.Generic;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    // Interfeisas pažymių duomenų prieigai
    public interface IPazymysRepository
    {
        //grąažina konkretaus studento pažymius
        List<Pazymys> GetByStudentId(int studentId);
        
        // prideda naują pažymį
        void Add(Pazymys pazymys);
        
        // atnaujina esamą pažymį
        void Update(Pazymys pazymys);
        // ištrina pažymį pagal ID
        void Delete(int id);
    }
}
