using System.Collections.Generic;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    public interface IPazymysRepository
    {
        List<Pazymys> GetByStudentId(int studentId);
        void Add(Pazymys pazymys);
        void Update(Pazymys pazymys);
        void Delete(int id);
    }
}
