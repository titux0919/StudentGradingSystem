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

        // šiuo metu pasirinktas dėstytojas (redagavimui/trinimui)
        public DestytojaiForm()
        {
            InitializeComponent();
        }

        // ====== Užkrovimas ======
        private void DestytojaiForm_Load(object sender, EventArgs e)
        {
            UzkrautiDestytojus();
            IsvalytiIvedimaIrPasirinkima(); // atsidarius: tušti laukai + niekas nepažymėta
        }
        
        // ====== Užkrauna dėstytojus į lentelę ======
        private void UzkrautiDestytojus()
        {
            // Gaunam visus dėstytojus iš DB
            var sarasas = _destytojasRepository.GetAll();
            dgvDestytojai.DataSource = sarasas;

            // Paslepiam nereikalingus stulpelius
            if (dgvDestytojai.Columns["PrisijungimoVardas"] != null)
                dgvDestytojai.Columns["PrisijungimoVardas"].Visible = false;
            if (dgvDestytojai.Columns["Slaptazodis"] != null)
                dgvDestytojai.Columns["Slaptazodis"].Visible = false;
            if (dgvDestytojai.Columns["Role"] != null)
                dgvDestytojai.Columns["Role"].Visible = false;

            // Paleidus formą niekas nebūtų pažymėta / nuimam automat. eilutės pažymėjimą
            BeginInvoke(new Action(() =>
            {
                dgvDestytojai.ClearSelection();
                dgvDestytojai.CurrentCell = null;
            }));
        }

        // Išvalo įvedimo laukus ir nuima pasirinkimą lentelėje
        private void IsvalytiIvedimaIrPasirinkima()
        {
            // nebėra pasirinkto dėstytojo
            _pasirinktasDestytojas = null;

            // išvalom įvedimo laukus
            txtVardas.Clear();
            txtPavarde.Clear();

            // nuimam lentelės pasirinkimą
            BeginInvoke(new Action(() =>
            {
                dgvDestytojai.ClearSelection();
                dgvDestytojai.CurrentCell = null;
            }));
        }

        // ====== Pasirinkta eilutė lentelėje ======
        private void dgvDestytojai_SelectionChanged(object sender, EventArgs e)
        {
            // Jei niekas realiai nepasirinkta – nepildom laukų
            if (dgvDestytojai.SelectedRows.Count == 0 || dgvDestytojai.CurrentRow == null)
                return;

            // paimame pasirinkto dėstytojo objektą iš lentelės
            var destytojas = dgvDestytojai.CurrentRow.DataBoundItem as Naudotojas;
            if (destytojas == null)
                return;

            // išsaugom pasirinktą dėstytoją
            _pasirinktasDestytojas = destytojas;

            // užpildom įvedimo laukus dėstytojo duomenimis
            txtVardas.Text = destytojas.Vardas;
            txtPavarde.Text = destytojas.Pavarde;
        }

        // ====== PRIDĖTI ======
        private void btnPrideti_Click(object sender, EventArgs e)
        {
            //Trim() pašalina nereikalingus tarpus iš vartotojo įvesties
            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();

            // Tikrinam, ar įvesti abu laukai (vardas ir pavardė)
            if (string.IsNullOrWhiteSpace(vardas) || string.IsNullOrWhiteSpace(pavarde))
            {
                MessageBox.Show("Įvesk ir vardą, ir pavardę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sugeneruojam prisijungimo duomenis
            var login = (vardas + "." + pavarde).ToLower();
            var slaptazodis = pavarde.ToLower();

            // Sukuriam naują dėstytojo objektą
            var naujasDestytojas = new Naudotojas
            {
                PrisijungimoVardas = login,
                Vardas = vardas,
                Pavarde = pavarde,
                Slaptazodis = slaptazodis,
                Role = "Destytojas"
            };

            try
            {
                // Išsaugom naują dėstytoją duomenų bazėje
                _destytojasRepository.Add(naujasDestytojas);
            }
            catch (Exception ex)
            {
                // Jei nepavyko pridėti, parodom klaidos pranešimą
                MessageBox.Show("Nepavyko pridėti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Atnaujinam dėstytojų sąrašą lentelėje
            UzkrautiDestytojus();
            IsvalytiIvedimaIrPasirinkima(); // po pridėjimo paliekam tuščia

            // Parodome sėkmės pranešimą su prisijungimo duomenimis
            MessageBox.Show(
                $"Dėstytojas sėkmingai pridėtas.\n\n" +
                $"Prisijungimo vardas: {login}\n" +
                $"Slaptažodis: {slaptazodis}",
                "Info",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ====== REDAGUOTI ======
        private void btnRedaguoti_Click(object sender, EventArgs e)
        {
            // jei niekas nepasirinkta - redagavimas negalimas
            if (_pasirinktasDestytojas == null)
            {
                MessageBox.Show("Pasirink dėstytoją iš sąrašo.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string vardas = txtVardas.Text.Trim();
            string pavarde = txtPavarde.Text.Trim();

            // tikrinam, ar įvesti abu laukai 
            if (string.IsNullOrWhiteSpace(vardas) || string.IsNullOrWhiteSpace(pavarde))
            {
                MessageBox.Show("Įvesk ir vardą, ir pavardę.",
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // atnaujinam pasirinkto dėstytojo duomenis
            _pasirinktasDestytojas.Vardas = vardas;
            _pasirinktasDestytojas.Pavarde = pavarde;

            try
            {
                // siunčiam atnaujintą dėstytoją į DB
                _destytojasRepository.Update(_pasirinktasDestytojas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko atnaujinti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiDestytojus();
            IsvalytiIvedimaIrPasirinkima(); // po atnaujinimo paliekam tuščia

            MessageBox.Show("Dėstytojas atnaujintas.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ====== TRINTI ======
        private void btnTrinti_Click(object sender, EventArgs e)
        {
            // jei niekas nepasirinkta - trynimas negalimas
            if (_pasirinktasDestytojas == null)
            {
                MessageBox.Show("Pasirink dėstytoją iš sąrašo.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // paprašom patvirtinimo
            var result = MessageBox.Show(
                $"Ar tikrai nori ištrinti: {_pasirinktasDestytojas.Vardas} {_pasirinktasDestytojas.Pavarde}?",
                "Patvirtinimas",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                // trinam dėstytoją iš DB
                _destytojasRepository.Delete(_pasirinktasDestytojas.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti dėstytojo.\n" + ex.Message,
                    "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UzkrautiDestytojus();
            IsvalytiIvedimaIrPasirinkima(); // po ištrynimo paliekam tuščia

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
