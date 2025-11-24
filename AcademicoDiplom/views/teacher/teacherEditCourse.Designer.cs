namespace AcademicoDiplom.views.teacher
{
    partial class teacherEditCourse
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
            panel1 = new Panel();
            label3 = new Label();
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            nameTextbox = new TextBox();
            backLabel = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(nameTextbox);
            panel1.Location = new Point(25, 172);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 343);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(66, 23);
            label3.Name = "label3";
            label3.Size = new Size(171, 30);
            label3.TabIndex = 4;
            label3.Text = "Кестені өзгерту";
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.Red;
            button2.Location = new Point(54, 261);
            button2.Name = "button2";
            button2.Size = new Size(196, 41);
            button2.TabIndex = 3;
            button2.Text = "Өшіру";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.DarkCyan;
            button1.Location = new Point(54, 214);
            button1.Name = "button1";
            button1.Size = new Size(196, 41);
            button1.TabIndex = 3;
            button1.Text = "Өзгерту";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(21, 90);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 1;
            label2.Text = "Бағдарлама аты";
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextbox.Location = new Point(21, 111);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(271, 29);
            nameTextbox.TabIndex = 0;
            // 
            // backLabel
            // 
            backLabel.AutoSize = true;
            backLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point);
            backLabel.ForeColor = Color.DarkCyan;
            backLabel.Location = new Point(12, 112);
            backLabel.Name = "backLabel";
            backLabel.Size = new Size(44, 47);
            backLabel.TabIndex = 2;
            backLabel.Text = "<";
            backLabel.Click += backLabel_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(21, 168);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(271, 29);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(224, 224, 224);
            label1.Location = new Point(21, 147);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 1;
            label1.Text = "Бағдарлама түрі";
            // 
            // teacherEditCourse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 716);
            Controls.Add(backLabel);
            Controls.Add(panel1);
            Name = "teacherEditCourse";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "teacherEditCourse";
            Load += teacherEditCourse_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Label label2;
        private TextBox nameTextbox;
        private Button button2;
        private Button button1;
        private Label label3;
        private Label backLabel;
        private Label label1;
        private TextBox textBox1;
    }
}