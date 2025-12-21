namespace StudentGradingSystem.Models
{
    // Dėstytojo klasė, paveldinti iš Naudotojo klasės
    public class Destytojas : Naudotojas
    {
        // Dėstytojo unikalus ID
        public int DalykoId { get; set; }

        // Dėstytojo rodomas tekstas su rolės informacija
        public override string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde} (dėstytojas)";
        }

        // Tekstas, kuris bus rodomas UI sąrašuose
        public override string ToString()
        {
            return $"{Vardas} {Pavarde}";
        }
    }
}
