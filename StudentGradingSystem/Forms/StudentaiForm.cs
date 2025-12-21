using System;
using System.Collections.Generic;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;

namespace StudentGradingSystem.Forms
{
    public partial class StudentaiForm : Form
    {
        // Repozitorijos darbui su lentelėmis
        private readonly StudentasRepository _studentasRepository = new StudentasRepository();
        private readonly GrupeRepository _grupeRepository = new GrupeRepository();
        private readonly NaudotojasRepository _naudotojasRepository = new NaudotojasRepository();

        // šiuo metu pasirinktas studentas (redagavimui/trinimui)
        private Studentas? _pasirinktasStudentas;
        // kad keičiant grupę iš kodo nešoktų SelectedIndexChanged
        private bool _vidinisGrupeKeitimas = false;

        public StudentaiForm()
        {
            InitializeComponent(); // inicijuojam komponentus
        }

        // ---- FORMOS UŽKROVIMAS ----
        private void StudentaiForm_Load(object sender, EventArgs e)
        {
            // užkraunam grupes
            UzkrautiGrupes();

            // pasirenkam pirmą grupę, jei yra
            if (cmbGrupe.Items.Count > 0)
                cmbGrupe.SelectedIndex = 0;

            // užkraunam studentus pagal pasirinktą grupę
            UzkrautiStudentus();
        }

        // ---- UŽKRAUTI GRUPES Į COMBOBOX ----
        private void UzkrautiGrupes()
        {
            var grupes = _grupeRepository.GetAll();

            cmbGrupe.DisplayMember = "Pavadinimas"; // rodomas tekstas
            cmbGrupe.ValueMember = "Id"; // vidinė reikšmė
            cmbGrupe.DataSource = grupes;
        }

        // ---- UŽKRAUTI STUDENTUS PAGAL PASIRINKTĄ GRUPĘ ----
        private void UzkrautiStudentus()
        {
            List<Studentas> studentai;

            // jei pasirinkta grupė - rodom tik tos grupės studentus
            var pasirinktaGrupe = cmbGrupe.SelectedItem as Grupe;
            if (pasirinktaGrupe != null)
            {
                studentai = _studentasRepository.GetByGrupeId(pasirinktaGrupe.Id);
            }
            else
            {
                studentai = _studentasRepository.GetAll();
            }

            // užkraunam į DataGridView
            dgvStudentai.DataSource = null;
            dgvStudentai.AutoGenerateColumns = true;
            dgvStudentai.DataSource = studentai;

            // pervadinam stulpelį GrupeId į Grupė
            if (dgvStudentai.Columns["GrupeId"] != null)
                dgvStudentai.Columns["GrupeId"].HeaderText = "Grupė";

            // išvalom pasirinkimą ir formos laukus
            dgvStudentai.ClearSelection();
            _pasirinktasStudentas = null;
            txtVardas.Clear();
            txtPavarde.Clear();
        }

        // Kai pakeičiama grupė ComboBox'e
        private void cmbGrupe_SelectedIndexChanged(object sender, EventArgs e)
        {
            // jei keitimas vyksta iš kodo, nieko nedarom
            if (_vidinisGrupeKeitimas)
                return;

            UzkrautiStudentus();
        }

        // Kai pasirenkama eilutė lentelėje
        private void dgvStudentai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudentai.CurrentRow == null || dgvStudentai.CurrentRow.Index < 0)
            {
                _pasirinktasStudentas = null;
                return;
            }
            
            // paimam pasirinkto studento objektą iš lentelės
            var studentas = dgvStudentai.CurrentRow.DataBoundItem as Studentas;
            if (studentas == null)
            {
                _pasirinktasStudentas = null;
                return;
            }

            _pasirinktasStudentas = studentas;
            
            // užpildom formos laukus
            txtVardas.Text = studentas.Vardas;
            txtPavarde.Text = studentas.Pavarde;

