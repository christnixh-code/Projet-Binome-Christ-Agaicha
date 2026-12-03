using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace BiblioGest
{
    public partial class FrmCategories : Form
    {
        private int idCategorie = 0;

        public FrmCategories()
        {
            InitializeComponent();
            AfficherCategories();
        }

        // Afficher les catégories
        private void AfficherCategories()
        {
            try
            {
                using (SqlConnection con = Connexion.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Categories", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCategories.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur d'affichage : " + ex.Message);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                if (row.IsNewRow || row.Cells["IdCategorie"].Value is null)
                {
                    return;
                }

                idCategorie = Convert.ToInt32(row.Cells["IdCategorie"].Value);
                txtNomCategorie.Text = row.Cells["NomCategorie"].Value?.ToString() ?? string.Empty;
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (idCategorie == 0)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.");
                return;
            }

            string nomCategorie = txtNomCategorie.Text.Trim();
            if (string.IsNullOrEmpty(nomCategorie))
            {
                MessageBox.Show("Veuillez saisir le nouveau nom.");
                return;
            }

            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();

                const string query = "UPDATE Categories SET NomCategorie = @nom WHERE IdCategorie = @id";
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = nomCategorie;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idCategorie;

                if (cmd.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("La catégorie sélectionnée n'existe plus.");
                    ViderFormulaire();
                    AfficherCategories();
                    return;
                }

                MessageBox.Show("Catégorie modifiée avec succès !");
                ViderFormulaire();
                AfficherCategories();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idCategorie == 0)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette catégorie ?",
                "Confirmer la suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();

                const string query = "DELETE FROM Categories WHERE IdCategorie = @id";
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idCategorie;

                if (cmd.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("La catégorie sélectionnée n'existe plus.");
                }
                else
                {
                    MessageBox.Show("Catégorie supprimée avec succès !");
                }

                ViderFormulaire();
                AfficherCategories();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
            }
        }

        // Ajouter une catégorie
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (txtNomCategorie.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez saisir le nom de la catégorie.");
                return;
            }

            try
            {
                using (SqlConnection con = Connexion.GetConnection())
                {
                    con.Open();

                    const string query = "INSERT INTO Categories (NomCategorie) VALUES (@nom)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = txtNomCategorie.Text.Trim();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Catégorie ajoutée avec succès !");
                ViderFormulaire();
                AfficherCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message);
            }
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            ViderFormulaire();
        }

        private void ViderFormulaire()
        {
            idCategorie = 0;
            txtNomCategorie.Clear();
            dgvCategories.ClearSelection();
        }
    }
}