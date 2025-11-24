namespace AcademicoDiplom.views.student
{
    partial class studentCourseForm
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
            label2 = new Label();
            label1 = new Label();
            panelContainer = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(373, 48);
            panel1.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(236, 16);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "search";
            textBox1.Size = new Size(125, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 1);
            label2.Name = "label2";
            label2.Size = new Size(39, 41);
            label2.TabIndex = 1;
            label2.Text = "<";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(46, 14);
            label1.Name = "label1";
            label1.Size = new Size(184, 21);
            label1.TabIndex = 1;
            label1.Text = "Барлық программалар";
            // 
            // panelContainer
            // 
            panelContainer.AutoScroll = true;
            panelContainer.Location = new Point(0, 45);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(373, 658);
            panelContainer.TabIndex = 13;
            panelContainer.Paint += panelContainer_Paint;
            // 
            // studentCourseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(panelContainer);
            Controls.Add(panel1);
            Name = "studentCourseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "studentCourseForm";
            Load += studentCourseForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private FlowLayoutPanel panelContainer;
    }
}