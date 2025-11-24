namespace AcademicoDiplom
{
    partial class registerForm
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
            label4 = new Label();
            button1 = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            passwordTextBox = new TextBox();
            usernameTextBox = new TextBox();
            iinTextBox = new TextBox();
            label5 = new Label();
            label6 = new Label();
            confirm = new TextBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(99, 505);
            label4.Name = "label4";
            label4.Size = new Size(111, 15);
            label4.TabIndex = 13;
            label4.Text = "Менде аккаунт бар";
            label4.Click += label4_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderColor = Color.White;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(39, 435);
            button1.Name = "button1";
            button1.Size = new Size(236, 51);
            button1.TabIndex = 12;
            button1.Text = "REGISTER";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(29, 42);
            label3.Name = "label3";
            label3.Size = new Size(265, 50);
            label3.TabIndex = 11;
            label3.Text = "REGISTRATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(39, 273);
            label2.Name = "label2";
            label2.Size = new Size(188, 21);
            label2.TabIndex = 10;
            label2.Text = "Жаңа құпия-сөз енгізіңіз";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(39, 192);
            label1.Name = "label1";
            label1.Size = new Size(130, 21);
            label1.TabIndex = 9;
            label1.Text = "Логинді енгізіңіз";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            passwordTextBox.Location = new Point(39, 297);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(236, 36);
            passwordTextBox.TabIndex = 8;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            usernameTextBox.Location = new Point(39, 216);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(236, 36);
            usernameTextBox.TabIndex = 7;
            // 
            // iinTextBox
            // 
            iinTextBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            iinTextBox.Location = new Point(39, 143);
            iinTextBox.Name = "iinTextBox";
            iinTextBox.Size = new Size(236, 36);
            iinTextBox.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(39, 119);
            label5.Name = "label5";
            label5.Size = new Size(127, 21);
            label5.TabIndex = 9;
            label5.Text = "ЖСН-ді енгізіңіз";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label6.ForeColor = Color.White;
            label6.Location = new Point(39, 352);
            label6.Name = "label6";
            label6.Size = new Size(155, 21);
            label6.TabIndex = 15;
            label6.Text = "Құпия-сөзді тексеру";
            // 
            // confirm
            // 
            confirm.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            confirm.Location = new Point(39, 376);
            confirm.Name = "confirm";
            confirm.PasswordChar = '*';
            confirm.Size = new Size(236, 36);
            confirm.TabIndex = 14;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(confirm);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(passwordTextBox);
            panel1.Controls.Add(iinTextBox);
            panel1.Controls.Add(usernameTextBox);
            panel1.Location = new Point(29, 33);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 594);
            panel1.TabIndex = 16;
            panel1.Paint += panel1_Paint;
            // 
            // registerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 666);
            Controls.Add(panel1);
            ForeColor = Color.White;
            Name = "registerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "registerForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label4;
        private Button button1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox passwordTextBox;
        private TextBox usernameTextBox;
        private TextBox iinTextBox;
        private Label label5;
        private Label label6;
        private TextBox confirm;
        private Panel panel1;
    }
}