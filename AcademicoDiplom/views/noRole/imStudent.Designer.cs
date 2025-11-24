namespace AcademicoDiplom.views.noRole
{
    partial class imTeacher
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
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            numberTextbox = new TextBox();
            surnameTextbox = new TextBox();
            nameTextbox = new TextBox();
            label8 = new Label();
            status = new Label();
            statusCombo = new ComboBox();
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            grouptextBox = new TextBox();
            studytextBox = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(83, 29);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(69, 537);
            label2.Name = "label2";
            label2.Size = new Size(211, 15);
            label2.TabIndex = 0;
            label2.Text = "Мен өз таңдауымды өзгерткім келеді";
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(54, 467);
            button1.Name = "button1";
            button1.Size = new Size(234, 49);
            button1.TabIndex = 16;
            button1.Text = "Сұрау жберу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(15, 201);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 13;
            label5.Text = "Номері";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(15, 140);
            label4.Name = "label4";
            label4.Size = new Size(27, 15);
            label4.TabIndex = 14;
            label4.Text = "Тегі";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(15, 81);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 15;
            label3.Text = "Аты";
            // 
            // numberTextbox
            // 
            numberTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            numberTextbox.Location = new Point(15, 219);
            numberTextbox.Name = "numberTextbox";
            numberTextbox.Size = new Size(304, 35);
            numberTextbox.TabIndex = 8;
            // 
            // surnameTextbox
            // 
            surnameTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            surnameTextbox.Location = new Point(15, 158);
            surnameTextbox.Name = "surnameTextbox";
            surnameTextbox.Size = new Size(304, 35);
            surnameTextbox.TabIndex = 9;
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextbox.Location = new Point(15, 99);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(304, 35);
            nameTextbox.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label8.ForeColor = Color.White;
            label8.Location = new Point(15, 29);
            label8.Name = "label8";
            label8.Size = new Size(72, 32);
            label8.TabIndex = 6;
            label8.Text = "hello,";
            // 
            // status
            // 
            status.AutoSize = true;
            status.ForeColor = Color.White;
            status.Location = new Point(15, 267);
            status.Name = "status";
            status.Size = new Size(67, 15);
            status.TabIndex = 11;
            status.Text = "Мамандық";
            // 
            // statusCombo
            // 
            statusCombo.FormattingEnabled = true;
            statusCombo.Items.AddRange(new object[] { "5B070400 Есептеу техникасы және багдарламалык камтамасыз ету", "5B070300 Акпараттык жуйелер", "06120200 “Ақпараттық қауіпсіздік жүйелері”", "5B070200 Автоматтандыру жане баскару", "5B070500 Математикалык жане компьютерлик модельдеу", "4S07140906 «Техник-радиотехник»", "4S07161304 «Техник-механик»", "4S07140902 «Техник телекоммуникационных систем связи»", "4S07310403 «Техник-дизайнер»" });
            statusCombo.Location = new Point(15, 285);
            statusCombo.Name = "statusCombo";
            statusCombo.Size = new Size(304, 23);
            statusCombo.TabIndex = 17;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(statusCombo);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(status);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(grouptextBox);
            panel1.Controls.Add(studytextBox);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(numberTextbox);
            panel1.Controls.Add(surnameTextbox);
            panel1.Controls.Add(nameTextbox);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(20, 66);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 596);
            panel1.TabIndex = 18;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4" });
            comboBox1.Location = new Point(15, 341);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(85, 23);
            comboBox1.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(15, 323);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 11;
            label6.Text = "Курс";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(124, 323);
            label7.Name = "label7";
            label7.Size = new Size(46, 15);
            label7.TabIndex = 13;
            label7.Text = "Группа";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(15, 378);
            label9.Name = "label9";
            label9.Size = new Size(61, 15);
            label9.TabIndex = 13;
            label9.Text = "Оқу орны";
            // 
            // grouptextBox
            // 
            grouptextBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            grouptextBox.Location = new Point(124, 341);
            grouptextBox.Name = "grouptextBox";
            grouptextBox.Size = new Size(195, 23);
            grouptextBox.TabIndex = 8;
            // 
            // studytextBox
            // 
            studytextBox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            studytextBox.Location = new Point(15, 396);
            studytextBox.Name = "studytextBox";
            studytextBox.Size = new Size(304, 35);
            studytextBox.TabIndex = 8;
            // 
            // imTeacher
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(panel1);
            Name = "imTeacher";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "imStudent";
            Load += imTeacher_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox numberTextbox;
        private TextBox surnameTextbox;
        private TextBox nameTextbox;
        private Label label8;
        private Label status;
        private ComboBox statusCombo;
        private Panel panel1;
        private ComboBox comboBox1;
        private Label label6;
        private Label label7;
        private TextBox grouptextBox;
        private Label label9;
        private TextBox studytextBox;
    }
}