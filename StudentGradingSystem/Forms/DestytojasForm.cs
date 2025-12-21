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

            // pradiniai duomenys formoje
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

            // jei nėra grupių – informuojam dėstytoją
            if (grupes.Count == 0)
            {
                MessageBox.Show("Duomenų bazėje nėra grupių.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            // užkraunam grupes į ComboBox
            cmbGrupe.DataSource = grupes;
            
            // rodomas tekstas vartotojui (grupės pavadinimas)
            cmbGrupe.DisplayMember = "Pavadinimas";
            // vidinė reikšmė (grupės ID)
            cmbGrupe.ValueMember = "Id";
        }

        // STUDENTAI PAGAL PASIRINKTĄ GRUPĘ
        private void UzkrautiStudentusPagalGrupe()
        {
            // paimame pasirinktą grupę iš ComboBox
            var grupe = cmbGrupe.SelectedItem as Grupe;
            if (grupe == null)
                return;

            // išsaugome pasirinktos grupės ID
            int grupeId = grupe.Id;

            // gauname studentus pagal grupės ID
            var studentai = _studentasRepository.GetByGrupeId(grupeId);
            
            // užkrauname į DataGridView
            dgvStudentai.DataSource = studentai;

            // paslepiame GrupeId stulpelį
            if (dgvStudentai.Columns["GrupeId"] != null)
                dgvStudentai.Columns["GrupeId"].Visible = false;
        }

        // pasikeitus grupei - atstatom studentus ir jų pažymius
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
            // gauname visus dalykus iš duomenų bazės
            var dalykai = _dalykasRepository.GetAll();
            
            // užpildome ComboBox dalykų sąrašu
            cmbDalykas.DataSource = dalykai;
            
            // rodome pavadinimą
            cmbDalykas.DisplayMember = "Pavadinimas";
            
            // vidinė reikšmė - ID
            cmbDalykas.ValueMember = "Id";
        }

        // =====================================================
        // ================   PAŽYMIAI   ========================
        // =====================================================
        private void UzkrautiPazymiusStudentui()
        {
            // patikriname, ar yra pasirinktas studentas
            if (dgvStudentai.CurrentRow == null)
                return;

            // paimame pasirinkto studento objektą iš lentelės
            var studentas = dgvStudentai.CurrentRow.DataBoundItem as Studentas;
            if (studentas == null)
                return;

            // gauname pažymius iš duomenų bazės pagal studento ID
            var pazymiai = _pazymysRepository.GetByStudentId(studentas.Id);
            dgvPazymiai.DataSource = pazymiai;

            // paslepiame StudentasId stulpelį
            if (dgvPazymiai.Columns["StudentasId"] != null)
                dgvPazymiai.Columns["StudentasId"].Visible = false;
        }

        // pasikeitus pasirinktam studentui - užkraunam jo pažymius
        private void dgvStudentai_SelectionChanged(object sender, EventArgs e)
        {
            UzkrautiPazymiusStudentui();
        }

        // ---- Pridėti pažymį ----
        private void btnPridetiPazymi_Click(object sender, EventArgs e)
        {
            // patikriname, ar yra pasirinktas studentas
            if (dgvStudentai.CurrentRow == null)
            {
                MessageBox.Show("Pirmiausia pasirink studentą.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // paimame pasirinkto studento objektą iš lentelės
            var studentas = dgvStudentai.CurrentRow.DataBoundItem as Studentas;
            if (studentas == null)
                return;

            // patikriname, ar yra pasirinktas dalykas
            if (cmbDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink dalyką.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // pasiimame pasirinktą dalyko ID ir pažymio reikšmę
            int dalykasId = Convert.ToInt32(cmbDalykas.SelectedValue);
            int reiksme = (int)nudPazymys.Value;

            // sukuriame naują pažymio objektą
            var pazymys = new Pazymys
            {
                StudentasId = studentas.Id,
                DalykasId = dalykasId,
                PazymysReiksme = reiksme
            };

            // išsaugome duomenų bazėje
            _pazymysRepository.Add(pazymys);
            UzkrautiPazymiusStudentui();
        }

        // ---- Redaguoti pažymį ----
        private void btnRedaguotiPazymi_Click(object sender, EventArgs e)
        {
            // patikriname, ar yra pasirinktas pažymys
            if (dgvPazymiai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink pažymį iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // paimame pasirinkto pažymio objektą iš lentelės
            var pasirinktas = dgvPazymiai.CurrentRow.DataBoundItem as Pazymys;
            if (pasirinktas == null)
                return;

            // patikriname, ar yra pasirinktas dalykas
            if (cmbDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink dalyką.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // pakeičime dalyko ID ir pažymio reikšmę
            pasirinktas.DalykasId = Convert.ToInt32(cmbDalykas.SelectedValue);
            pasirinktas.PazymysReiksme = (int)nudPazymys.Value;

            // atnaujiname duomenų bazėje
            _pazymysRepository.Update(pasirinktas);
            UzkrautiPazymiusStudentui();
        }

        // ---- Trinti pažymį ----
        private void btnTrintiPazymi_Click(object sender, EventArgs e)
        {
            // patikriname, ar yra pasirinktas pažymys
            if (dgvPazymiai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink pažymį iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pasirinktas = dgvPazymiai.CurrentRow.DataBoundItem as Pazymys;
            if (pasirinktas == null)
                return;

            // patvirtinimas
            var ats = MessageBox.Show("Ar tikrai trinti pažymį?",
                                      "Patvirtinimas",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Question);

            if (ats != DialogResult.Yes)
                return;

            // triname iš duomenų bazės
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
