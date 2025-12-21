using System;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using StudentGradingSystem.Forms;
using StudentGradingSystem.Interfaces;

namespace StudentGradingSystem
{
    public partial class LoginForm : Form
    {
        // prisijungimo tikrinimas per repository
        private readonly INaudotojasRepository _naudotojasRepository = new NaudotojasRepository();

        public LoginForm()
        {
            InitializeComponent(); // inicijuojam komponentus
        }

        // Mygtuko "Prisijungti" įvykis
        private void btnPrisijungti_Click_1(object sender, EventArgs e)
        {
            // nuskaityti įvestus duomenis (be tarpų)
            string ivestasVardas = txtVardas.Text.Trim();
            string ivestasSlaptazodis = txtSlaptazodis.Text.Trim();

            // tikriname, ar įvesti abu laukai
            if (string.IsNullOrWhiteSpace(ivestasVardas) ||
                string.IsNullOrWhiteSpace(ivestasSlaptazodis))
            {
                MessageBox.Show("Įvesk ir vardą, ir slaptažodį.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bandome rasti naudotoją duomenų bazėje
            Naudotojas? naudotojas = null;

            try
            {
                // tikriname prisijungimo duomenis per repository
                naudotojas = _naudotojasRepository.GetByNameAndPassword(ivestasVardas, ivestasSlaptazodis);
            }
            catch (Exception ex)
            {
                // Klaidos pranešimas, jei nepavyksta prisijungti prie DB
                MessageBox.Show("Nepavyko prisijungti prie duomenų bazės.\n" + ex.Message,
                    "DB klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Jei naudotojas nerastas
            if (naudotojas == null)
            {
                MessageBox.Show("Neteisingi prisijungimo duomenys.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Pasirenkame formą pagal rolę
            Form kitaForma = null;

            switch (naudotojas.Role)
            {
                case "Administratorius":
                    kitaForma = new AdminForm(naudotojas);
                    break;
                case "Destytojas":
                    kitaForma = new DestytojasForm(naudotojas);
                    break;
                case "Studentas":
                    kitaForma = new StudentasForm(naudotojas);
                    break;
                default:
                    // Neatpažinta rolė
                    MessageBox.Show("Nežinoma naudotojo rolė: " + naudotojas.Role,
                        "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Rodome atitinkamą langą
            this.Hide();
            kitaForma.ShowDialog();
            this.Show();
        }
    }
}
