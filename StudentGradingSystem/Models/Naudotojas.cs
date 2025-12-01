namespace StudentGradingSystem.Models
{
    public class Naudotojas
    {
        public int Id { get; set; }

        // prisijungimo vardas (username)
        public string PrisijungimoVardas { get; set; } = string.Empty;

        // tikras vardas / pavardė
        public string Vardas { get; set; } = string.Empty;
        public string Pavarde { get; set; } = string.Empty;

        public string Slaptazodis { get; set; } = string.Empty;

        // "Administratorius", "Destytojas", "Studentas"
        public string Role { get; set; } = string.Empty;

        // tik studentams – jų grupė, gali būti NULL
        public int? GrupeId { get; set; }
    }
}
