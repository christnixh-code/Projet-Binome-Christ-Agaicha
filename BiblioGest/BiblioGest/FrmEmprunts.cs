using System.Data;
using Microsoft.Data.SqlClient;

namespace BiblioGest
{
    public class FrmEmprunts : Form
    {
        private readonly ComboBox cboAdherent = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboLivre = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpRetourPrevu = new() { Format = DateTimePickerFormat.Short };
        private readonly DataGridView dgvEmprunts = new();

        public FrmEmprunts()
        {
            Text = "Gestion des emprunts";
            Width = 1200;
            Height = 700;
            StartPosition = FormStartPosition.CenterParent;
            ConstruireInterface();
            ChargerAdherents();
            ChargerLivresDisponibles();
            ChargerEmprunts();
        }

        private void ConstruireInterface()
        {
            var fiche = new GroupBox { Text = "Nouvel emprunt", Dock = DockStyle.Top, Height = 125 };
            var champs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, Padding = new Padding(10) };
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            AjouterChamp(champs, "Adhérent :", cboAdherent, 0);
            AjouterChamp(champs, "Livre :", cboLivre, 2);
            AjouterChamp(champs, "Retour prévu :", dtpRetourPrevu, 4);
            fiche.Controls.Add(champs);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
            actions.Controls.Add(Bouton("Enregistrer l'emprunt", Color.ForestGreen, Emprunter));
            actions.Controls.Add(Bouton("Enregistrer le retour", Color.RoyalBlue, Retourner));
            actions.Controls.Add(Bouton("Actualiser", Color.DarkGoldenrod, Actualiser));

