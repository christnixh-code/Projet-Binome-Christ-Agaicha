using System.Data;
using Microsoft.Data.SqlClient;

namespace BiblioGest
{
    public class FrmAdherents : Form
    {
        private readonly TextBox txtNom = new();
        private readonly TextBox txtPrenom = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtTelephone = new();
        private readonly DataGridView dgvAdherents = new();
        private int idAdherent;

        public FrmAdherents()
        {
            Text = "Gestion des adhérents";
            Width = 1000;
            Height = 650;
            StartPosition = FormStartPosition.CenterParent;
            ConstruireInterface();
            ChargerAdherents();
        }

        private void ConstruireInterface()
        {
            var fiche = new GroupBox { Text = "Fiche adhérent", Dock = DockStyle.Top, Height = 145 };
            var champs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, Padding = new Padding(10) };
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            AjouterChamp(champs, "Nom :", txtNom, 0, 0);
            AjouterChamp(champs, "Prénom :", txtPrenom, 2, 0);
            AjouterChamp(champs, "Email :", txtEmail, 0, 1);
            AjouterChamp(champs, "Téléphone :", txtTelephone, 2, 1);
            fiche.Controls.Add(champs);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
            Button ajouter = Bouton("Ajouter", Color.ForestGreen, Ajouter);
            Button modifier = Bouton("Modifier", Color.Goldenrod, Modifier);
            Button supprimer = Bouton("Supprimer", Color.Firebrick, Supprimer);
            Button vider = Bouton("Vider", Color.RoyalBlue, (_, _) => Vider());
            actions.Controls.AddRange(new Control[] { ajouter, modifier, supprimer, vider });

            dgvAdherents.Dock = DockStyle.Fill;
            dgvAdherents.ReadOnly = true;
            dgvAdherents.AllowUserToAddRows = false;
            dgvAdherents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdherents.MultiSelect = false;
            dgvAdherents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdherents.CellClick += Selectionner;

            Controls.Add(dgvAdherents);
            Controls.Add(actions);
            Controls.Add(fiche);
        }

        private static void AjouterChamp(TableLayoutPanel table, string texte, TextBox champ, int colonne, int ligne)
        {
            table.Controls.Add(new Label { Text = texte, AutoSize = true, Anchor = AnchorStyles.Left }, colonne, ligne);
            champ.Dock = DockStyle.Fill;
            table.Controls.Add(champ, colonne + 1, ligne);
        }

        private static Button Bouton(string texte, Color couleur, EventHandler action)
        {
            var bouton = new Button { Text = texte, BackColor = couleur, ForeColor = Color.White, Width = 120, Height = 32 };
            bouton.Click += action;
            return bouton;
        }

        private void ChargerAdherents()
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                using SqlDataAdapter da = new("SELECT IdAdherent, Nom, Prenom, Email, Telephone, DateInscription FROM Adherents ORDER BY Nom, Prenom", con);
                var table = new DataTable();
                da.Fill(table);
                dgvAdherents.DataSource = table;
                dgvAdherents.Columns["IdAdherent"]!.Visible = false;
                dgvAdherents.Columns["Nom"]!.HeaderText = "Nom";
                dgvAdherents.Columns["Prenom"]!.HeaderText = "Prénom";
                dgvAdherents.Columns["DateInscription"]!.HeaderText = "Inscrit le";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur lors du chargement des adhérents : " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Selectionner(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow ligne = dgvAdherents.Rows[e.RowIndex];
            idAdherent = Convert.ToInt32(ligne.Cells["IdAdherent"].Value);
            txtNom.Text = ligne.Cells["Nom"].Value?.ToString() ?? "";
            txtPrenom.Text = ligne.Cells["Prenom"].Value?.ToString() ?? "";
            txtEmail.Text = ligne.Cells["Email"].Value == DBNull.Value ? "" : ligne.Cells["Email"].Value?.ToString() ?? "";
            txtTelephone.Text = ligne.Cells["Telephone"].Value == DBNull.Value ? "" : ligne.Cells["Telephone"].Value?.ToString() ?? "";
        }

        private bool Valider()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le nom et le prénom sont obligatoires.", "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Ajouter(object? sender, EventArgs e)
        {
            if (!Valider()) return;
            Executer("INSERT INTO Adherents (Nom, Prenom, Email, Telephone) VALUES (@nom, @prenom, @email, @telephone)", "Adhérent ajouté.");
        }

        private void Modifier(object? sender, EventArgs e)
        {
            if (idAdherent == 0)
            {
                MessageBox.Show("Sélectionnez un adhérent.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Valider()) return;
            Executer("UPDATE Adherents SET Nom=@nom, Prenom=@prenom, Email=@email, Telephone=@telephone WHERE IdAdherent=@id", "Adhérent modifié.");
        }

        private void Supprimer(object? sender, EventArgs e)
        {
            if (idAdherent == 0) return;
            if (MessageBox.Show("Supprimer cet adhérent ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlCommand cmd = new("DELETE FROM Adherents WHERE IdAdherent=@id", con);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idAdherent;
                cmd.ExecuteNonQuery();
                Vider();
                ChargerAdherents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Suppression impossible : cet adhérent possède peut-être des emprunts. " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Executer(string requete, string message)
        {
            try
            {
                using SqlConnection con = Connexion.GetConnection();
                con.Open();
                using SqlCommand cmd = new(requete, con);
                cmd.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = txtNom.Text.Trim();
                cmd.Parameters.Add("@prenom", SqlDbType.NVarChar, 100).Value = txtPrenom.Text.Trim();
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 200).Value = ValeurOuNull(txtEmail.Text);
                cmd.Parameters.Add("@telephone", SqlDbType.NVarChar, 30).Value = ValeurOuNull(txtTelephone.Text);
                if (idAdherent != 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = idAdherent;
                cmd.ExecuteNonQuery();
                MessageBox.Show(message, "Opération réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Vider();
                ChargerAdherents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static object ValeurOuNull(string texte) => string.IsNullOrWhiteSpace(texte) ? DBNull.Value : texte.Trim();

        private void Vider()
        {
            idAdherent = 0;
            txtNom.Clear(); txtPrenom.Clear(); txtEmail.Clear(); txtTelephone.Clear();
            dgvAdherents.ClearSelection();
        }
    }
}
