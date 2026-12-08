namespace _049_TALAUE_EMERSONJR_FACT1
{
    partial class frmUpdate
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
            groupBox1 = new GroupBox();
            radFemale = new RadioButton();
            radMale = new RadioButton();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtLName = new TextBox();
            label2 = new Label();
            txtFName = new TextBox();
            label1 = new Label();
            label5 = new Label();
            txtID = new TextBox();
            btnSave = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radFemale);
            groupBox1.Controls.Add(radMale);
            groupBox1.Location = new Point(23, 264);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(202, 71);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
            // 
            // radFemale
            // 
            radFemale.AutoSize = true;
            radFemale.Location = new Point(113, 31);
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
            // txtAge
            // 
            txtAge.Location = new Point(60, 232);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(53, 23);
            txtAge.TabIndex = 8;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(23, 193);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(202, 23);
            txtAddress.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 235);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 4;
            label4.Text = "Age:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 175);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 5;
            label3.Text = "Address:";
            // 
            // txtLName
            // 
            txtLName.Location = new Point(23, 143);
            txtLName.Name = "txtLName";
            txtLName.Size = new Size(202, 23);
            txtLName.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 125);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 6;
            label2.Text = "Last Name:";
            // 
            // txtFName
            // 
            txtFName.Location = new Point(23, 93);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(202, 23);
            txtFName.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 75);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 7;
            label1.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 25);
            label5.Name = "label5";
            label5.Size = new Size(21, 15);
            label5.TabIndex = 7;
            label5.Text = "ID:";
            // 
            // txtID
            // 
            txtID.Location = new Point(23, 43);
            txtID.Name = "txtID";
            txtID.Size = new Size(202, 23);
            txtID.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(23, 341);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(202, 23);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save Record";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // frmUpdate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(251, 379);
            Controls.Add(btnSave);
            Controls.Add(groupBox1);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtLName);
            Controls.Add(label2);
            Controls.Add(txtID);
            Controls.Add(label5);
            Controls.Add(txtFName);
            Controls.Add(label1);
            Name = "frmUpdate";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "View Record/Update";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton radFemale;
        private RadioButton radMale;
        private TextBox txtAge;
        private TextBox txtAddress;
        private Label label4;
        private Label label3;
        private TextBox txtLName;
        private Label label2;
        private TextBox txtFName;
        private Label label1;
        private Label label5;
        private TextBox txtID;
        private Button btnSave;
    }
}