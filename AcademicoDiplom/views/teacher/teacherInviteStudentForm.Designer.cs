namespace AcademicoDiplom.views.teacher
{
    partial class teacherInviteStudentForm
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
            textBox1 = new TextBox();
            backLabel = new Label();
            label1 = new Label();
            panelContainer = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(backLabel);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(373, 48);
            panel1.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(248, 18);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "search";
            textBox1.Size = new Size(113, 23);
            textBox1.TabIndex = 12;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // backLabel
            // 
            backLabel.AutoSize = true;
            backLabel.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            backLabel.ForeColor = Color.White;
            backLabel.Location = new Point(3, 4);
            backLabel.Name = "backLabel";
            backLabel.Size = new Size(37, 40);
            backLabel.TabIndex = 11;
            backLabel.Text = "<";
            backLabel.Click += backLabel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(46, 9);
            label1.Name = "label1";
            label1.Size = new Size(189, 30);
            label1.TabIndex = 1;
            label1.Text = "Студентті шақыру";
            // 
            // panelContainer
            // 
            panelContainer.AutoScroll = true;
            panelContainer.Location = new Point(0, 47);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(373, 670);
            panelContainer.TabIndex = 17;
            panelContainer.Paint += panelContainer_Paint;
            // 
            // teacherInviteStudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 716);
            Controls.Add(panelContainer);
            Controls.Add(panel1);
            Name = "teacherInviteStudentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "teacherInviteStudentForm";
            Load += teacherInviteStudentForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label backLabel;
        private Label label1;
        private FlowLayoutPanel panelContainer;
        private TextBox textBox1;
    }
}