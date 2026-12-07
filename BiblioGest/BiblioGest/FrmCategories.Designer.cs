using System;
using System.Drawing;
using System.Windows.Forms;

namespace BiblioGest
{
    partial class FrmCategories
    {
        private System.ComponentModel.IContainer components = null;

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
            lblNom = new Label();
            txtNomCategorie = new TextBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.BackColor = Color.Cyan;
            lblNom.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNom.Location = new Point(84, 24);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(203, 25);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom de la catégorie :";
            // 
            // txtNomCategorie
            // 
            txtNomCategorie.Location = new Point(336, 21);
            txtNomCategorie.Name = "txtNomCategorie";
            txtNomCategorie.Size = new Size(250, 31);
            txtNomCategorie.TabIndex = 1;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.ForestGreen;
            btnAjouter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(31, 99);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.Gold;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(201, 99);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(112, 34);
            btnModifier.TabIndex = 3;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.Red;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(386, 99);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 34);
            btnSupprimer.TabIndex = 4;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.BackColor = Color.Blue;
            btnVider.ForeColor = Color.White;
            btnVider.Location = new Point(573, 99);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(112, 34);
            btnVider.TabIndex = 5;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = false;
            btnVider.Click += btnVider_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(162, 190);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 62;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(450, 225);
            dgvCategories.TabIndex = 6;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // FrmCategories
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvCategories);
            Controls.Add(btnVider);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(txtNomCategorie);
            Controls.Add(lblNom);
            Name = "FrmCategories";
            Text = "Gestion des catégories";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNom;
        private TextBox txtNomCategorie;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnVider;
        private DataGridView dgvCategories;
    }
}