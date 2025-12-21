using System;

namespace StudentGradingSystem.Models
{
    public class Studentas : Naudotojas
    {
        private int _grupeId; // enkapsuliacija (paslėptas laukas)

        public int GrupeId
        {
            get => _grupeId;
            set
            {
                // Saugus variantas: neleisim 0 ar neigiamų
                if (value <= 0)
                    throw new ArgumentException("GrupeId turi būti > 0");

                _grupeId = value;
            }
        }

        // POLIMORFIZMAS (override bazinės klasės virtual metodo)
        public override string GetRodymoTekstas()
        {
            return $"{Vardas} {Pavarde} (studentas, grupė {GrupeId})";
        }

        // Kad NIEKUR UI nepasikeistų, jei anksčiau naudojai ToString()
        public override string ToString()
        {
            return $"{Vardas} {Pavarde}";
            // arba jei nori rodyti ir rolę/grupę:
            // return GetRodymoTekstas();
        }
    }
}
