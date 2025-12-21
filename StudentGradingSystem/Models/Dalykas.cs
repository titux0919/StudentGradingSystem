namespace StudentGradingSystem.Models
{
    // Modelis, atitinkantis "dalykai" lentelę duomenų bazėje
    public class Dalykas
    {
        // Unikalus dalyko identifikatorius
        public int Id { get; set; }
        // Dalyko pavadinimas
        public string Pavadinimas { get; set; } = string.Empty;
    }
}
