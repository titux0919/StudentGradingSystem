using StudentGradingSystem.Interfaces;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using System;
using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    public partial class StudentasForm : Form
    {
        private readonly Naudotojas _naudotojas;
        private readonly IPazymysRepository _pazymysRepository = new PazymysRepository();
        private readonly IDalykasRepository _dalykasRepository = new DalykasRepository();

        public StudentasForm(Naudotojas naudotojas)
        {
            InitializeComponent();
            _naudotojas = naudotojas;

            lblUser.Text = $"Prisijungęs studentas: {naudotojas.Vardas} {naudotojas.Pavarde}";
        }

        private void StudentasForm_Load(object sender, EventArgs e)
        {
            UzkrautiPazymius();
        }

        private void UzkrautiPazymius()
        {
            // 1. Gaunam pažymius pagal studento ID
            var pazymiai = _pazymysRepository.GetByStudentId(_naudotojas.Id);

            // 2. Įdedam į lentelę
            dgvPazymiai.DataSource = pazymiai;

            // 3. Paslepiam StudentasId stulpelį, nes studentui jis nereikalingas
            if (dgvPazymiai.Columns["StudentasId"] != null)
                dgvPazymiai.Columns["StudentasId"].Visible = false;

            // Paslepiame DalykasId, o vietoje jo rodome pavadinimą (jei norėsi – galiu padaryti automatiškai)
        }

        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
