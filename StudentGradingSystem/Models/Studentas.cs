namespace StudentGradingSystem.Models
{
    public class Studentas
    {
        public int Id { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
        public int GrupeId { get; set; }

        public override string ToString()
        {
            return $"{Vardas} {Pavarde}";
        }
    }
}
