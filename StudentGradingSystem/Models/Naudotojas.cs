namespace StudentGradingSystem.Models
{
    // Naudotojo klasė
    public class Naudotojas
    {
        // Unikalus naudotojo ID
        public int Id { get; set; }

        // Naudotojo prisijungimo duomenys
        public string PrisijungimoVardas { get; set; } = string.Empty;
        public string Vardas { get; set; } = string.Empty;
        public string Pavarde { get; set; } = string.Empty;

        public string Slaptazodis { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public int? GrupeId { get; set; }

        // VIRTUALUS METODAS, KURĮ GALIMA PERVADINTI PAVELDINTOSE KLASĖSE
        public virtual string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde}";
        }
    }
}
