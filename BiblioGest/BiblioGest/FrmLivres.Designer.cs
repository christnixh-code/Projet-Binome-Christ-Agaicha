namespace BiblioGest
{
    partial class FrmLivres
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox grpFicheLivre;
        private System.Windows.Forms.TableLayoutPanel layoutFiche;
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblAuteur;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.Label lblExemplaires;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.TextBox txtAuteur;
        private System.Windows.Forms.ComboBox cboCategorie;
        private System.Windows.Forms.TextBox txtAnnee;
        private System.Windows.Forms.NumericUpDown nudExemplaires;
        private System.Windows.Forms.NumericUpDown nudDisponibles;
        private System.Windows.Forms.FlowLayoutPanel boutonsLivre;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnVider;
        private System.Windows.Forms.TableLayoutPanel layoutListe;
        private System.Windows.Forms.GroupBox grpRecherche;
        private System.Windows.Forms.TableLayoutPanel layoutRecherche;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.Label lblFiltreCategorie;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.ComboBox cboFiltreCategorie;
        private System.Windows.Forms.CheckBox chkDisponibles;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.Label lblStatut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            grpFicheLivre = new GroupBox();
            layoutFiche = new TableLayoutPanel();
            lblIsbn = new Label();
            lblTitre = new Label();
            lblAuteur = new Label();
            lblCategorie = new Label();
            lblAnnee = new Label();
            lblExemplaires = new Label();
            lblDisponibles = new Label();
            txtIsbn = new TextBox();
            txtTitre = new TextBox();
            txtAuteur = new TextBox();
            cboCategorie = new ComboBox();
            txtAnnee = new TextBox();
            nudExemplaires = new NumericUpDown();
            nudDisponibles = new NumericUpDown();
            boutonsLivre = new FlowLayoutPanel();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            layoutListe = new TableLayoutPanel();
            grpRecherche = new GroupBox();
            layoutRecherche = new TableLayoutPanel();
            lblRecherche = new Label();
            lblFiltreCategorie = new Label();
            txtRecherche = new TextBox();
            cboFiltreCategorie = new ComboBox();
            chkDisponibles = new CheckBox();
            btnRechercher = new Button();
            dgvLivres = new DataGridView();
            lblStatut = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            grpFicheLivre.SuspendLayout();
            layoutFiche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudExemplaires).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDisponibles).BeginInit();
            boutonsLivre.SuspendLayout();
            layoutListe.SuspendLayout();
            grpRecherche.SuspendLayout();
            layoutRecherche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 5, 4, 5);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(grpFicheLivre);
            splitContainer1.Panel1MinSize = 340;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(layoutListe);
            splitContainer1.Panel2MinSize = 500;
            splitContainer1.Size = new Size(1763, 1050);
            splitContainer1.SplitterDistance = 529;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 0;
            // 
            // grpFicheLivre
            // 
            grpFicheLivre.Controls.Add(layoutFiche);
            grpFicheLivre.Dock = DockStyle.Fill;
            grpFicheLivre.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpFicheLivre.Location = new Point(0, 0);
            grpFicheLivre.Margin = new Padding(4, 5, 4, 5);
            grpFicheLivre.Name = "grpFicheLivre";
            grpFicheLivre.Padding = new Padding(14, 17, 14, 17);
            grpFicheLivre.Size = new Size(529, 1050);
            grpFicheLivre.TabIndex = 0;
            grpFicheLivre.TabStop = false;
            grpFicheLivre.Text = "Fiche du livre";
            // 
            // layoutFiche
            // 
            layoutFiche.AutoScroll = true;
            layoutFiche.ColumnCount = 2;
            layoutFiche.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 193F));
            layoutFiche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutFiche.Controls.Add(lblIsbn, 0, 0);
            layoutFiche.Controls.Add(lblTitre, 0, 1);
            layoutFiche.Controls.Add(lblAuteur, 0, 2);
            layoutFiche.Controls.Add(lblCategorie, 0, 3);
            layoutFiche.Controls.Add(lblAnnee, 0, 4);
            layoutFiche.Controls.Add(lblExemplaires, 0, 5);
            layoutFiche.Controls.Add(lblDisponibles, 0, 6);
            layoutFiche.Controls.Add(txtIsbn, 1, 0);
            layoutFiche.Controls.Add(txtTitre, 1, 1);
            layoutFiche.Controls.Add(txtAuteur, 1, 2);
            layoutFiche.Controls.Add(cboCategorie, 1, 3);
            layoutFiche.Controls.Add(txtAnnee, 1, 4);
            layoutFiche.Controls.Add(nudExemplaires, 1, 5);
            layoutFiche.Controls.Add(nudDisponibles, 1, 6);
            layoutFiche.Controls.Add(boutonsLivre, 0, 7);
            layoutFiche.Dock = DockStyle.Fill;
            layoutFiche.Location = new Point(14, 40);
            layoutFiche.Margin = new Padding(4, 5, 4, 5);
            layoutFiche.Name = "layoutFiche";
            layoutFiche.Padding = new Padding(6, 7, 6, 7);
            layoutFiche.RowCount = 8;
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            layoutFiche.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutFiche.Size = new Size(501, 993);
            layoutFiche.TabIndex = 0;
            // 
            // lblIsbn
            // 
            lblIsbn.BackColor = SystemColors.Control;
            lblIsbn.Dock = DockStyle.Fill;
            lblIsbn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIsbn.Location = new Point(10, 7);
            lblIsbn.Margin = new Padding(4, 0, 4, 0);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(185, 80);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "ISBN :";
            lblIsbn.TextAlign = ContentAlignment.MiddleLeft;
            lblIsbn.Click += lblIsbn_Click;
            // 
            // lblTitre
            // 
            lblTitre.BackColor = SystemColors.Control;
            lblTitre.Dock = DockStyle.Fill;
            lblTitre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitre.Location = new Point(10, 87);
            lblTitre.Margin = new Padding(4, 0, 4, 0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(185, 80);
            lblTitre.TabIndex = 1;
            lblTitre.Text = "Titre :";
            lblTitre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAuteur
            // 
            lblAuteur.BackColor = SystemColors.Control;
            lblAuteur.Dock = DockStyle.Fill;
            lblAuteur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuteur.Location = new Point(10, 167);
            lblAuteur.Margin = new Padding(4, 0, 4, 0);
            lblAuteur.Name = "lblAuteur";
            lblAuteur.Size = new Size(185, 80);
            lblAuteur.TabIndex = 2;
            lblAuteur.Text = "Auteur :";
            lblAuteur.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCategorie
            // 
            lblCategorie.BackColor = SystemColors.Control;
            lblCategorie.Dock = DockStyle.Fill;
            lblCategorie.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategorie.Location = new Point(10, 247);
            lblCategorie.Margin = new Padding(4, 0, 4, 0);
            lblCategorie.Name = "lblCategorie";
            lblCategorie.Size = new Size(185, 80);
            lblCategorie.TabIndex = 3;
            lblCategorie.Text = "Catégorie :";
            lblCategorie.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAnnee
            // 
            lblAnnee.BackColor = SystemColors.Control;
            lblAnnee.Dock = DockStyle.Fill;
            lblAnnee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnnee.Location = new Point(10, 327);
            lblAnnee.Margin = new Padding(4, 0, 4, 0);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(185, 80);
            lblAnnee.TabIndex = 4;
            lblAnnee.Text = "Année :";
            lblAnnee.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblExemplaires
            // 
            lblExemplaires.BackColor = SystemColors.Control;
            lblExemplaires.Dock = DockStyle.Fill;
            lblExemplaires.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExemplaires.Location = new Point(10, 407);
            lblExemplaires.Margin = new Padding(4, 0, 4, 0);
            lblExemplaires.Name = "lblExemplaires";
            lblExemplaires.Size = new Size(185, 80);
            lblExemplaires.TabIndex = 5;
            lblExemplaires.Text = "Exemplaires :";
            lblExemplaires.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDisponibles
            // 
            lblDisponibles.BackColor = SystemColors.Control;
            lblDisponibles.Dock = DockStyle.Fill;
            lblDisponibles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDisponibles.Location = new Point(10, 487);
            lblDisponibles.Margin = new Padding(4, 0, 4, 0);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(185, 80);
            lblDisponibles.TabIndex = 6;
            lblDisponibles.Text = "Disponibles :";
            lblDisponibles.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtIsbn
            // 
            txtIsbn.Dock = DockStyle.Fill;
            txtIsbn.Location = new Point(203, 19);
            txtIsbn.Margin = new Padding(4, 12, 4, 12);
            txtIsbn.MaxLength = 20;
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(288, 30);
            txtIsbn.TabIndex = 7;
            // 
            // txtTitre
            // 
            txtTitre.Dock = DockStyle.Fill;
            txtTitre.Location = new Point(203, 99);
            txtTitre.Margin = new Padding(4, 12, 4, 12);
            txtTitre.MaxLength = 200;
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(288, 30);
            txtTitre.TabIndex = 8;
            // 
            // txtAuteur
            // 
            txtAuteur.Dock = DockStyle.Fill;
            txtAuteur.Location = new Point(203, 179);
            txtAuteur.Margin = new Padding(4, 12, 4, 12);
            txtAuteur.MaxLength = 150;
            txtAuteur.Name = "txtAuteur";
            txtAuteur.Size = new Size(288, 30);
            txtAuteur.TabIndex = 9;
            // 
            // cboCategorie
            // 
            cboCategorie.Dock = DockStyle.Fill;
            cboCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategorie.Location = new Point(203, 259);
            cboCategorie.Margin = new Padding(4, 12, 4, 12);
            cboCategorie.Name = "cboCategorie";
            cboCategorie.Size = new Size(288, 31);
            cboCategorie.TabIndex = 10;
            // 
            // txtAnnee
            // 
            txtAnnee.Dock = DockStyle.Fill;
            txtAnnee.Location = new Point(203, 339);
            txtAnnee.Margin = new Padding(4, 12, 4, 12);
            txtAnnee.MaxLength = 4;
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(288, 30);
            txtAnnee.TabIndex = 11;
            // 
            // nudExemplaires
            // 
            nudExemplaires.Dock = DockStyle.Fill;
            nudExemplaires.Location = new Point(203, 419);
            nudExemplaires.Margin = new Padding(4, 12, 4, 12);
            nudExemplaires.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudExemplaires.Name = "nudExemplaires";
            nudExemplaires.Size = new Size(288, 30);
            nudExemplaires.TabIndex = 12;
            // 
            // nudDisponibles
            // 
            nudDisponibles.Dock = DockStyle.Fill;
            nudDisponibles.Location = new Point(203, 499);
            nudDisponibles.Margin = new Padding(4, 12, 4, 12);
            nudDisponibles.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudDisponibles.Name = "nudDisponibles";
            nudDisponibles.Size = new Size(288, 30);
            nudDisponibles.TabIndex = 13;
            // 
            // boutonsLivre
            // 
            layoutFiche.SetColumnSpan(boutonsLivre, 2);
            boutonsLivre.Controls.Add(btnAjouter);
            boutonsLivre.Controls.Add(btnModifier);
            boutonsLivre.Controls.Add(btnSupprimer);
            boutonsLivre.Controls.Add(btnVider);
            boutonsLivre.Dock = DockStyle.Fill;
            boutonsLivre.Location = new Point(10, 572);
            boutonsLivre.Margin = new Padding(4, 5, 4, 5);
            boutonsLivre.Name = "boutonsLivre";
            boutonsLivre.Padding = new Padding(0, 13, 0, 0);
            boutonsLivre.Size = new Size(481, 409);
            boutonsLivre.TabIndex = 7;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.Green;
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(4, 18);
            btnAjouter.Margin = new Padding(4, 5, 4, 10);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(111, 57);
            btnAjouter.TabIndex = 0;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.Gold;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(123, 18);
            btnModifier.Margin = new Padding(4, 5, 4, 10);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(111, 57);
            btnModifier.TabIndex = 1;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.Red;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(242, 18);
            btnSupprimer.Margin = new Padding(4, 5, 4, 10);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(111, 57);
            btnSupprimer.TabIndex = 2;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.BackColor = Color.Blue;
            boutonsLivre.SetFlowBreak(btnVider, true);
            btnVider.ForeColor = Color.White;
            btnVider.Location = new Point(361, 18);
            btnVider.Margin = new Padding(4, 5, 4, 10);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(111, 57);
            btnVider.TabIndex = 3;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = false;
            btnVider.Click += btnVider_Click;
            // 
            // layoutListe
            // 
            layoutListe.ColumnCount = 1;
            layoutListe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutListe.Controls.Add(grpRecherche, 0, 0);
            layoutListe.Controls.Add(dgvLivres, 0, 1);
            layoutListe.Controls.Add(lblStatut, 0, 2);
            layoutListe.Dock = DockStyle.Fill;
            layoutListe.Location = new Point(0, 0);
            layoutListe.Margin = new Padding(4, 5, 4, 5);
            layoutListe.Name = "layoutListe";
            layoutListe.RowCount = 3;
            layoutListe.RowStyles.Add(new RowStyle(SizeType.Absolute, 175F));
            layoutListe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutListe.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            layoutListe.Size = new Size(1228, 1050);
            layoutListe.TabIndex = 0;
            // 
            // grpRecherche
            // 
            grpRecherche.Controls.Add(layoutRecherche);
            grpRecherche.Dock = DockStyle.Fill;
            grpRecherche.Location = new Point(4, 5);
            grpRecherche.Margin = new Padding(4, 5, 4, 5);
            grpRecherche.Name = "grpRecherche";
            grpRecherche.Padding = new Padding(11, 13, 11, 13);
            grpRecherche.Size = new Size(1220, 165);
            grpRecherche.TabIndex = 0;
            grpRecherche.TabStop = false;
            grpRecherche.Text = "Recherche";
            // 
            // layoutRecherche
            // 
            layoutRecherche.ColumnCount = 4;
            layoutRecherche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layoutRecherche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
            layoutRecherche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layoutRecherche.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9F));
            layoutRecherche.Controls.Add(lblRecherche, 0, 0);
            layoutRecherche.Controls.Add(lblFiltreCategorie, 1, 0);
            layoutRecherche.Controls.Add(txtRecherche, 0, 1);
            layoutRecherche.Controls.Add(cboFiltreCategorie, 1, 1);
            layoutRecherche.Controls.Add(chkDisponibles, 2, 1);
            layoutRecherche.Controls.Add(btnRechercher, 3, 1);
            layoutRecherche.Dock = DockStyle.Fill;
            layoutRecherche.Location = new Point(11, 37);
            layoutRecherche.Margin = new Padding(4, 5, 4, 5);
            layoutRecherche.Name = "layoutRecherche";
            layoutRecherche.RowCount = 2;
            layoutRecherche.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            layoutRecherche.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            layoutRecherche.Size = new Size(1198, 115);
            layoutRecherche.TabIndex = 0;
            // 
            // lblRecherche
            // 
            lblRecherche.BackColor = Color.White;
            lblRecherche.Dock = DockStyle.Fill;
            lblRecherche.ForeColor = SystemColors.ControlText;
            lblRecherche.Location = new Point(4, 0);
            lblRecherche.Margin = new Padding(4, 0, 4, 0);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Size = new Size(495, 51);
            lblRecherche.TabIndex = 0;
            lblRecherche.Text = "ISBN, titre ou auteur";
            lblRecherche.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFiltreCategorie
            // 
            lblFiltreCategorie.Dock = DockStyle.Fill;
            lblFiltreCategorie.Location = new Point(507, 0);
            lblFiltreCategorie.Margin = new Padding(4, 0, 4, 0);
            lblFiltreCategorie.Name = "lblFiltreCategorie";
            lblFiltreCategorie.Size = new Size(339, 51);
            lblFiltreCategorie.TabIndex = 1;
            lblFiltreCategorie.Text = "Catégorie";
            lblFiltreCategorie.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtRecherche
            // 
            txtRecherche.Dock = DockStyle.Fill;
            txtRecherche.Location = new Point(4, 56);
            txtRecherche.Margin = new Padding(4, 5, 4, 5);
            txtRecherche.MaxLength = 200;
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(495, 31);
            txtRecherche.TabIndex = 2;
            txtRecherche.KeyDown += txtRecherche_KeyDown;
            // 
            // cboFiltreCategorie
            // 
            cboFiltreCategorie.Dock = DockStyle.Fill;
            cboFiltreCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreCategorie.Location = new Point(507, 56);
            cboFiltreCategorie.Margin = new Padding(4, 5, 4, 5);
            cboFiltreCategorie.Name = "cboFiltreCategorie";
            cboFiltreCategorie.Size = new Size(339, 33);
            cboFiltreCategorie.TabIndex = 3;
            cboFiltreCategorie.SelectedIndexChanged += cboFiltreCategorie_SelectedIndexChanged;
            // 
            // chkDisponibles
            // 
            chkDisponibles.Dock = DockStyle.Fill;
            chkDisponibles.Location = new Point(854, 56);
            chkDisponibles.Margin = new Padding(4, 5, 4, 5);
            chkDisponibles.Name = "chkDisponibles";
            chkDisponibles.Size = new Size(231, 54);
            chkDisponibles.TabIndex = 4;
            chkDisponibles.Text = "Disponibles seulement";
            chkDisponibles.CheckedChanged += chkDisponibles_CheckedChanged;
            // 
            // btnRechercher
            // 
            btnRechercher.Dock = DockStyle.Fill;
            btnRechercher.Location = new Point(1093, 56);
            btnRechercher.Margin = new Padding(4, 5, 4, 5);
            btnRechercher.MinimumSize = new Size(121, 50);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(121, 54);
            btnRechercher.TabIndex = 5;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = true;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // dgvLivres
            // 
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.AllowUserToDeleteRows = false;
            dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLivres.ColumnHeadersHeight = 34;
            dgvLivres.Dock = DockStyle.Fill;
            dgvLivres.Location = new Point(4, 180);
            dgvLivres.Margin = new Padding(4, 5, 4, 5);
            dgvLivres.MultiSelect = false;
            dgvLivres.Name = "dgvLivres";
            dgvLivres.ReadOnly = true;
            dgvLivres.RowHeadersVisible = false;
            dgvLivres.RowHeadersWidth = 62;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.Size = new Size(1220, 818);
            dgvLivres.TabIndex = 1;
            dgvLivres.CellClick += dgvLivres_CellClick;
            // 
            // lblStatut
            // 
            lblStatut.Dock = DockStyle.Fill;
            lblStatut.Location = new Point(4, 1003);
            lblStatut.Margin = new Padding(4, 0, 4, 0);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(1220, 47);
            lblStatut.TabIndex = 2;
            lblStatut.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmLivres
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1763, 1050);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1419, 1006);
            Name = "FrmLivres";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BiblioGest - Gestion des livres";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            grpFicheLivre.ResumeLayout(false);
            layoutFiche.ResumeLayout(false);
            layoutFiche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudExemplaires).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDisponibles).EndInit();
            boutonsLivre.ResumeLayout(false);
            layoutListe.ResumeLayout(false);
            grpRecherche.ResumeLayout(false);
            layoutRecherche.ResumeLayout(false);
            layoutRecherche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).EndInit();
            ResumeLayout(false);
        }
    }
}
