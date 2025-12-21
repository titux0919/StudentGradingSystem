namespace StudentGradingSystem.Models
{
    public class Naudotojas
    {
        public int Id { get; set; }

        public string PrisijungimoVardas { get; set; } = string.Empty;
        public string Vardas { get; set; } = string.Empty;
        public string Pavarde { get; set; } = string.Empty;

        public string Slaptazodis { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public int? GrupeId { get; set; }

        // POLIMORFIZMAS – bazinis elgesys
        public virtual string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde}";
        }
    }
}
