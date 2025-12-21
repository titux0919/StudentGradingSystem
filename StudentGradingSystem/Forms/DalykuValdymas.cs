using System;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using StudentGradingSystem.Interfaces;

namespace StudentGradingSystem.Forms
{
    public partial class DalykuValdymasForm : Form
    {
        // Naudojam interfeisą – forma nepririšta prie konkrečios DB realizacijos
        private readonly IDalykasRepository _dalykasRepository;

        // Kad SelectionChanged nesuveiktų, kai valomas pasirinkimas
        private bool _suppressSelectionChanged = false;

        public DalykuValdymasForm()
        {
            InitializeComponent();

            // Sukuriam konkrečią repository realizaciją, kurią naudos forma
            _dalykasRepository = new DalykasRepository();

            // Kai DataGridView užpildytas duomenimis
            dgvDalykai.DataBindingComplete += dgvDalykai_DataBindingComplete;

            // Kai forma parodyta vartotojui
            this.Shown += DalykuValdymasForm_Shown;

            // Užkraunam duomenis iš DB
            UzkrautiDalykus();
        }

        private void DalykuValdymasForm_Shown(object sender, EventArgs e)
        {
            // Atidarius formą – išvalom bet kokį automatinį pasirinkimą
            ResetSelectionAndInput();
        }

        private void dgvDalykai_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Nuimam automatinį pirmos eilutės pažymėjimą
            ResetSelectionAndInput();
        }

        private void ResetSelectionAndInput()
        {
            try
            {
                _suppressSelectionChanged = true;

                dgvDalykai.ClearSelection();   // Nuimam pažymėjimą
                dgvDalykai.CurrentCell = null; // Pašalinam aktyvią celę
                txtPavadinimas.Clear();        // Išvalom lauką
            }
            finally
            {
                _suppressSelectionChanged = false;
            }
        }

        private void UzkrautiDalykus()
        {
            // Gaunam visus dalykus iš DB
            dgvDalykai.DataSource = _dalykasRepository.GetAll();

            // Stulpelių pavadinimai ir plotis
            if (dgvDalykai.Columns["Id"] != null)
            {
                dgvDalykai.Columns["Id"].HeaderText = "Id";
                dgvDalykai.Columns["Id"].Width = 60;
            }

            if (dgvDalykai.Columns["Pavadinimas"] != null)
            {
                dgvDalykai.Columns["Pavadinimas"].HeaderText = "Pavadinimas";
                dgvDalykai.Columns["Pavadinimas"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
            }

            ResetSelectionAndInput();
        }

        private void dgvDalykai_SelectionChanged(object sender, EventArgs e)
        {
            // Apsauga nuo automatinio pasirinkimo
            if (_suppressSelectionChanged)
                return;

            // Jei niekas nepasirinkta – nieko nedarome
            if (dgvDalykai.CurrentRow == null || dgvDalykai.CurrentCell == null)
                return;

            // Paimame pasirinktą dalyką iš lentelės
            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            // Parodome pasirinkto dalyko pavadinimą redagavimui
            txtPavadinimas.Text = dalykas.Pavadinimas;
        }

        private void btnPrideti_Click(object sender, EventArgs e)
        {
            string pav = txtPavadinimas.Text.Trim();

            // Neleidžiam tuščio pavadinimo
            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įvesk dalyko pavadinimą.");
                return;
            }

            // Sukuriam naują dalyką
            var naujas = new Dalykas { Pavadinimas = pav };

            try
            {
                // Išsaugom naują dalyką DB
                _dalykasRepository.Add(naujas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko pridėti.\n" + ex.Message);
                return;
            }

            // Atnaujiname lentelę ir išvalom laukus
            UzkrautiDalykus();
            ResetSelectionAndInput();
        }

        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            // Negalima redaguoti be pasirinkimo
            if (dgvDalykai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink dalyką.");
                return;
            }
            // Paimam pasirinktą dalyką iš lentelės
            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            string pav = txtPavadinimas.Text.Trim();
            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įvesk pavadinimą.");
                return;
            }
            // Atnaujinam dalyko pavadinimą
            dalykas.Pavadinimas = pav;

            try
            {
                // Išsaugom pakeitimus DB
                _dalykasRepository.Update(dalykas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko atnaujinti.\n" + ex.Message);
                return;
            }

            UzkrautiDalykus();
        }

        private void btnTrinti_Click(object sender, EventArgs e)
        {
            // Negalima trinti be pasirinkimo
            if (dgvDalykai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink dalyką.");
                return;
            }

            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            // Patvirtinam trynimą
            if (MessageBox.Show("Ar tikrai trinti?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                // Ištriname dalyką iš DB
                _dalykasRepository.Delete(dalykas.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti.\n" + ex.Message);
                return;
            }

            UzkrautiDalykus();
            ResetSelectionAndInput();
        }

        private void btnUzdaryti_Click(object sender, EventArgs e)
        {
            // Uždaro formą
            this.Close();
        }
    }
}
