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
        // Repository darbui su MySQL lentele Naudotojai
        private readonly INaudotojasRepository _naudotojasRepository = new NaudotojasRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        // Mygtuko "Prisijungti" įvykis
        private void btnPrisijungti_Click_1(object sender, EventArgs e)
        {
            string ivestasVardas = txtVardas.Text.Trim();
            string ivestasSlaptazodis = txtSlaptazodis.Text.Trim();

            // Paprasta validacija
            if (string.IsNullOrWhiteSpace(ivestasVardas) ||
                string.IsNullOrWhiteSpace(ivestasSlaptazodis))
            {
                MessageBox.Show("Įvesk ir vardą, ir slaptažodį.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Naudotojas? naudotojas = null;

            try
            {
                // Klausiame duomenų bazės per repository
                naudotojas = _naudotojasRepository.GetByNameAndPassword(ivestasVardas, ivestasSlaptazodis);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko prisijungti prie duomenų bazės.\n" + ex.Message,
                    "DB klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                    MessageBox.Show("Nežinoma naudotojo rolė: " + naudotojas.Role,
                        "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Rodom atitinkamą langą
            this.Hide();
            kitaForma.ShowDialog();
            this.Show();
        }
    }
}
