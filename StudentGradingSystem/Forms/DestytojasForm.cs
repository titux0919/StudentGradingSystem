using System;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;

namespace StudentGradingSystem.Forms
{
    public partial class DestytojasForm : Form
    {
        private readonly Naudotojas _prisijungesDestytojas;

        // Repozitorijos
        private readonly GrupeRepository _grupeRepository = new GrupeRepository();
        private readonly StudentasRepository _studentasRepository = new StudentasRepository();
        private readonly PazymysRepository _pazymysRepository = new PazymysRepository();
        private readonly DalykasRepository _dalykasRepository = new DalykasRepository();

        public DestytojasForm(Naudotojas naudotojas)
        {
            InitializeComponent();
            _prisijungesDestytojas = naudotojas;
        }

        // ===== FORMOS UŽKROVIMAS =====
        private void DestytojasForm_Load(object sender, EventArgs e)
        {
            // rodome prisijungusį dėstytoją
            lblUser.Text = $"Prisijungęs: {_prisijungesDestytojas.Vardas} {_prisijungesDestytojas.Pavarde}";

            UzkrautiGrupes();               // grupių sąrašas
            UzkrautiStudentusPagalGrupe();  // pirmos grupės studentai
            UzkrautiPazymiusStudentui();    // ir jų pažymiai
            UzkrautiDalykus();              // dalykų sąrašas pažymių įvedimui
        }

        // =====================================================
        // ================   GRUPĖS   ==========================
        // =====================================================
        private void UzkrautiGrupes()
        {
            var grupes = _grupeRepository.GetAll();

            if (grupes.Count == 0)
            {
                MessageBox.Show("Duomenų bazėje nėra grupių.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            cmbGrupe.DataSource = grupes;
            cmbGrupe.DisplayMember = "Pavadinimas";
            cmbGrupe.ValueMember = "Id";
        }

        // STUDENTAI PAGAL PASIRINKTĄ GRUPĘ
        private void UzkrautiStudentusPagalGrupe()
        {
            var grupe = cmbGrupe.SelectedItem as Grupe;
            if (grupe == null)
                return;

            int grupeId = grupe.Id;

            var studentai = _studentasRepository.GetByGrupeId(grupeId);
            dgvStudentai.DataSource = studentai;

            if (dgvStudentai.Columns["GrupeId"] != null)
                dgvStudentai.Columns["GrupeId"].Visible = false;
        }

        private void cmbGrupe_SelectedIndexChanged(object sender, EventArgs e)
        {
            UzkrautiStudentusPagalGrupe();
            UzkrautiPazymiusStudentui();
        }

        // =====================================================
        // ================   DALYKAI   =========================
        // =====================================================
        private void UzkrautiDalykus()
        {
            var dalykai = _dalykasRepository.GetAll();

            cmbDalykas.DataSource = dalykai;
            cmbDalykas.DisplayMember = "Pavadinimas";
            cmbDalykas.ValueMember = "Id";
        }

        // =====================================================
        // ================   PAŽYMIAI   ========================
        // =====================================================
        private void UzkrautiPazymiusStudentui()
        {
            if (dgvStudentai.CurrentRow == null)
                return;

            var studentas = dgvStudentai.CurrentRow.DataBoundItem as Studentas;
            if (studentas == null)
                return;

            var pazymiai = _pazymysRepository.GetByStudentId(studentas.Id);
            dgvPazymiai.DataSource = pazymiai;

            if (dgvPazymiai.Columns["StudentasId"] != null)
                dgvPazymiai.Columns["StudentasId"].Visible = false;
        }

        private void dgvStudentai_SelectionChanged(object sender, EventArgs e)
        {
            UzkrautiPazymiusStudentui();
        }

        // ---- Pridėti pažymį ----
        private void btnPridetiPazymi_Click(object sender, EventArgs e)
        {
            if (dgvStudentai.CurrentRow == null)
            {
                MessageBox.Show("Pirmiausia pasirink studentą.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var studentas = dgvStudentai.CurrentRow.DataBoundItem as Studentas;
            if (studentas == null)
                return;

            if (cmbDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink dalyką.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dalykasId = Convert.ToInt32(cmbDalykas.SelectedValue);
            int reiksme = (int)nudPazymys.Value;

            var pazymys = new Pazymys
            {
                StudentasId = studentas.Id,
                DalykasId = dalykasId,
                PazymysReiksme = reiksme
            };

            _pazymysRepository.Add(pazymys);
            UzkrautiPazymiusStudentui();
        }

        // ---- Redaguoti pažymį ----
        private void btnRedaguotiPazymi_Click(object sender, EventArgs e)
        {
            if (dgvPazymiai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink pažymį iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pasirinktas = dgvPazymiai.CurrentRow.DataBoundItem as Pazymys;
            if (pasirinktas == null)
                return;

            if (cmbDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink dalyką.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            pasirinktas.DalykasId = Convert.ToInt32(cmbDalykas.SelectedValue);
            pasirinktas.PazymysReiksme = (int)nudPazymys.Value;

            _pazymysRepository.Update(pasirinktas);
            UzkrautiPazymiusStudentui();
        }

        // ---- Trinti pažymį ----
        private void btnTrintiPazymi_Click(object sender, EventArgs e)
        {
            if (dgvPazymiai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink pažymį iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pasirinktas = dgvPazymiai.CurrentRow.DataBoundItem as Pazymys;
            if (pasirinktas == null)
                return;

            var ats = MessageBox.Show("Ar tikrai trinti pažymį?",
                                      "Patvirtinimas",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Question);

            if (ats != DialogResult.Yes)
                return;

            _pazymysRepository.Delete(pasirinktas.Id);
            UzkrautiPazymiusStudentui();
        }

        // ===== ATSIJUNGIMAS =====
        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
