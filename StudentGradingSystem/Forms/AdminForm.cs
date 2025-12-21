using StudentGradingSystem.Models;
using System.Windows.Forms;


namespace StudentGradingSystem.Forms
{
    public partial class AdminForm : Form
    {
        private readonly Naudotojas _naudotojas;
        public AdminForm(Naudotojas naudotojas)
        {
            InitializeComponent();
            _naudotojas = naudotojas;

            // Parodome prisijungusį vartotoją
            lblUser.Text = $"Prisijungęs: {_naudotojas.Vardas} {_naudotojas.Pavarde} ({_naudotojas.Role})";
        }

        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            // Uždarome langą ir grįžtame į LoginForm
            this.Close();
        }

        private void btnRodytiGrupes_Click(object sender, EventArgs e)
        {
            using (var form = new GrupesForm())
            {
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
