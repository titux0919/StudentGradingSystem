using StudentGradingSystem.Interfaces;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using System;
using System.Linq; // <-- REIKALINGA paieškai
using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    public partial class StudentasForm : Form
    {
        // Repozitorijos
        private readonly Naudotojas _naudotojas;
        private readonly IPazymysRepository _pazymysRepository = new PazymysRepository();
        private readonly IDalykasRepository _dalykasRepository = new DalykasRepository();
        private readonly StudentasRepository _studentasRepository = new StudentasRepository(); // <-- PRIDĖTA

        // Konstruktorius, kuriam perduodamas prisijungęs studentas
        public StudentasForm(Naudotojas naudotojas)
        {
            InitializeComponent(); // inicijuojam komponentus
            _naudotojas = naudotojas; // saugom prisijungusį naudotoją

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
            // 1. Surandam studento įrašą studentų lentelėje
            var studentas = _studentasRepository.GetAll()
                .FirstOrDefault(s =>
                    s.Vardas == _naudotojas.Vardas &&
                    s.Pavarde == _naudotojas.Pavarde);

            // Jei studento neradom – nieko nerodom
            if (studentas == null)
                return;

            // 2. Gaunam pažymius pagal TIKRĄ studento ID (studentai.Id)
            var pazymiai = _pazymysRepository.GetByStudentId(studentas.Id);

            // 3. Įdedam į lentelę
            dgvPazymiai.DataSource = pazymiai;

            // 4. Paslepiam StudentasId stulpelį, nes studentui jis nereikalingas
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
