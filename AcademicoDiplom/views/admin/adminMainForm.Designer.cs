namespace AcademicoDiplom.views.admin
{
    partial class adminMainForm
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
            dataGridView1 = new DataGridView();
            panel6 = new Panel();
            studentTextbox = new ComboBox();
            teacherTextbox = new ComboBox();
            adminTextbox = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            ClearBtn = new Button();
            updateButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            passwordTextbox = new TextBox();
            usernameTextbox = new TextBox();
            iinTextbox = new TextBox();
            idTextBox = new TextBox();
            allButton = new Button();
            teacheButton = new Button();
            studentButton = new Button();
            searchTextbox = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel5 = new Panel();
            label5 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 97);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(349, 239);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightGray;
            panel6.Controls.Add(studentTextbox);
            panel6.Controls.Add(teacherTextbox);
            panel6.Controls.Add(adminTextbox);
            panel6.Controls.Add(label12);
            panel6.Controls.Add(label11);
            panel6.Controls.Add(label10);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(ClearBtn);
            panel6.Controls.Add(updateButton);
            panel6.Controls.Add(saveButton);
            panel6.Controls.Add(deleteButton);
            panel6.Controls.Add(passwordTextbox);
            panel6.Controls.Add(usernameTextbox);
            panel6.Controls.Add(iinTextbox);
            panel6.Controls.Add(idTextBox);
            panel6.Location = new Point(12, 355);
            panel6.Name = "panel6";
            panel6.Size = new Size(349, 334);
            panel6.TabIndex = 2;
            // 
            // studentTextbox
            // 
            studentTextbox.FormattingEnabled = true;
            studentTextbox.Items.AddRange(new object[] { "true", "false" });
            studentTextbox.Location = new Point(13, 289);
            studentTextbox.Name = "studentTextbox";
            studentTextbox.Size = new Size(180, 23);
            studentTextbox.TabIndex = 3;
            // 
            // teacherTextbox
            // 
            teacherTextbox.FormattingEnabled = true;
            teacherTextbox.Items.AddRange(new object[] { "true", "false" });
            teacherTextbox.Location = new Point(14, 245);
            teacherTextbox.Name = "teacherTextbox";
            teacherTextbox.Size = new Size(180, 23);
            teacherTextbox.TabIndex = 3;
            // 
            // adminTextbox
            // 
            adminTextbox.FormattingEnabled = true;
            adminTextbox.Items.AddRange(new object[] { "true", "false" });
            adminTextbox.Location = new Point(16, 205);
            adminTextbox.Name = "adminTextbox";
            adminTextbox.Size = new Size(180, 23);
            adminTextbox.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(14, 271);
            label12.Name = "label12";
            label12.Size = new Size(50, 15);
            label12.TabIndex = 2;
            label12.Text = "Студент";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(14, 228);
            label11.Name = "label11";
            label11.Size = new Size(54, 15);
            label11.TabIndex = 2;
            label11.Text = "Мұғалім";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(14, 184);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 2;
            label10.Text = "Админ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 140);
            label9.Name = "label9";
            label9.Size = new Size(58, 15);
            label9.TabIndex = 2;
            label9.Text = "Құпиясөз";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 98);
            label8.Name = "label8";
            label8.Size = new Size(41, 15);
            label8.TabIndex = 2;
            label8.Text = "Логин";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ImageAlign = ContentAlignment.BottomCenter;
            label7.Location = new Point(14, 55);
            label7.Name = "label7";
            label7.Size = new Size(35, 15);
            label7.TabIndex = 2;
            label7.Text = "ЖСН";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 11);
            label6.Name = "label6";
            label6.Size = new Size(17, 15);
            label6.TabIndex = 2;
            label6.Text = "Id";
            // 
            // ClearBtn
            // 
            ClearBtn.BackColor = Color.White;
            ClearBtn.FlatStyle = FlatStyle.Flat;
            ClearBtn.Location = new Point(216, 34);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(115, 37);
            ClearBtn.TabIndex = 1;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = false;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // updateButton
            // 
            updateButton.BackColor = Color.White;
            updateButton.FlatStyle = FlatStyle.Flat;
            updateButton.Location = new Point(216, 192);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(115, 37);
            updateButton.TabIndex = 1;
            updateButton.Text = "UPDATE";
            updateButton.UseVisualStyleBackColor = false;
            updateButton.Click += updateButton_Click;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.White;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Location = new Point(216, 139);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(115, 37);
            saveButton.TabIndex = 1;
            saveButton.Text = "SAVE";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.White;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Location = new Point(216, 86);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(115, 37);
            deleteButton.TabIndex = 1;
            deleteButton.Text = "DELETE";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // passwordTextbox
            // 
            passwordTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            passwordTextbox.Location = new Point(13, 157);
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.PasswordChar = '*';
            passwordTextbox.Size = new Size(183, 23);
            passwordTextbox.TabIndex = 0;
            // 
            // usernameTextbox
            // 
            usernameTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            usernameTextbox.Location = new Point(13, 115);
            usernameTextbox.Name = "usernameTextbox";
            usernameTextbox.Size = new Size(183, 23);
            usernameTextbox.TabIndex = 0;
            // 
            // iinTextbox
            // 
            iinTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            iinTextbox.Location = new Point(13, 72);
            iinTextbox.Name = "iinTextbox";
            iinTextbox.Size = new Size(183, 23);
            iinTextbox.TabIndex = 0;
            // 
            // idTextBox
            // 
            idTextBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            idTextBox.Location = new Point(13, 28);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(183, 23);
            idTextBox.TabIndex = 0;
            // 
            // allButton
            // 
            allButton.BackColor = Color.White;
            allButton.FlatStyle = FlatStyle.Flat;
            allButton.Location = new Point(12, 68);
            allButton.Name = "allButton";
            allButton.Size = new Size(71, 23);
            allButton.TabIndex = 3;
            allButton.Text = "Барлығы";
            allButton.UseVisualStyleBackColor = false;
            allButton.Click += allButton_Click;
            // 
            // teacheButton
            // 
            teacheButton.BackColor = Color.White;
            teacheButton.FlatStyle = FlatStyle.Flat;
            teacheButton.Location = new Point(89, 68);
            teacheButton.Name = "teacheButton";
            teacheButton.Size = new Size(67, 23);
            teacheButton.TabIndex = 3;
            teacheButton.Text = "Мұғалім";
            teacheButton.UseVisualStyleBackColor = false;
            teacheButton.Click += teacheButton_Click;
            // 
            // studentButton
            // 
            studentButton.BackColor = Color.White;
            studentButton.FlatStyle = FlatStyle.Flat;
            studentButton.Location = new Point(162, 68);
            studentButton.Name = "studentButton";
            studentButton.Size = new Size(68, 23);
            studentButton.TabIndex = 3;
            studentButton.Text = "Студент";
            studentButton.UseVisualStyleBackColor = false;
            studentButton.Click += studentButton_Click;
            // 
            // searchTextbox
            // 
            searchTextbox.Location = new Point(243, 68);
            searchTextbox.Name = "searchTextbox";
            searchTextbox.PlaceholderText = "search";
            searchTextbox.Size = new Size(118, 23);
            searchTextbox.TabIndex = 4;
            searchTextbox.TextChanged += textBox1_TextChanged;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Silver;
            panel5.Controls.Add(label5);
            panel5.Location = new Point(243, 0);
            panel5.Margin = new Padding(0);
            panel5.Name = "panel5";
            panel5.Size = new Size(130, 48);
            panel5.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(3, 9);
            label5.Name = "label5";
            label5.Size = new Size(125, 30);
            label5.TabIndex = 1;
            label5.Text = "Іс-шаралар";
            label5.Click += label5_Click_1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Silver;
            panel3.Controls.Add(label3);
            panel3.Location = new Point(103, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            panel3.Size = new Size(140, 48);
            panel3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(18, 9);
            label3.Name = "label3";
            label3.Size = new Size(107, 30);
            label3.TabIndex = 1;
            label3.Text = "Сұраулар";
            label3.Click += label3_Click_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Controls.Add(label2);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(103, 48);
            panel2.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(18, 9);
            label2.Name = "label2";
            label2.Size = new Size(65, 30);
            label2.TabIndex = 1;
            label2.Text = "Users";
            // 
            // adminMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(searchTextbox);
            Controls.Add(studentButton);
            Controls.Add(teacheButton);
            Controls.Add(allButton);
            Controls.Add(panel6);
            Controls.Add(dataGridView1);
            Name = "adminMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "  ";
            Load += adminMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView1;
        private Panel panel6;
        private TextBox idTextBox;
        private Button ClearBtn;
        private Button updateButton;
        private Button saveButton;
        private Button deleteButton;
        private Label label13;
        private Label label12;
        private Label label11;
        private TextBox passwordTextbox;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox usernameTextbox;
        private Label label6;
        private TextBox textBox8;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox iinTextbox;
        private Button allButton;
        private Button teacheButton;
        private Button studentButton;
        private TextBox searchTextbox;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox studentTextbox;
        private ComboBox teacherTextbox;
        private ComboBox adminTextbox;
        private Panel panel5;
        private Label label5;
        private Panel panel3;
        private Label label3;
        private Panel panel2;
        private Label label2;
    }
}