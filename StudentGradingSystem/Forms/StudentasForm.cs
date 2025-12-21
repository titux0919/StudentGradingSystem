using StudentGradingSystem.Interfaces;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using System;
using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    public partial class StudentasForm : Form
    {
        // Repozitorijos
        private readonly Naudotojas _naudotojas;
        private readonly IPazymysRepository _pazymysRepository = new PazymysRepository();
        private readonly IDalykasRepository _dalykasRepository = new DalykasRepository();

        // Konstruktorius, kuriam perduodamas prisijungęs studentas
        public StudentasForm(Naudotojas naudotojas)
        {
            InitializeComponent(); // inicijuojam komponentus
            _naudotojas = naudotojas; // saugo prijungusį studentą

            lblUser.Text = $"Prisijungęs studentas: {naudotojas.Vardas} {naudotojas.Pavarde}";
        }

        // Formos užkrovimo įvykis
        private void StudentasForm_Load(object sender, EventArgs e)
        {
            UzkrautiPazymius();
        }

        // Užkrauna pažymius į DataGridView
        private void UzkrautiPazymius()
        {
            // 1. Gaunam pažymius pagal studento ID
            var pazymiai = _pazymysRepository.GetByStudentId(_naudotojas.Id);

            // 2. Įdedam į lentelę
            dgvPazymiai.DataSource = pazymiai;

            // 3. Paslepiam StudentasId stulpelį, nes studentui jis nereikalingas
            if (dgvPazymiai.Columns["StudentasId"] != null)
                dgvPazymiai.Columns["StudentasId"].Visible = false; 
        }

        // Mygtukas "Atsijungti" – uždaro formą
        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
