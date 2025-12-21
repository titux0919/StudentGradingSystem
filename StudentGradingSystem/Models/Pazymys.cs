namespace StudentGradingSystem.Models
{
    // Modelis pažymiui
    public class Pazymys
    {
        // Pažymio ID
        public int Id { get; set; }
        
        // Studentas, kuriam skirtas pažymys
        public int StudentasId { get; set; }
        
        // Dalykas, už kurį skirtas pažymys
        public int DalykasId { get; set; }
        
        // Pažymio reikšmė
        public int PazymysReiksme { get; set; }
    }
}
