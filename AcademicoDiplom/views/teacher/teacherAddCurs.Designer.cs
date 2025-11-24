namespace AcademicoDiplom.views.teacher
{
    partial class teacherAddCurs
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
            nameTextbox = new TextBox();
            objTextbox = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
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
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(nameTextbox);
            panel1.Controls.Add(objTextbox);
            panel1.Location = new Point(26, 168);
            panel1.Name = "panel1";
            panel1.Size = new Size(318, 331);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(224, 224, 224);
            label3.Location = new Point(26, 161);
            label3.Name = "label3";
            label3.Size = new Size(120, 15);
            label3.TabIndex = 3;
            label3.Text = "Кесте түрін қосыңыз";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(26, 91);
            label2.Name = "label2";
            label2.Size = new Size(131, 15);
            label2.TabIndex = 3;
            label2.Text = "Топтың атын жазыңыз";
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
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(78, 27);
            label1.Name = "label1";
            label1.Size = new Size(156, 40);
            label1.TabIndex = 1;
            label1.Text = "Кесте қосу";
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.DarkCyan;
            button2.Location = new Point(26, 99);
            button2.Name = "button2";
            button2.Size = new Size(44, 63);
            button2.TabIndex = 14;
            button2.Text = "<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // teacherAddCurs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(button2);
            Controls.Add(panel1);
            Name = "teacherAddCurs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "teacherAddCurs";
            Load += teacherAddCurs_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox nameTextbox;
        private TextBox objTextbox;
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Button button1;
        private Label label1;
        private Button button2;
    }
}