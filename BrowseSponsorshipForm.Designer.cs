using Guna.UI2.WinForms;

namespace nascon
{
    partial class BrowseSponsorshipForm
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            gridSponsorshipPackages = new Guna2DataGridView();
            btnSelectPackage = new Guna2Button();
            ((System.ComponentModel.ISupportInitialize)gridSponsorshipPackages).BeginInit();
            SuspendLayout();
            // 
            // gridSponsorshipPackages
            // 
            gridSponsorshipPackages.AllowUserToAddRows = false;
            gridSponsorshipPackages.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            gridSponsorshipPackages.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            gridSponsorshipPackages.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridSponsorshipPackages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            gridSponsorshipPackages.DefaultCellStyle = dataGridViewCellStyle3;
            gridSponsorshipPackages.GridColor = Color.FromArgb(231, 229, 255);
            gridSponsorshipPackages.Location = new Point(20, 20);
            gridSponsorshipPackages.Name = "gridSponsorshipPackages";
            gridSponsorshipPackages.ReadOnly = true;
            gridSponsorshipPackages.RowHeadersVisible = false;
            gridSponsorshipPackages.RowHeadersWidth = 51;
            gridSponsorshipPackages.Size = new Size(500, 250);
            gridSponsorshipPackages.TabIndex = 0;
            gridSponsorshipPackages.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            gridSponsorshipPackages.ThemeStyle.AlternatingRowsStyle.Font = null;
            gridSponsorshipPackages.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            gridSponsorshipPackages.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            gridSponsorshipPackages.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            gridSponsorshipPackages.ThemeStyle.BackColor = Color.White;
            gridSponsorshipPackages.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSponsorshipPackages.ThemeStyle.HeaderStyle.Height = 4;
            gridSponsorshipPackages.ThemeStyle.ReadOnly = true;
            gridSponsorshipPackages.ThemeStyle.RowsStyle.BackColor = Color.White;
            gridSponsorshipPackages.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridSponsorshipPackages.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            gridSponsorshipPackages.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            gridSponsorshipPackages.ThemeStyle.RowsStyle.Height = 25;
            gridSponsorshipPackages.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            gridSponsorshipPackages.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            gridSponsorshipPackages.CellContentClick += gridSponsorshipPackages_CellContentClick;
            // 
            // btnSelectPackage
            // 
            btnSelectPackage.CustomizableEdges = customizableEdges1;
            btnSelectPackage.Font = new Font("Segoe UI", 9F);
            btnSelectPackage.ForeColor = Color.White;
            btnSelectPackage.Location = new Point(200, 300);
            btnSelectPackage.Name = "btnSelectPackage";
            btnSelectPackage.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSelectPackage.Size = new Size(150, 40);
            btnSelectPackage.TabIndex = 1;
            btnSelectPackage.Text = "Select Package";
            btnSelectPackage.Click += btnSelectPackage_Click;
            // 
            // BrowseSponsorshipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gridSponsorshipPackages);
            Controls.Add(btnSelectPackage);
            Name = "BrowseSponsorshipForm";
            Size = new Size(600, 400);
            ((System.ComponentModel.ISupportInitialize)gridSponsorshipPackages).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
