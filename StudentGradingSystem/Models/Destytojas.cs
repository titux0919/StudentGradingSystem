namespace StudentGradingSystem.Models
{
    public class Destytojas : Naudotojas
    {
        public int DalykoId { get; set; }

        // POLIMORFIZMAS
        public override string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde} (dėstytojas)";
        }

        // Kad UI niekur nepasikeistų, jei kada nors dėstytoją dėtum į ListBox/ComboBox
        public override string ToString()
        {
            return $"{Vardas} {Pavarde}";
        }
    }
}
