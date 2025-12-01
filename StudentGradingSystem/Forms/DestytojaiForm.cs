using System;
using System.Windows.Forms;
using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;

namespace StudentGradingSystem.Forms
{
    public partial class DestytojaiForm : Form
    {
        private readonly DestytojasRepository _destytojasRepository = new DestytojasRepository();
        private Naudotojas? _pasirinktasDestytojas;

        public DestytojaiForm()
        {
            InitializeComponent();
        }

        // ====== Užkrovimas ======
        private void DestytojaiForm_Load(object sender, EventArgs e)
        {
            UzkrautiDestytojus();
        }

        private void UzkrautiDestytojus()
        {
            var sarasas = _destytojasRepository.GetAll();
            dgvDestytojai.DataSource = sarasas;

            if (dgvDestytojai.Columns["PrisijungimoVardas"] != null)
                dgvDestytojai.Columns["PrisijungimoVardas"].Visible = false;
            if (dgvDestytojai.Columns["Slaptazodis"] != null)
                dgvDestytojai.Columns["Slaptazodis"].Visible = false;
            if (dgvDestytojai.Columns["Role"] != null)
                dgvDestytojai.Columns["Role"].Visible = false;
        }

        // ====== Pasirinkta eilutė lentelėje ======
        private void dgvDestytojai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDestytojai.CurrentRow == null)
                return;

            var destytojas = dgvDestytojai.CurrentRow.DataBoundItem as Naudotojas;
            if (destytojas == null)
                return;

            _pasirinktasDestytojas = destytojas;

            txtVardas.Text = destytojas.Vardas;
            txtPavarde.Text = destytojas.Pavarde;
        }

        // ====== PRIDĖTI ======
        private void btnPrideti_Click(object sender, EventArgs e)
        {
            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();

            if (string.IsNullOrWhiteSpace(vardas) ||
                string.IsNullOrWhiteSpace(pavarde))
            {
                MessageBox.Show("Įvesk ir vardą, ir pavardę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // labai paprastas prisijungimo vardas
            var login = (vardas + "." + pavarde).ToLower();

            var naujasDestytojas = new Naudotojas
            {
                PrisijungimoVardas = login,
                Vardas = vardas,
                Pavarde = pavarde,
                Slaptazodis = pavarde.ToLower(),
                Role = "Destytojas"
            };

            try
            {
                _destytojasRepository.Add(naujasDestytojas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko pridėti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtVardas.Clear();
            txtPavarde.Clear();

            UzkrautiDestytojus();

            MessageBox.Show("Dėstytojas sėkmingai pridėtas.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ====== REDAGUOTI ======
        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            if (_pasirinktasDestytojas == null)
            {
                MessageBox.Show("Pasirink dėstytoją iš sąrašo.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();

            if (string.IsNullOrWhiteSpace(vardas) ||
                string.IsNullOrWhiteSpace(pavarde))
            {
                MessageBox.Show("Įvesk ir vardą, ir pavardę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _pasirinktasDestytojas.Vardas = vardas;
            _pasirinktasDestytojas.Pavarde = pavarde;

            try
            {
                _destytojasRepository.Update(_pasirinktasDestytojas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko atnaujinti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiDestytojus();

            MessageBox.Show("Dėstytojas atnaujintas.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ====== TRINTI ======
        private void btnTrinti_Click(object sender, EventArgs e)
        {
            if (_pasirinktasDestytojas == null)
            {
                MessageBox.Show("Pasirink dėstytoją iš sąrašo.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Ar tikrai nori ištrinti: {_pasirinktasDestytojas.Vardas} {_pasirinktasDestytojas.Pavarde}?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _destytojasRepository.Delete(_pasirinktasDestytojas.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _pasirinktasDestytojas = null;
            txtVardas.Clear();
            txtPavarde.Clear();

            UzkrautiDestytojus();

            MessageBox.Show("Dėstytojas ištrintas.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ====== UŽDARYTI ======
        private void btnUzdaryti_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
