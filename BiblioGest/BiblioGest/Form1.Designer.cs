namespace BiblioGest
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnEmprunts = new Button();
            btnAdhérents = new Button();
            btnLivres = new Button();
            btnCategories = new Button();
            btnAccueil = new Button();
            lblTitre = new Label();
            lblAccueilSousTitre = new Label();
            panelLivres = new Panel();
            lblNombreLivres = new Label();
            lblStatLivres = new Label();
            panel1 = new Panel();
            lblNombreAdherents = new Label();
            lblStatAdherents = new Label();
            panel2 = new Panel();
            lblNombreEmprunts = new Label();
            lblStatEmprunts = new Label();
            panelCategories = new Panel();
            label5 = new Label();
            lblStatCategories = new Label();
            panelMenu.SuspendLayout();
            panelLivres.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelCategories.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Blue;
            panelMenu.Controls.Add(btnEmprunts);
            panelMenu.Controls.Add(btnAdhérents);
            panelMenu.Controls.Add(btnLivres);
            panelMenu.Controls.Add(btnCategories);
            panelMenu.Controls.Add(btnAccueil);
            panelMenu.Controls.Add(lblTitre);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(4, 3, 4, 3);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(299, 777);
            panelMenu.TabIndex = 0;
            panelMenu.Paint += panelMenu_Paint;
            // 
            // btnEmprunts
            // 
            btnEmprunts.FlatStyle = FlatStyle.Flat;
            btnEmprunts.Font = new Font("Britannic Bold", 12F);
            btnEmprunts.ForeColor = Color.White;
            btnEmprunts.Location = new Point(19, 386);
            btnEmprunts.Margin = new Padding(4, 3, 4, 3);
            btnEmprunts.Name = "btnEmprunts";
            btnEmprunts.Size = new Size(260, 50);
            btnEmprunts.TabIndex = 7;
            btnEmprunts.Text = "Emprunts";
            btnEmprunts.UseVisualStyleBackColor = true;
            btnEmprunts.Click += btnEmprunts_Click;
            // 
            // btnAdhérents
            // 
            btnAdhérents.FlatStyle = FlatStyle.Flat;
            btnAdhérents.Font = new Font("Britannic Bold", 12F);
            btnAdhérents.ForeColor = Color.White;
            btnAdhérents.Location = new Point(19, 316);
            btnAdhérents.Margin = new Padding(4, 3, 4, 3);
            btnAdhérents.Name = "btnAdhérents";
            btnAdhérents.Size = new Size(260, 50);
            btnAdhérents.TabIndex = 6;
            btnAdhérents.Text = "Adhérents";
            btnAdhérents.UseVisualStyleBackColor = true;
            btnAdhérents.Click += btnAdherents_Click;
            // 
            // btnLivres
            // 
            btnLivres.FlatStyle = FlatStyle.Flat;
            btnLivres.Font = new Font("Britannic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLivres.ForeColor = Color.White;
            btnLivres.Location = new Point(19, 246);
            btnLivres.Margin = new Padding(4, 3, 4, 3);
            btnLivres.Name = "btnLivres";
            btnLivres.Size = new Size(260, 50);
            btnLivres.TabIndex = 3;
            btnLivres.Text = "Livres";
            btnLivres.UseVisualStyleBackColor = true;
            btnLivres.Click += btnLivres_Click;
            // 
            // btnCategories
            // 
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Britannic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(19, 185);
            btnCategories.Margin = new Padding(4, 3, 4, 3);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(260, 50);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Catégories";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnAccueil
            // 
            btnAccueil.FlatStyle = FlatStyle.Flat;
            btnAccueil.Font = new Font("Britannic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAccueil.ForeColor = Color.White;
            btnAccueil.Location = new Point(19, 123);
            btnAccueil.Margin = new Padding(4, 3, 4, 3);
            btnAccueil.Name = "btnAccueil";
            btnAccueil.Size = new Size(260, 50);
            btnAccueil.TabIndex = 1;
            btnAccueil.Text = "Accueil";
            btnAccueil.UseVisualStyleBackColor = true;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Arial", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(33, 34);
            lblTitre.Margin = new Padding(4, 0, 4, 0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(179, 37);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "BiblioGest";
            // 
            // lblAccueilSousTitre
            // 
            lblAccueilSousTitre.AutoSize = true;
            lblAccueilSousTitre.BackColor = Color.Blue;
            lblAccueilSousTitre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccueilSousTitre.ForeColor = Color.White;
            lblAccueilSousTitre.Location = new Point(772, 40);
            lblAccueilSousTitre.Margin = new Padding(4, 0, 4, 0);
            lblAccueilSousTitre.Name = "lblAccueilSousTitre";
            lblAccueilSousTitre.Size = new Size(287, 30);
            lblAccueilSousTitre.TabIndex = 2;
            lblAccueilSousTitre.Text = "Bienvenue dans BiblioGest";
            // 
            // panelLivres
            // 
            panelLivres.BackColor = Color.Blue;
            panelLivres.BorderStyle = BorderStyle.FixedSingle;
            panelLivres.Controls.Add(lblNombreLivres);
            panelLivres.Controls.Add(lblStatLivres);
            panelLivres.Location = new Point(353, 123);
            panelLivres.Margin = new Padding(4, 3, 4, 3);
            panelLivres.Name = "panelLivres";
            panelLivres.Size = new Size(455, 145);
            panelLivres.TabIndex = 3;
            // 
            // lblNombreLivres
            // 
            lblNombreLivres.AutoSize = true;
            lblNombreLivres.BackColor = Color.Blue;
            lblNombreLivres.Font = new Font("Elephant", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombreLivres.ForeColor = Color.White;
            lblNombreLivres.Location = new Point(180, 70);
            lblNombreLivres.Margin = new Padding(4, 0, 4, 0);
            lblNombreLivres.Name = "lblNombreLivres";
            lblNombreLivres.Size = new Size(36, 37);
            lblNombreLivres.TabIndex = 1;
            lblNombreLivres.Text = "8";
            lblNombreLivres.Click += lblNombreLivres_Click;
            // 
            // lblStatLivres
            // 
            lblStatLivres.AutoSize = true;
            lblStatLivres.Font = new Font("Arial", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatLivres.ForeColor = Color.White;
            lblStatLivres.Location = new Point(94, 16);
            lblStatLivres.Margin = new Padding(4, 0, 4, 0);
            lblStatLivres.Name = "lblStatLivres";
            lblStatLivres.Size = new Size(227, 33);
            lblStatLivres.TabIndex = 0;
            lblStatLivres.Text = "Total des Livres";
            lblStatLivres.Click += lblStatLivres_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Blue;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblNombreAdherents);
            panel1.Controls.Add(lblStatAdherents);
            panel1.Location = new Point(353, 386);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(455, 145);
            panel1.TabIndex = 4;
            // 
            // lblNombreAdherents
            // 
            lblNombreAdherents.AutoSize = true;
            lblNombreAdherents.Font = new Font("Elephant", 14F);
            lblNombreAdherents.ForeColor = Color.White;
            lblNombreAdherents.Location = new Point(200, 70);
            lblNombreAdherents.Margin = new Padding(4, 0, 4, 0);
            lblNombreAdherents.Name = "lblNombreAdherents";
            lblNombreAdherents.Size = new Size(38, 37);
            lblNombreAdherents.TabIndex = 1;
            lblNombreAdherents.Text = "0";
            // 
            // lblStatAdherents
            // 
            lblStatAdherents.AutoSize = true;
            lblStatAdherents.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblStatAdherents.ForeColor = Color.White;
            lblStatAdherents.Location = new Point(136, 16);
            lblStatAdherents.Margin = new Padding(4, 0, 4, 0);
            lblStatAdherents.Name = "lblStatAdherents";
            lblStatAdherents.Size = new Size(152, 33);
            lblStatAdherents.TabIndex = 0;
            lblStatAdherents.Text = "Adhérents";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Blue;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblNombreEmprunts);
            panel2.Controls.Add(lblStatEmprunts);
            panel2.Location = new Point(1026, 386);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(455, 145);
            panel2.TabIndex = 5;
            // 
            // lblNombreEmprunts
            // 
            lblNombreEmprunts.AutoSize = true;
            lblNombreEmprunts.Font = new Font("Elephant", 14F);
            lblNombreEmprunts.ForeColor = Color.White;
            lblNombreEmprunts.Location = new Point(213, 70);
            lblNombreEmprunts.Margin = new Padding(4, 0, 4, 0);
            lblNombreEmprunts.Name = "lblNombreEmprunts";
            lblNombreEmprunts.Size = new Size(38, 37);
            lblNombreEmprunts.TabIndex = 1;
            lblNombreEmprunts.Text = "0";
            // 
            // lblStatEmprunts
            // 
            lblStatEmprunts.AutoSize = true;
            lblStatEmprunts.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblStatEmprunts.ForeColor = Color.White;
            lblStatEmprunts.Location = new Point(160, 16);
            lblStatEmprunts.Margin = new Padding(4, 0, 4, 0);
            lblStatEmprunts.Name = "lblStatEmprunts";
            lblStatEmprunts.Size = new Size(146, 33);
            lblStatEmprunts.TabIndex = 0;
            lblStatEmprunts.Text = "Emprunts";
            // 
            // panelCategories
            // 
            panelCategories.BackColor = Color.Blue;
            panelCategories.BorderStyle = BorderStyle.FixedSingle;
            panelCategories.Controls.Add(label5);
            panelCategories.Controls.Add(lblStatCategories);
            panelCategories.ForeColor = SystemColors.ControlText;
            panelCategories.Location = new Point(1026, 123);
            panelCategories.Margin = new Padding(4, 3, 4, 3);
            panelCategories.Name = "panelCategories";
            panelCategories.Size = new Size(455, 145);
            panelCategories.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Elephant", 14F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(213, 70);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(37, 37);
            label5.TabIndex = 1;
            label5.Text = "6";
            // 
            // lblStatCategories
            // 
            lblStatCategories.AutoSize = true;
            lblStatCategories.Font = new Font("Arial", 14F, FontStyle.Bold);
            lblStatCategories.ForeColor = Color.White;
            lblStatCategories.Location = new Point(146, 16);
            lblStatCategories.Margin = new Padding(4, 0, 4, 0);
            lblStatCategories.Name = "lblStatCategories";
            lblStatCategories.Size = new Size(160, 33);
            lblStatCategories.TabIndex = 0;
            lblStatCategories.Text = "Catégories";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1532, 777);
            Controls.Add(panelCategories);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panelLivres);
            Controls.Add(lblAccueilSousTitre);
            Controls.Add(panelMenu);
            Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BiblioGest-Gestion de bibliothèque";
            Load += Form1_Load;
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelLivres.ResumeLayout(false);
            panelLivres.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelCategories.ResumeLayout(false);
            panelCategories.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMenu;
        private Label lblTitre;
        private Button button4;
        private Button btnLivres;
        private Button btnCategories;
        private Button btnAccueil;
        private Button btnAdhérents;
        private Button btnEmprunts;
        private Label lblAccueilSousTitre;
        private Panel panelLivres;
        private Label lblNombreLivres;
        private Label lblStatLivres;
        private Panel panel1;
        private Label label1;
        private Label lblStatAdherents;
        private Panel panel2;
        private Label lblNombreEmprunts;
        private Label lblStatEmprunts;
        private Panel panel3;
        private Label label5;
        private Label lblStatCategories;
        private Label lblNombreAdherents;
        private Panel panelCategories;
    }
}
