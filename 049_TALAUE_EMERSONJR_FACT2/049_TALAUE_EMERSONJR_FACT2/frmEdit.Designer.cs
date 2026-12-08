namespace _049_TALAUE_EMERSONJR_FACT2
{
    partial class frmEdit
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbWoodType = new ComboBox();
            txtNetWeight = new TextBox();
            txtFurnitureFieldName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // cmbWoodType
            // 
            cmbWoodType.FormattingEnabled = true;
            cmbWoodType.Items.AddRange(new object[] { "Gmelina (White Teak)", "Palochina", "Lauan", "Mahogany", "Molave", "Narra", "Kamagong" });
            cmbWoodType.Location = new Point(153, 70);
            cmbWoodType.Name = "cmbWoodType";
            cmbWoodType.Size = new Size(173, 23);
            cmbWoodType.TabIndex = 0;
            cmbWoodType.TabStop = false;
            // 
            // txtNetWeight
            // 
            txtNetWeight.Location = new Point(153, 41);
            txtNetWeight.Name = "txtNetWeight";
            txtNetWeight.PlaceholderText = "Net Weight";
            txtNetWeight.Size = new Size(173, 23);
            txtNetWeight.TabIndex = 0;
            txtNetWeight.TabStop = false;
            // 
            // txtFurnitureFieldName
            // 
            txtFurnitureFieldName.Location = new Point(153, 12);
            txtFurnitureFieldName.Name = "txtFurnitureFieldName";
            txtFurnitureFieldName.PlaceholderText = "Furniture Fields Name";
            txtFurnitureFieldName.Size = new Size(173, 23);
            txtFurnitureFieldName.TabIndex = 0;
            txtFurnitureFieldName.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 15);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 6;
            label1.Text = "Furniture Fields Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 44);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 6;
            label2.Text = "Net Weight:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 73);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 6;
            label3.Text = "Wood Type:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(241, 99);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 23);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(153, 99);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // frmEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(341, 132);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbWoodType);
            Controls.Add(txtNetWeight);
            Controls.Add(txtFurnitureFieldName);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbWoodType;
        private TextBox txtNetWeight;
        private TextBox txtFurnitureFieldName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSave;
        private Button btnCancel;
    }
}