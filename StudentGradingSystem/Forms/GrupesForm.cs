using System;
using System.Windows.Forms;
using StudentGradingSystem.Repositories;
using StudentGradingSystem.Models;

namespace StudentGradingSystem.Forms
{
    public partial class GrupesForm : Form
    {
        // Repozitorija darbui su lentele "grupes"
        private readonly GrupeRepository _grupeRepository = new GrupeRepository();

        // Čia saugosim dabar pasirinktą eilutę (grupę)
        private Grupe? _pasirinktaGrupe;

        public GrupesForm()
        {
            InitializeComponent();
        }

        // Formos užkrovimo įvykis
        private void GrupesForm_Load(object sender, EventArgs e)
        {
            UžkrautiGrupes();
        }

        // Pagalbinis metodas – užkrauna grupes į DataGridView
        private void UžkrautiGrupes()
        {
            var grupes = _grupeRepository.GetAll();
            dgvGrupes.DataSource = grupes;

            // Po perkrovimo nuimame pasirinkimą ir išvalom laukelį
            _pasirinktaGrupe = null;
            dgvGrupes.ClearSelection();
            txtNaujaGrupe.Clear();
        }

        private void btnUzdaryti_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUzdaryti_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // nieko nedarom – tik kad dizaineris nepyktų
        }

        // Mygtukas "Pridėti" – nauja grupė
        private void btnPrideti_Click(object sender, EventArgs e)
        {
            string pav = txtNaujaGrupe.Text.Trim();

            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įveskite grupės pavadinimą!");
                return;
            }

            _grupeRepository.Add(new Grupe { Pavadinimas = pav });

            // Perkraunam sąrašą
            UžkrautiGrupes();
        }

        // Mygtukas "Redaguoti" – pakeičiam esamos grupės pavadinimą
        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            if (_pasirinktaGrupe == null)
            {
                MessageBox.Show("Pasirink grupę iš sąrašo, kurią nori redaguoti.");
                return;
            }

            string pav = txtNaujaGrupe.Text.Trim();

            if (string.IsNullOrWhiteSpace(pav))
            {
                MessageBox.Show("Įvesk naują grupės pavadinimą.");
                return;
            }

            // Atnaujinam objektą ir siunčiam į DB
            _pasirinktaGrupe.Pavadinimas = pav;
            _grupeRepository.Update(_pasirinktaGrupe);

            // Perkraunam lentelę
            UžkrautiGrupes();
        }

        // Kai pasikeičia pasirinkta eilutė DataGridView
        private void dgvGrupes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGrupes.CurrentRow == null)
                return;

            // DataGridView yra pririštas prie List<Grupe>,
            // todėl eilutės DataBoundItem yra Grupe objektas
            var grupe = dgvGrupes.CurrentRow.DataBoundItem as Grupe;
            if (grupe == null)
                return;

            _pasirinktaGrupe = grupe;
            txtNaujaGrupe.Text = grupe.Pavadinimas;
        }

        private void dgvGrupes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // šiuo metu nenaudojam
        }

        private void btnIstrinti_Click(object sender, EventArgs e)
        {
            if (_pasirinktaGrupe == null)
            {
                MessageBox.Show("Pasirink grupę iš sąrašo, kurią nori ištrinti.");
                return;
            }

            var dialog = MessageBox.Show(
                $"Ar tikrai nori ištrinti grupę '{_pasirinktaGrupe.Pavadinimas}'?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (dialog == DialogResult.Yes)
            {
                _grupeRepository.Delete(_pasirinktaGrupe.Id);
                UžkrautiGrupes();
            }
        }
    }
}
