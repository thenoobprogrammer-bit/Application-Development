namespace _049_TALAUE_EMERSONJR_FACT2
{
    partial class frmHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHome));
            txtFurnitureFieldName = new TextBox();
            txtNetWeight = new TextBox();
            cmbWoodType = new ComboBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            ts_btnSave = new ToolStripButton();
            ts_btnReload = new ToolStripButton();
            ts_btnEdit = new ToolStripButton();
            ts_btnDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            ts_btnSearch = new ToolStripButton();
            ts_txtSearch = new ToolStripTextBox();
            dgvWoodRecords = new DataGridView();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWoodRecords).BeginInit();
            SuspendLayout();
            // 
            // txtFurnitureFieldName
            // 
            txtFurnitureFieldName.Location = new Point(12, 343);
            txtFurnitureFieldName.Name = "txtFurnitureFieldName";
            txtFurnitureFieldName.PlaceholderText = "Furniture Fields Name";
            txtFurnitureFieldName.Size = new Size(173, 23);
            txtFurnitureFieldName.TabIndex = 1;
            // 
            // txtNetWeight
            // 
            txtNetWeight.Location = new Point(191, 343);
            txtNetWeight.Name = "txtNetWeight";
            txtNetWeight.PlaceholderText = "Net Weight";
            txtNetWeight.Size = new Size(173, 23);
            txtNetWeight.TabIndex = 1;
            // 
            // cmbWoodType
            // 
            cmbWoodType.FormattingEnabled = true;
            cmbWoodType.Items.AddRange(new object[] { "Gmelina (White Teak)", "Palochina", "Lauan", "Mahogany", "Molave", "Narra", "Kamagong" });
            cmbWoodType.Location = new Point(370, 343);
            cmbWoodType.Name = "cmbWoodType";
            cmbWoodType.Size = new Size(173, 23);
            cmbWoodType.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(555, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(98, 22);
            newToolStripMenuItem.Text = "&New";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(98, 22);
            exitToolStripMenuItem.Text = "&Exit";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { ts_btnSave, ts_btnReload, ts_btnEdit, ts_btnDelete, toolStripSeparator1, ts_btnSearch, ts_txtSearch });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(555, 25);
            toolStrip1.TabIndex = 4;
            toolStrip1.Text = "toolStrip1";
            // 
            // ts_btnSave
            // 
            ts_btnSave.Image = (Image)resources.GetObject("ts_btnSave.Image");
            ts_btnSave.ImageTransparentColor = Color.Magenta;
            ts_btnSave.Name = "ts_btnSave";
            ts_btnSave.Size = new Size(51, 22);
            ts_btnSave.Text = "Save";
            ts_btnSave.Click += ts_btnSave_Click;
            // 
            // ts_btnReload
            // 
            ts_btnReload.Image = (Image)resources.GetObject("ts_btnReload.Image");
            ts_btnReload.ImageTransparentColor = Color.Magenta;
            ts_btnReload.Name = "ts_btnReload";
            ts_btnReload.Size = new Size(63, 22);
            ts_btnReload.Text = "Reload";
            ts_btnReload.Click += ts_btnReload_Click;
            // 
            // ts_btnEdit
            // 
            ts_btnEdit.Image = (Image)resources.GetObject("ts_btnEdit.Image");
            ts_btnEdit.ImageTransparentColor = Color.Magenta;
            ts_btnEdit.Name = "ts_btnEdit";
            ts_btnEdit.Size = new Size(47, 22);
            ts_btnEdit.Text = "Edit";
            ts_btnEdit.Click += ts_btnEdit_Click;
            // 
            // ts_btnDelete
            // 
            ts_btnDelete.Image = (Image)resources.GetObject("ts_btnDelete.Image");
            ts_btnDelete.ImageTransparentColor = Color.Magenta;
            ts_btnDelete.Name = "ts_btnDelete";
            ts_btnDelete.Size = new Size(60, 22);
            ts_btnDelete.Text = "Delete";
            ts_btnDelete.Click += ts_btnDelete_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // ts_btnSearch
            // 
            ts_btnSearch.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ts_btnSearch.Image = (Image)resources.GetObject("ts_btnSearch.Image");
            ts_btnSearch.ImageTransparentColor = Color.Magenta;
            ts_btnSearch.Name = "ts_btnSearch";
            ts_btnSearch.Size = new Size(23, 22);
            ts_btnSearch.Text = "Search";
            ts_btnSearch.Click += ts_btnSearch_Click;
            // 
            // ts_txtSearch
            // 
            ts_txtSearch.BorderStyle = BorderStyle.FixedSingle;
            ts_txtSearch.Name = "ts_txtSearch";
            ts_txtSearch.Size = new Size(100, 25);
            ts_txtSearch.ToolTipText = "Search";
            // 
            // dgvWoodRecords
            // 
            dgvWoodRecords.AllowUserToAddRows = false;
            dgvWoodRecords.AllowUserToDeleteRows = false;
            dgvWoodRecords.AllowUserToOrderColumns = true;
            dgvWoodRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWoodRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWoodRecords.Location = new Point(12, 52);
            dgvWoodRecords.MultiSelect = false;
            dgvWoodRecords.Name = "dgvWoodRecords";
            dgvWoodRecords.ReadOnly = true;
            dgvWoodRecords.RowHeadersVisible = false;
            dgvWoodRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWoodRecords.Size = new Size(531, 285);
            dgvWoodRecords.TabIndex = 5;
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 376);
            Controls.Add(dgvWoodRecords);
            Controls.Add(toolStrip1);
            Controls.Add(cmbWoodType);
            Controls.Add(txtNetWeight);
            Controls.Add(txtFurnitureFieldName);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "frmHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += frmHome_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWoodRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtFurnitureFieldName;
        private TextBox txtNetWeight;
        private ComboBox cmbWoodType;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton ts_btnSave;
        private ToolStripButton ts_btnReload;
        private ToolStripButton ts_btnEdit;
        private ToolStripButton ts_btnDelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton ts_btnSearch;
        private ToolStripTextBox ts_txtSearch;
        private DataGridView dgvWoodRecords;
    }
}
