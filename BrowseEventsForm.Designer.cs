using Guna.UI2.WinForms;

namespace nascon
{
    partial class BrowseEventsForm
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
        private Guna2ComboBox categoryDropdown;
        private Guna2DataGridView eventsGrid;
        private Guna2Button registerButton;


        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            categoryDropdown = new Guna2ComboBox();
            eventsGrid = new Guna2DataGridView();
            registerButton = new Guna2Button();
            ((System.ComponentModel.ISupportInitialize)eventsGrid).BeginInit();
            SuspendLayout();
            // 
            // categoryDropdown
            // 
            categoryDropdown.BackColor = Color.Transparent;
            categoryDropdown.CustomizableEdges = customizableEdges1;
            categoryDropdown.DrawMode = DrawMode.OwnerDrawFixed;
            categoryDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryDropdown.FocusedColor = Color.Empty;
            categoryDropdown.Font = new Font("Segoe UI", 10F);
            categoryDropdown.ForeColor = Color.FromArgb(68, 88, 112);
            categoryDropdown.ItemHeight = 30;
            categoryDropdown.Location = new Point(30, 20);
            categoryDropdown.Name = "categoryDropdown";
            categoryDropdown.ShadowDecoration.CustomizableEdges = customizableEdges2;
            categoryDropdown.Size = new Size(200, 36);
            categoryDropdown.TabIndex = 0;
            categoryDropdown.SelectedIndexChanged += categoryDropdown_SelectedIndexChanged;
            // 
            // eventsGrid
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            eventsGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            eventsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            eventsGrid.DefaultCellStyle = dataGridViewCellStyle3;
            eventsGrid.GridColor = Color.FromArgb(231, 229, 255);
            eventsGrid.Location = new Point(30, 70);
            eventsGrid.Name = "eventsGrid";
            eventsGrid.RowHeadersVisible = false;
            eventsGrid.Size = new Size(700, 300);
            eventsGrid.TabIndex = 1;
            eventsGrid.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            eventsGrid.ThemeStyle.AlternatingRowsStyle.Font = null;
            eventsGrid.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            eventsGrid.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            eventsGrid.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            eventsGrid.ThemeStyle.BackColor = Color.White;
            eventsGrid.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            eventsGrid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            eventsGrid.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            eventsGrid.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            eventsGrid.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            eventsGrid.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            eventsGrid.ThemeStyle.HeaderStyle.Height = 23;
            eventsGrid.ThemeStyle.ReadOnly = false;
            eventsGrid.ThemeStyle.RowsStyle.BackColor = Color.White;
            eventsGrid.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            eventsGrid.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            eventsGrid.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            eventsGrid.ThemeStyle.RowsStyle.Height = 25;
            eventsGrid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            eventsGrid.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            eventsGrid.CellContentClick += eventsGrid_CellContentClick;
            // 
            // registerButton
            // 
            registerButton.CustomizableEdges = customizableEdges3;
            registerButton.Font = new Font("Segoe UI", 9F);
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(30, 390);
            registerButton.Name = "registerButton";
            registerButton.ShadowDecoration.CustomizableEdges = customizableEdges4;
            registerButton.Size = new Size(150, 40);
            registerButton.TabIndex = 2;
            registerButton.Text = "Register";
            registerButton.Click += registerButton_Click;
            // 
            // BrowseEventsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(categoryDropdown);
            Controls.Add(eventsGrid);
            Controls.Add(registerButton);
            Name = "BrowseEventsForm";
            Load += BrowseEventsForm_Load;
            ((System.ComponentModel.ISupportInitialize)eventsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