            // nustatom teisingą grupę combobox'e, bet neleidžiam vėl trigerrinti SelectedIndexChanged
            _vidinisGrupeKeitimas = true;
            try
            {
                foreach (var item in cmbGrupe.Items)
                {
                    if (item is Grupe gr && gr.Id == studentas.GrupeId)
                    {
                        cmbGrupe.SelectedItem = item;
                        break;
                    }
                }
            }
            finally
            {
                _vidinisGrupeKeitimas = false;
            }
        }

        // ---- PRIDĖTI NAUJĄ STUDENTĄ ----
        private void btnPrideti_Click(object sender, EventArgs e)
        {
            // nuskaitytome įvestus duomenis
            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();
            var grupe = cmbGrupe.SelectedItem as Grupe;

            // tikriname, ar įvesti duomenys
            if (string.IsNullOrWhiteSpace(vardas) ||
                string.IsNullOrWhiteSpace(pavarde) ||
                grupe == null)
            {
                MessageBox.Show("Įvesk vardą, pavardę ir pasirink grupę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1) ĮRAŠOM Į studentai
            var naujasStudentas = new Studentas
            {
                Vardas = vardas,
                Pavarde = pavarde,
                GrupeId = grupe.Id
            };
            
            // bandom pridėti į DB
            try
            {
                _studentasRepository.Add(naujasStudentas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko pridėti studento.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2) AUTOMATIŠKAI SUKURIAM NAUDOTOJĄ PRISIJUNGIMUI
            try
            {
                string prisijungimoVardas = SugeneruotiPrisijungimoVarda(vardas, pavarde);
                string defaultSlaptazodis = "student";

                var naujasNaudotojas = new Naudotojas
                {
                    PrisijungimoVardas = prisijungimoVardas,
                    Vardas = vardas,
                    Pavarde = pavarde,
                    Slaptazodis = defaultSlaptazodis,
                    Role = "Studentas",
                    GrupeId = grupe.Id
                };

                _naudotojasRepository.Add(naujasNaudotojas);

                // informuojam apie sėkmę ir prisijungimo duomenis
                MessageBox.Show(
                    $"Studentas pridėtas.\n\n" +
                    $"Prisijungimo duomenys:\n" +
                    $"Vartotojo vardas: {prisijungimoVardas}\n" +
                    $"Slaptažodis: {defaultSlaptazodis}",
                    "Informacija",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // jei nepavyko sukurti naudotojo, tik įspėjame
                MessageBox.Show("Studentas pridėtas, bet nepavyko sukurti naudotojo.\n" + ex.Message,
                    "Įspėjimas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            UzkrautiStudentus();
        }

        // paprastas login vardo generatorius: p.petraitis
        private string SugeneruotiPrisijungimoVarda(string vardas, string pavarde)
        {
            if (string.IsNullOrWhiteSpace(vardas) || string.IsNullOrWhiteSpace(pavarde))
                return "student";

            char inicialas = char.ToLower(vardas[0]);
            string pav = pavarde.ToLower().Replace(" ", "");
            return $"{inicialas}.{pav}";
        }

        // ---- REDAGUOTI PASIRINKTĄ STUDENTĄ ----
        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            // tikrinam, ar yra pasirinktas studentas
            if (_pasirinktasStudentas == null)
            {
                MessageBox.Show("Pasirink studentą iš sąrašo.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // nuskaitytome įvestus duomenis
            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();
            var grupe = cmbGrupe.SelectedItem as Grupe;

            // tikriname, ar įvesti duomenys
            if (string.IsNullOrWhiteSpace(vardas) ||
                string.IsNullOrWhiteSpace(pavarde) ||
                grupe == null)
            {
                MessageBox.Show("Įvesk vardą, pavardę ir pasirink grupę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // atnaujinam pasirinkto studento duomenis
            _pasirinktasStudentas.Vardas = vardas;
            _pasirinktasStudentas.Pavarde = pavarde;
            _pasirinktasStudentas.GrupeId = grupe.Id;

            // išsaugom pakeitimus DB
            try
            {
                _studentasRepository.Update(_pasirinktasStudentas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko atnaujinti studento.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiStudentus();
        }

        // ---- IŠTRINTI STUDENTĄ ----
        private void btnTrinti_Click(object sender, EventArgs e)
        {
            // tikrinam, ar yra pasirinktas studentas
            if (_pasirinktasStudentas == null)
            {
                MessageBox.Show("Pasirink studentą iš sąrašo.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // patvirtinimas prieš trynimą
            var ats = MessageBox.Show(
                $"Ar tikrai trinti studentą: {_pasirinktasStudentas.Vardas} {_pasirinktasStudentas.Pavarde}?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ats != DialogResult.Yes)
                return;

            try
            {
                // 1) trinam studentą
                _studentasRepository.Delete(_pasirinktasStudentas.Id);

                // 2) trinam jo naudotoją (Role = Studentas)
                _naudotojasRepository.DeleteStudentUser(
                    _pasirinktasStudentas.Vardas,
                    _pasirinktasStudentas.Pavarde,
                    _pasirinktasStudentas.GrupeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti studento arba naudotojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiStudentus();
        }

        // ---- UŽDARYTI LANGĄ ----
        private void btnUzdaryti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
