namespace AcademicoDiplom.views.teacher
{
    partial class addLesson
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
            label4 = new Label();
            label2 = new Label();
            button1 = new Button();
            label1 = new Label();
            dateTimePicker1 = new TextBox();
            nameTextbox = new TextBox();
            objTextbox = new TextBox();
            label5 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(nameTextbox);
            panel1.Controls.Add(objTextbox);
            panel1.Location = new Point(27, 200);
            panel1.Name = "panel1";
            panel1.Size = new Size(318, 374);
            panel1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(224, 224, 224);
            label3.Location = new Point(22, 220);
            label3.Name = "label3";
            label3.Size = new Size(211, 15);
            label3.TabIndex = 3;
            label3.Text = "Сабаққа арналған қосымша мәлімет";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(224, 224, 224);
            label4.Location = new Point(22, 83);
            label4.Name = "label4";
            label4.Size = new Size(102, 15);
            label4.TabIndex = 3;
            label4.Text = "Сабақтың датасы";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(22, 150);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 3;
            label2.Text = "Сабақтың атауы";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.DarkCyan;
            button1.Location = new Point(58, 298);
            button1.Name = "button1";
            button1.Size = new Size(196, 41);
            button1.TabIndex = 2;
            button1.Text = "Қосу";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(78, 22);
            label1.Name = "label1";
            label1.Size = new Size(164, 40);
            label1.TabIndex = 1;
            label1.Text = "Сабақ қосу";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePicker1.Location = new Point(22, 105);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(274, 35);
            dateTimePicker1.TabIndex = 0;
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextbox.Location = new Point(22, 174);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(274, 35);
            nameTextbox.TabIndex = 0;
            // 
            // objTextbox
            // 
            objTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            objTextbox.Location = new Point(22, 238);
            objTextbox.Name = "objTextbox";
            objTextbox.Size = new Size(274, 35);
            objTextbox.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(27, 133);
            label5.Name = "label5";
            label5.Size = new Size(37, 40);
            label5.TabIndex = 1;
            label5.Text = "<";
            label5.Click += label5_Click;
            // 
            // addLesson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(panel1);
            Controls.Add(label5);
            Name = "addLesson";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "addLesson";
            Load += addLesson_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label2;
        private Button button1;
        private Label label1;
        private TextBox nameTextbox;
        private TextBox objTextbox;
        private Label label4;
        private TextBox dateTimePicker1;
        private Label label5;
    }
}