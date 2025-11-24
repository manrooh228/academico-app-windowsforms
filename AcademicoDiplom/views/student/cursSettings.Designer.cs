namespace AcademicoDiplom.views.student
{
    partial class cursSettings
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
            label2 = new Label();
            panel8 = new Panel();
            label8 = new Label();
            panel7 = new Panel();
            label7 = new Label();
            panel1.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(373, 48);
            panel1.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(7, 1);
            label2.Name = "label2";
            label2.Size = new Size(39, 41);
            label2.TabIndex = 1;
            label2.Text = "<";
            label2.Click += label2_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.White;
            panel8.BorderStyle = BorderStyle.FixedSingle;
            panel8.Controls.Add(label8);
            panel8.Location = new Point(12, 159);
            panel8.Name = "panel8";
            panel8.Size = new Size(349, 64);
            panel8.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label8.ForeColor = Color.FromArgb(192, 0, 0);
            label8.Location = new Point(12, 18);
            label8.Name = "label8";
            label8.Size = new Size(140, 25);
            label8.TabIndex = 0;
            label8.Text = "Курстан шығу";
            label8.Click += label8_Click;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(label7);
            panel7.Location = new Point(12, 80);
            panel7.Name = "panel7";
            panel7.Size = new Size(349, 64);
            panel7.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(12, 18);
            label7.Name = "label7";
            label7.Size = new Size(116, 25);
            label7.TabIndex = 0;
            label7.Text = "Студенттер";
            label7.Click += label7_Click;
            // 
            // cursSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 716);
            Controls.Add(panel8);
            Controls.Add(panel7);
            Controls.Add(panel1);
            Name = "cursSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Load += cursSettings_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Panel panel8;
        private Label label8;
        private Panel panel7;
        private Label label7;
    }
}