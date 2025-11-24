namespace AcademicoDiplom.views.teacher
{
    partial class addSubjectForm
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
            label2 = new Label();
            button1 = new Button();
            label1 = new Label();
            nameTextbox = new TextBox();
            objTextbox = new TextBox();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(nameTextbox);
            panel1.Controls.Add(objTextbox);
            panel1.Location = new Point(27, 192);
            panel1.Name = "panel1";
            panel1.Size = new Size(318, 331);
            panel1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(224, 224, 224);
            label3.Location = new Point(26, 161);
            label3.Name = "label3";
            label3.Size = new Size(129, 15);
            label3.TabIndex = 3;
            label3.Text = "Пәннің түрін қосыңыз";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(26, 97);
            label2.Name = "label2";
            label2.Size = new Size(123, 15);
            label2.TabIndex = 3;
            label2.Text = "Пәннің атың енгізініз";
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.DarkCyan;
            button1.Location = new Point(64, 249);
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
            label1.Location = new Point(94, 31);
            label1.Name = "label1";
            label1.Size = new Size(137, 40);
            label1.TabIndex = 1;
            label1.Text = "Пән қосу";
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextbox.Location = new Point(26, 115);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(274, 35);
            nameTextbox.TabIndex = 0;
            // 
            // objTextbox
            // 
            objTextbox.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            objTextbox.Location = new Point(26, 179);
            objTextbox.Name = "objTextbox";
            objTextbox.Size = new Size(274, 35);
            objTextbox.TabIndex = 0;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.DarkCyan;
            button2.Location = new Point(27, 123);
            button2.Name = "button2";
            button2.Size = new Size(44, 63);
            button2.TabIndex = 13;
            button2.Text = "<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // addSubjectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(button2);
            Controls.Add(panel1);
            Name = "addSubjectForm";
            Text = "addSubjectForm";
            Load += addSubjectForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label2;
        private Button button1;
        private Label label1;
        private TextBox nameTextbox;
        private TextBox objTextbox;
        private Button button2;
    }
}