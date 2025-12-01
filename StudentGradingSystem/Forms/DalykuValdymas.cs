using System;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;

namespace StudentGradingSystem.Forms
{
    public partial class DalykuValdymasForm : Form
    {
        private readonly DalykasRepository _dalykasRepository = new DalykasRepository();

        public DalykuValdymasForm()
        {
            InitializeComponent();
            UzkrautiDalykus();
        }

        private void UzkrautiDalykus()
        {
            var dalykai = _dalykasRepository.GetAll();
            dgvDalykai.DataSource = dalykai;

            // Šiek tiek sutvarkom stulpeles
            if (dgvDalykai.Columns["Id"] != null)
            {
                dgvDalykai.Columns["Id"].HeaderText = "Id";
                dgvDalykai.Columns["Id"].Width = 60;
            }

            if (dgvDalykai.Columns["Pavadinimas"] != null)
            {
                dgvDalykai.Columns["Pavadinimas"].HeaderText = "Pavadinimas";
                dgvDalykai.Columns["Pavadinimas"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void dgvDalykai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDalykai.CurrentRow == null)
                return;

            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            txtPavadinimas.Text = dalykas.Pavadinimas;
        }

        private void btnPrideti_Click(object sender, EventArgs e)
        {
            string pav = txtPavadinimas.Text.Trim();

            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įvesk dalyko pavadinimą.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var naujas = new Dalykas
            {
                Pavadinimas = pav
            };

            try
            {
                _dalykasRepository.Add(naujas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko pridėti dalyko.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtPavadinimas.Clear();
            UzkrautiDalykus();
        }

        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            if (dgvDalykai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink dalyką iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            string pav = txtPavadinimas.Text.Trim();
            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įvesk dalyko pavadinimą.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dalykas.Pavadinimas = pav;

            try
            {
                _dalykasRepository.Update(dalykas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko atnaujinti dalyko.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiDalykus();
        }

        private void btnTrinti_Click(object sender, EventArgs e)
        {
            if (dgvDalykai.CurrentRow == null)
            {
                MessageBox.Show("Pasirink dalyką iš sąrašo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dalykas = dgvDalykai.CurrentRow.DataBoundItem as Dalykas;
            if (dalykas == null)
                return;

            var ats = MessageBox.Show(
                "Ar tikrai ištrinti dalyką?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ats != DialogResult.Yes)
                return;

            try
            {
                _dalykasRepository.Delete(dalykas.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti dalyko.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtPavadinimas.Clear();
            UzkrautiDalykus();
        }

        private void btnUzdaryti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
