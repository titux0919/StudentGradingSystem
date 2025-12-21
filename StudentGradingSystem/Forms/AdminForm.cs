using StudentGradingSystem.Models;
using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    // Pagrindinis admino meniu langas
    // Partial class, nes dalis kodo sugeneruota dizainerio
    public partial class AdminForm : Form
    {
        // Saugo prisijungusį vartotoją visam laikui
        // readonly, nes nekeičiamas po prisijungimo
        private readonly Naudotojas _naudotojas;

        // "naudotojas" ateina iš LoginForm
        // "Naudotojas" ateina iš Models 
        public AdminForm(Naudotojas naudotojas) // konstruktorius
        {
            InitializeComponent();
            // saugo prijungusį vartotoją 
            _naudotojas = naudotojas;

            // Parodomas prisijungęs vartotojas
            lblUser.Text = $"Prisijungęs: {_naudotojas.Vardas} {_naudotojas.Pavarde} ({_naudotojas.Role})";
        }

        // Atsijungimo mygtukas
        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            // Uždaromas langas ir grįžimas į LoginForm
            this.Close();
        }

        private void btnRodytiGrupes_Click(object sender, EventArgs e)
        {
            using (var form = new GrupesForm())
            {
                // this nurodo, kad AdminForm yra tėvinis langas GrupesForm
                form.ShowDialog(this);
            }
        }

        private void btnDestytojai_Click(object sender, EventArgs e)
        {
            using (var form = new DestytojaiForm())
            {
                form.ShowDialog(this);   // modal langas, kaip GrupesForm
            }
        }

        private void btnStudentai_Click(object sender, EventArgs e)
        {
            using (var form = new StudentaiForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnDalykai_Click(object sender, EventArgs e)
        {
            using (var form = new DalykuValdymasForm())
            {
                form.ShowDialog(this);
            }
        }
    }
}
