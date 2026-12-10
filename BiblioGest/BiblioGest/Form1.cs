
using System;
using System.Windows.Forms;

namespace BiblioGest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            try
            {
                Connexion.InitialiserSchema();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'initialiser les tables : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            VerifierConnexion();
        }

        private void btnAdherents_Click(object sender, EventArgs e)
        {
            using FrmAdherents formAdherents = new FrmAdherents();
            formAdherents.ShowDialog(this);
        }

        private void btnEmprunts_Click(object sender, EventArgs e)
        {
            using FrmEmprunts formEmprunts = new FrmEmprunts();
            formEmprunts.ShowDialog(this);
        }

        private void VerifierConnexion()
        {
            if (Connexion.TesterConnexion(out string message))
            {
                MessageBox.Show(
                    message,
                    "Connexion réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    message,
                    "Erreur de connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            using FrmCategories formCategories = new FrmCategories();
            formCategories.ShowDialog(this);
        }

        private void btnLivres_Click(object sender, EventArgs e)
        {
            using FrmLivres formLivres = new FrmLivres();
            formLivres.ShowDialog(this);
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblStatLivres_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblNombreLivres_Click(object sender, EventArgs e)
        {

        }
    }
}