            dgvEmprunts.Dock = DockStyle.Fill;
            dgvEmprunts.ReadOnly = true;
            dgvEmprunts.AllowUserToAddRows = false;
            dgvEmprunts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmprunts.MultiSelect = false;
            dgvEmprunts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvEmprunts);
            Controls.Add(actions);
            Controls.Add(fiche);
            dtpRetourPrevu.Value = DateTime.Today.AddDays(14);
        }

        private static void AjouterChamp(TableLayoutPanel table, string texte, Control champ, int colonne)
        {
            table.Controls.Add(new Label { Text = texte, AutoSize = true, Anchor = AnchorStyles.Left }, colonne, 0);
            champ.Dock = DockStyle.Fill;
            table.Controls.Add(champ, colonne + 1, 0);
        }

        private static Button Bouton(string texte, Color couleur, EventHandler action)
        {
            var bouton = new Button { Text = texte, BackColor = couleur, ForeColor = Color.White, Width = 180, Height = 32 };
            bouton.Click += action;
            return bouton;
        }

        private void ChargerAdherents()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                using SqlDataAdapter da = new("SELECT IdAdherent, Nom + N' ' + Prenom AS NomComplet FROM Adherents ORDER BY Nom, Prenom", con);
                var table = new DataTable();
                da.Fill(table);
                cboAdherent.DataSource = table;
                cboAdherent.DisplayMember = "NomComplet";
                cboAdherent.ValueMember = "IdAdherent";
                cboAdherent.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de charger les adhérents : " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerLivresDisponibles()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                using SqlDataAdapter da = new("SELECT IdLivre, Titre + N' (' + CONVERT(nvarchar(10), ExemplairesDisponibles) + N' disponible(s))' AS Libelle FROM Livres WHERE ExemplairesDisponibles > 0 ORDER BY Titre", con);
                var table = new DataTable();
                da.Fill(table);
                cboLivre.DataSource = table;
                cboLivre.DisplayMember = "Libelle";
                cboLivre.ValueMember = "IdLivre";
                cboLivre.SelectedIndex = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de charger les livres : " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerEmprunts()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                const string requete = @"
                    SELECT e.IdEmprunt, a.Nom + N' ' + a.Prenom AS Adherent,
                           l.Titre AS Livre, e.DateEmprunt, e.DateRetourPrevue, e.DateRetour,
                           CASE WHEN e.DateRetour IS NULL THEN N'En cours' ELSE N'Retourné' END AS Statut
                    FROM Emprunts e
                    INNER JOIN Adherents a ON a.IdAdherent = e.IdAdherent
                    INNER JOIN Livres l ON l.IdLivre = e.IdLivre
                    ORDER BY e.DateRetour IS NOT NULL, e.DateEmprunt DESC";
                using SqlDataAdapter da = new(requete, con);
                var table = new DataTable();
                da.Fill(table);
                dgvEmprunts.DataSource = table;
                dgvEmprunts.Columns["IdEmprunt"]!.Visible = false;
                dgvEmprunts.Columns["DateEmprunt"]!.HeaderText = "Emprunté le";
                dgvEmprunts.Columns["DateRetourPrevue"]!.HeaderText = "Retour prévu";
                dgvEmprunts.Columns["DateRetour"]!.HeaderText = "Retourné le";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Impossible de charger les emprunts : " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ObtenirSelection(out int idAdherent, out int idLivre)
        {
            idAdherent = 0;
            idLivre = 0;
            if (cboAdherent.SelectedValue is null || !int.TryParse(cboAdherent.SelectedValue.ToString(), out idAdherent) ||
                cboLivre.SelectedValue is null || !int.TryParse(cboLivre.SelectedValue.ToString(), out idLivre))
            {
                MessageBox.Show("Sélectionnez un adhérent et un livre disponible.", "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (dtpRetourPrevu.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La date de retour doit être aujourd'hui ou ultérieure.", "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Emprunter(object? sender, EventArgs e)
        {
            if (!ObtenirSelection(out int idAdherent, out int idLivre)) return;
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    using SqlCommand insert = new("INSERT INTO Emprunts (IdAdherent, IdLivre, DateRetourPrevue) SELECT @adherent, @livre, @retour WHERE EXISTS (SELECT 1 FROM Livres WHERE IdLivre=@livre AND ExemplairesDisponibles > 0)", con, transaction);
                    insert.Parameters.Add("@adherent", SqlDbType.Int).Value = idAdherent;
                    insert.Parameters.Add("@livre", SqlDbType.Int).Value = idLivre;
                    insert.Parameters.Add("@retour", SqlDbType.Date).Value = dtpRetourPrevu.Value.Date;
                    if (insert.ExecuteNonQuery() == 0) throw new InvalidOperationException("Ce livre n'est plus disponible.");
                    using SqlCommand update = new("UPDATE Livres SET ExemplairesDisponibles = ExemplairesDisponibles - 1 WHERE IdLivre=@livre", con, transaction);
                    update.Parameters.Add("@livre", SqlDbType.Int).Value = idLivre;
                    update.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                MessageBox.Show("Emprunt enregistré.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Actualiser(null, EventArgs.Empty);
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException)
            {
                MessageBox.Show("Impossible d'enregistrer l'emprunt : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Retourner(object? sender, EventArgs e)
        {
            if (dgvEmprunts.CurrentRow is null || dgvEmprunts.CurrentRow.Cells["IdEmprunt"].Value is null)
            {
                MessageBox.Show("Sélectionnez un emprunt en cours.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idEmprunt = Convert.ToInt32(dgvEmprunts.CurrentRow.Cells["IdEmprunt"].Value);
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    using SqlCommand updateEmprunt = new("UPDATE Emprunts SET DateRetour=CAST(GETDATE() AS DATE) WHERE IdEmprunt=@id AND DateRetour IS NULL", con, transaction);
                    updateEmprunt.Parameters.Add("@id", SqlDbType.Int).Value = idEmprunt;
                    if (updateEmprunt.ExecuteNonQuery() == 0) throw new InvalidOperationException("Cet emprunt est déjà retourné.");
                    using SqlCommand updateLivre = new("UPDATE Livres SET ExemplairesDisponibles = ExemplairesDisponibles + 1 WHERE IdLivre=(SELECT IdLivre FROM Emprunts WHERE IdEmprunt=@id)", con, transaction);
                    updateLivre.Parameters.Add("@id", SqlDbType.Int).Value = idEmprunt;
                    updateLivre.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
                MessageBox.Show("Retour enregistré.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Actualiser(null, EventArgs.Empty);
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException)
            {
                MessageBox.Show("Impossible d'enregistrer le retour : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Actualiser(object? sender, EventArgs e)
        {
            ChargerAdherents();
            ChargerLivresDisponibles();
            ChargerEmprunts();
        }
    }
}
