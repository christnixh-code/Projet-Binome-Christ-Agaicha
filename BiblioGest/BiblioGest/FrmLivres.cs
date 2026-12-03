using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BiblioGest
{
    public partial class FrmLivres : Form
    {
        private int idLivre;

        public FrmLivres()
        {
            InitializeComponent();
            ChargerCategories();
            ChargerLivres();
        }

        private void txtRecherche_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ChargerLivres();
            }
        }

        private void btnRechercher_Click(object? sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void cboFiltreCategorie_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void chkDisponibles_CheckedChanged(object? sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void ChargerCategories()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                using SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdCategorie, NomCategorie FROM Categories ORDER BY NomCategorie", con);
                var categories = new DataTable();
                da.Fill(categories);

                cboCategorie.DataSource = categories;
                cboCategorie.DisplayMember = "NomCategorie";
                cboCategorie.ValueMember = "IdCategorie";
                cboCategorie.SelectedIndex = -1;

                var filtres = categories.Clone();
                DataRow toutesCategories = filtres.NewRow();
                toutesCategories["IdCategorie"] = 0;
                toutesCategories["NomCategorie"] = "Toutes les catégories";
                filtres.Rows.InsertAt(toutesCategories, 0);
                foreach (DataRow categorie in categories.Rows)
                {
                    filtres.ImportRow(categorie);
                }

                cboFiltreCategorie.DataSource = filtres;
                cboFiltreCategorie.DisplayMember = "NomCategorie";
                cboFiltreCategorie.ValueMember = "IdCategorie";
                cboFiltreCategorie.SelectedValue = 0;

                if (categories.Rows.Count == 0)
                {
                    lblStatut.Text = "Aucune catégorie : créez-en une avant d'ajouter un livre.";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de charger les catégories : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerLivres()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();

                const string query = @"
                    SELECT l.IdLivre, l.IdCategorie, l.ISBN, l.Titre, l.Auteur,
                           c.NomCategorie AS Categorie, l.Annee,
                           l.NombreExemplaires, l.ExemplairesDisponibles
                    FROM Livres AS l
                    INNER JOIN Categories AS c ON c.IdCategorie = l.IdCategorie
                    WHERE (@recherche = N''
                           OR l.ISBN LIKE @motif
                           OR l.Titre LIKE @motif
                           OR l.Auteur LIKE @motif)
                      AND (@idCategorie = 0 OR l.IdCategorie = @idCategorie)
                      AND (@disponibles = 0 OR l.ExemplairesDisponibles > 0)";

                using SqlCommand cmd = new SqlCommand(query, con);
                string recherche = txtRecherche.Text.Trim();
                cmd.Parameters.Add("@recherche", SqlDbType.NVarChar, 200).Value = recherche;
                cmd.Parameters.Add("@motif", SqlDbType.NVarChar, 202).Value = "%" + recherche + "%";
                cmd.Parameters.Add("@idCategorie", SqlDbType.Int).Value = ObtenirIdFiltreCategorie();
                cmd.Parameters.Add("@disponibles", SqlDbType.Bit).Value = chkDisponibles.Checked;

                using SqlDataAdapter da = new SqlDataAdapter(cmd);
                var livres = new DataTable();
                da.Fill(livres);
                dgvLivres.DataSource = livres;
                ConfigurerColonnes();
                lblStatut.Text = cboCategorie.Items.Count == 0
                    ? "Aucune catégorie : créez-en une avant d'ajouter un livre."
                    : $"{livres.Rows.Count} livre(s) trouvé(s).";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors du chargement des livres : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatut.Text = "Le chargement des livres a échoué.";
            }
        }

        private int ObtenirIdFiltreCategorie()
        {
            if (cboFiltreCategorie.SelectedValue is null)
            {
                return 0;
            }

            return int.TryParse(cboFiltreCategorie.SelectedValue.ToString(), out int id) ? id : 0;
        }

        private void ConfigurerColonnes()
        {
            if (!dgvLivres.Columns.Contains("IdLivre") ||
                !dgvLivres.Columns.Contains("IdCategorie") ||
                !dgvLivres.Columns.Contains("ISBN") ||
                !dgvLivres.Columns.Contains("Titre") ||
                !dgvLivres.Columns.Contains("Auteur") ||
                !dgvLivres.Columns.Contains("Categorie") ||
                !dgvLivres.Columns.Contains("Annee") ||
                !dgvLivres.Columns.Contains("NombreExemplaires") ||
                !dgvLivres.Columns.Contains("ExemplairesDisponibles"))
            {
                return;
            }

            dgvLivres.Columns["IdLivre"]!.Visible = false;
            dgvLivres.Columns["IdCategorie"]!.Visible = false;
            dgvLivres.Columns["ISBN"]!.HeaderText = "ISBN";
            dgvLivres.Columns["Titre"]!.HeaderText = "Titre";
            dgvLivres.Columns["Auteur"]!.HeaderText = "Auteur";
            dgvLivres.Columns["Categorie"]!.HeaderText = "Catégorie";
            dgvLivres.Columns["Annee"]!.HeaderText = "Année";
            dgvLivres.Columns["NombreExemplaires"]!.HeaderText = "Exemplaires";
            dgvLivres.Columns["ExemplairesDisponibles"]!.HeaderText = "Disponibles";
        }

        private void dgvLivres_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLivres.Rows.Count)
            {
                return;
            }

            DataGridViewRow ligne = dgvLivres.Rows[e.RowIndex];
            idLivre = Convert.ToInt32(ligne.Cells["IdLivre"].Value);
            txtIsbn.Text = ligne.Cells["ISBN"].Value == DBNull.Value
                ? string.Empty
                : ligne.Cells["ISBN"].Value?.ToString() ?? string.Empty;
            txtTitre.Text = ligne.Cells["Titre"].Value?.ToString() ?? string.Empty;
            txtAuteur.Text = ligne.Cells["Auteur"].Value?.ToString() ?? string.Empty;
            cboCategorie.SelectedValue = Convert.ToInt32(ligne.Cells["IdCategorie"].Value);
            txtAnnee.Text = ligne.Cells["Annee"].Value == DBNull.Value
                ? string.Empty
                : ligne.Cells["Annee"].Value?.ToString() ?? string.Empty;
            nudExemplaires.Value = Convert.ToDecimal(ligne.Cells["NombreExemplaires"].Value);
            nudDisponibles.Value = Convert.ToDecimal(ligne.Cells["ExemplairesDisponibles"].Value);
        }

        private bool ValiderFiche(out int idCategorie, out int? annee)
        {
            idCategorie = 0;
            annee = null;

            if (string.IsNullOrWhiteSpace(txtTitre.Text) || string.IsNullOrWhiteSpace(txtAuteur.Text))
            {
                MessageBox.Show("Veuillez saisir le titre et l'auteur du livre.",
                    "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboCategorie.SelectedValue is null ||
                !int.TryParse(cboCategorie.SelectedValue.ToString(), out idCategorie))
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.",
                    "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtAnnee.Text))
            {
                if (!int.TryParse(txtAnnee.Text.Trim(), out int valeurAnnee) || valeurAnnee < 1 || valeurAnnee > 9999)
                {
                    MessageBox.Show("Saisissez une année valide ou laissez le champ vide.",
                        "Année invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                annee = valeurAnnee;
            }

            if (nudDisponibles.Value > nudExemplaires.Value)
            {
                MessageBox.Show("Le nombre de livres disponibles ne peut pas dépasser le nombre d'exemplaires.",
                    "Valeur invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAjouter_Click(object? sender, EventArgs e)
        {
            if (!ValiderFiche(out int idCategorie, out int? annee))
            {
                return;
            }

            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Livres
                        (ISBN, Titre, Auteur, IdCategorie, Annee, NombreExemplaires, ExemplairesDisponibles)
                    VALUES
                        (@isbn, @titre, @auteur, @idCategorie, @annee, @nombre, @disponibles)", con);
                AjouterParametresLivre(cmd, idCategorie, annee);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Livre ajouté avec succès.", "Livre ajouté",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderFiche();
                ChargerLivres();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du livre : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object? sender, EventArgs e)
        {
            if (idLivre == 0)
            {
                MessageBox.Show("Sélectionnez un livre dans le tableau avant de le modifier.",
                    "Aucun livre sélectionné", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValiderFiche(out int idCategorie, out int? annee))
            {
                return;
            }

            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlCommand cmd = new SqlCommand(@"
                    UPDATE Livres
                    SET ISBN = @isbn, Titre = @titre, Auteur = @auteur, IdCategorie = @idCategorie,
                        Annee = @annee, NombreExemplaires = @nombre, ExemplairesDisponibles = @disponibles
                    WHERE IdLivre = @idLivre", con);
                AjouterParametresLivre(cmd, idCategorie, annee);
                cmd.Parameters.Add("@idLivre", SqlDbType.Int).Value = idLivre;

                if (cmd.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Le livre sélectionné n'existe plus.",
                        "Livre introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Livre modifié avec succès.", "Livre modifié",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ViderFiche();
                ChargerLivres();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la modification du livre : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object? sender, EventArgs e)
        {
            if (idLivre == 0)
            {
                MessageBox.Show("Sélectionnez un livre dans le tableau avant de le supprimer.",
                    "Aucun livre sélectionné", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Voulez-vous vraiment supprimer ce livre ?", "Confirmer la suppression",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlCommand cmd = new SqlCommand("DELETE FROM Livres WHERE IdLivre = @idLivre", con);
                cmd.Parameters.Add("@idLivre", SqlDbType.Int).Value = idLivre;

                if (cmd.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Le livre sélectionné n'existe plus.",
                        "Livre introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Livre supprimé avec succès.", "Livre supprimé",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ViderFiche();
                ChargerLivres();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors de la suppression du livre : " + ex.Message,
                    "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjouterParametresLivre(SqlCommand cmd, int idCategorie, int? annee)
        {
            string isbn = txtIsbn.Text.Trim();
            cmd.Parameters.Add("@isbn", SqlDbType.NVarChar, 20).Value =
                string.IsNullOrEmpty(isbn) ? DBNull.Value : isbn;
            cmd.Parameters.Add("@titre", SqlDbType.NVarChar, 200).Value = txtTitre.Text.Trim();
            cmd.Parameters.Add("@auteur", SqlDbType.NVarChar, 150).Value = txtAuteur.Text.Trim();
            cmd.Parameters.Add("@idCategorie", SqlDbType.Int).Value = idCategorie;
            cmd.Parameters.Add("@annee", SqlDbType.Int).Value = annee.HasValue ? annee.Value : DBNull.Value;
            cmd.Parameters.Add("@nombre", SqlDbType.Int).Value = Decimal.ToInt32(nudExemplaires.Value);
            cmd.Parameters.Add("@disponibles", SqlDbType.Int).Value = Decimal.ToInt32(nudDisponibles.Value);
        }

        private void btnVider_Click(object? sender, EventArgs e)
        {
            ViderFiche();
        }

        private void ViderFiche()
        {
            idLivre = 0;
            txtIsbn.Clear();
            txtTitre.Clear();
            txtAuteur.Clear();
            cboCategorie.SelectedIndex = -1;
            txtAnnee.Clear();
            nudExemplaires.Value = 0;
            nudDisponibles.Value = 0;
            dgvLivres.ClearSelection();
            txtIsbn.Focus();
        }

        private void lblIsbn_Click(object sender, EventArgs e)
        {

        }
    }
}
