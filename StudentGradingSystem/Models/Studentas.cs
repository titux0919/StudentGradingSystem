using System;

namespace StudentGradingSystem.Models
{
    // Studentas klasė, paveldinti iš Naudotojas
    public class Studentas : Naudotojas
    {
        // vidinis grupės ID laukas (paslėptas)
        private int _grupeId;

        // studento grupė
        public int GrupeId
        {
            get => _grupeId;
            set
            {
                // Saugus variantas: neleižiama 0 ar neigiamų reikšmių
                if (value <= 0)
                    throw new ArgumentException("GrupeId turi būti > 0");

                _grupeId = value;
            }
        }

        // pakeistas rodomas tekstas studentui
        public override string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde} (studentas, grupė {GrupeId})";
        }

        // Tekstas, kuris bus rodomas UI sąrašuose
        public override string ToString()
        {
            return $"{Vardas} {Pavarde}";
            // arba jei nori rodyti ir rolę/grupę:
            // return GetRodymoTekstas();
        }
    }
}
