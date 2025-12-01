using StudentGradingSystem.Models;
using StudentGradingSystem.Repositories;
using System;
using System.Windows.Forms;
using StudentGradingSystem.Repositories;


namespace StudentGradingSystem.Forms
{
    public partial class AdminForm : Form
    {
        private readonly Naudotojas _naudotojas;
        private readonly GrupeRepository _grupeRepository = new GrupeRepository();

        public AdminForm(Naudotojas naudotojas)
        {
            InitializeComponent();
            _naudotojas = naudotojas;

            // Parodome prisijungusį vartotoją
            lblUser.Text = $"Prisijungęs: {naudotojas.Vardas} {naudotojas.Pavarde} ({naudotojas.Role})";
        }

        private void btnAtsijungti_Click(object sender, EventArgs e)
        {
            // Uždarome langą ir grįžtame į LoginForm
            this.Close();
        }

        // PRIDEDU DU TUŠČIUS METODUS

        private void label1_Click(object sender, EventArgs e)
        {
            // Nieko nedarau – kad tik dizaineris nesinervuotų
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Jei ateity nenaudosiu, galėsiu išjungti šitą eventą per Designer
        }

        private void btnRodytiGrupes_Click(object sender, EventArgs e)
        {
            using (var form = new GrupesForm())
            {
                form.ShowDialog();
            }
        }

        private void btnDestytojai_Click(object sender, EventArgs e)
        {
            using (var f = new DestytojaiForm())
            {
                f.ShowDialog(this);   // modal langas, kaip GrupesForm
            }
        }

        private void btnStudentai_Click(object sender, EventArgs e)
        {
            using (var f = new StudentaiForm())
            {
                f.ShowDialog();
            }
        }

        private void btnDalykai_Click(object sender, EventArgs e)
        {
            using (var form = new DalykuValdymasForm())
            {
                form.ShowDialog();
            }
        }
    }
}
