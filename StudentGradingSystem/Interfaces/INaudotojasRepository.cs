using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    public interface INaudotojasRepository
    {
        // Būtent toks metodas, kokį naudoja LoginForm
        Naudotojas GetByNameAndPassword(string vardas, string slaptazodis);

        // Jei tavo NaudotojasRepository turi Add – paliekam, jei ne, gali ištrinti
        void Add(Naudotojas naudotojas);
    }
}
