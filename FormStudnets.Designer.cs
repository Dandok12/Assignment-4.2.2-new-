namespace Assignment_4._2._2__new_
{
    partial class FormStudents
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
            dgvStudents = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            nudGPA = new NumericUpDown();
            txtStudentId = new TextBox();
            txtStudentName = new TextBox();
            btnAdd = new Button();
            btnSaveTop = new Button();
            btnClear = new Button();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGPA).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Dock = DockStyle.Top;
            dgvStudents.Location = new Point(0, 0);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(800, 220);
            dgvStudents.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 19);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 1;
            label1.Text = "Student ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(184, 19);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 2;
            label2.Text = "Student Name";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(384, 19);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 3;
            label3.Text = "GPA";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudGPA);
            groupBox1.Controls.Add(txtStudentId);
            groupBox1.Controls.Add(txtStudentName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(28, 241);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(598, 151);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // nudGPA
            // 
            nudGPA.AccessibleDescription = "nudGPA";
            nudGPA.DecimalPlaces = 2;
            nudGPA.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudGPA.Location = new Point(384, 46);
            nudGPA.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudGPA.Name = "nudGPA";
            nudGPA.Size = new Size(120, 23);
            nudGPA.TabIndex = 7;
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(20, 46);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(100, 23);
            txtStudentId.TabIndex = 6;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(184, 46);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(100, 23);
            txtStudentName.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(632, 256);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(156, 23);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSaveTop
            // 
            btnSaveTop.Location = new Point(632, 285);
            btnSaveTop.Name = "btnSaveTop";
            btnSaveTop.Size = new Size(156, 23);
            btnSaveTop.TabIndex = 9;
            btnSaveTop.Text = "Save Top Student";
            btnSaveTop.UseVisualStyleBackColor = true;
            btnSaveTop.Click += btnSaveTop_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(632, 314);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(156, 23);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(34, 406);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(114, 32);
            btnLogout.TabIndex = 11;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormStudents
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnClear);
            Controls.Add(groupBox1);
            Controls.Add(btnSaveTop);
            Controls.Add(dgvStudents);
            Controls.Add(btnAdd);
            Name = "FormStudents";
            Text = "Students";
            Load += FormStudents_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGPA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStudents;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private NumericUpDown nudGPA;
        private TextBox txtStudentId;
        private TextBox txtStudentName;
        private Button btnAdd;
        private Button btnSaveTop;
        private Button btnClear;
        private Button btnLogout;
    }
}