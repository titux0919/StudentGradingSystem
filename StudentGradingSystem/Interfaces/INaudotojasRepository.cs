using StudentGradingSystem.Models;

namespace StudentGradingSystem.Interfaces
{
    // Interfeisas naudotojų duomenų prieigai
    public interface INaudotojasRepository
    {
        // Naudojamas prisijungimui (LoginForm)
        Naudotojas GetByNameAndPassword(string vardas, string slaptazodis);

        // Prideda naują naudotoją (DestytojaiForm)
        void Add(Naudotojas naudotojas);
    }
}
