namespace _049_TALAUE_EMERSONJR_FACT1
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
            dgvRecords = new DataGridView();
            label1 = new Label();
            txtFName = new TextBox();
            label2 = new Label();
            txtLName = new TextBox();
            label3 = new Label();
            txtAddress = new TextBox();
            label4 = new Label();
            txtAge = new TextBox();
            groupBox1 = new GroupBox();
            radFemale = new RadioButton();
            radMale = new RadioButton();
            btnSave = new Button();
            btnView = new Button();
            btnReload = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AllowUserToOrderColumns = true;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.Location = new Point(12, 12);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(535, 260);
            dgvRecords.TabIndex = 0;
            dgvRecords.CellContentClick += dgvRecords_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(574, 12);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 1;
            label1.Text = "First Name:";
            // 
            // txtFName
            // 
            txtFName.Location = new Point(574, 30);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(180, 23);
            txtFName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(574, 62);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 1;
            label2.Text = "Last Name:";
            // 
            // txtLName
            // 
            txtLName.Location = new Point(574, 80);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(180, 23);
            txtLName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(574, 112);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 1;
            label3.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(574, 130);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(180, 23);
            txtAddress.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(574, 172);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 1;
            label4.Text = "Age:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(611, 169);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(53, 23);
            txtAge.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radFemale);
            groupBox1.Controls.Add(radMale);
            groupBox1.Location = new Point(574, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(180, 71);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(95, 31);
            radFemale.Name = "radFemale";
            radFemale.Size = new Size(63, 19);
            radFemale.TabIndex = 0;
            radFemale.TabStop = true;
            radFemale.Text = "Female";
            radFemale.UseVisualStyleBackColor = true;
            // 
            // radMale
            // 
            radMale.AutoSize = true;
            radMale.Location = new Point(28, 31);
            radMale.Name = "radMale";
            radMale.Size = new Size(51, 19);
            radMale.TabIndex = 0;
            radMale.TabStop = true;
            radMale.Text = "Male";
            radMale.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(574, 278);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(180, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(410, 278);
            btnView.Name = "btnView";
            btnView.Size = new Size(137, 23);
            btnView.TabIndex = 4;
            btnView.Text = "View Record/Update";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(12, 278);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(75, 23);
            btnReload.TabIndex = 4;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(779, 315);
            Controls.Add(btnReload);
            Controls.Add(btnView);
            Controls.Add(btnSave);
            Controls.Add(groupBox1);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtLName);
            Controls.Add(label2);
            Controls.Add(txtFName);
            Controls.Add(label1);
            Controls.Add(dgvRecords);
            Name = "frmHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += frmHome_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRecords;
        private Label label1;
        private TextBox txtFName;
        private Label label2;
        private TextBox txtLName;
        private Label label3;
        private TextBox txtAddress;
        private Label label4;
        private TextBox txtAge;
        private GroupBox groupBox1;
        private RadioButton radFemale;
        private RadioButton radMale;
        private Button btnSave;
        private Button btnView;
        private Button btnReload;
    }
}
