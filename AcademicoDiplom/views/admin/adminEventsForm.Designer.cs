namespace AcademicoDiplom.views.admin
{
    partial class adminEventsForm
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
            panel5 = new Panel();
            label5 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            panel6 = new Panel();
            typeTextbox = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            ClearBtn = new Button();
            addButton = new Button();
            updateButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            cityTextbox = new TextBox();
            objectTextbox = new TextBox();
            nameTextbox = new TextBox();
            idTextBox = new TextBox();
            dataGridView1 = new DataGridView();
            typeCombo = new ComboBox();
            objectCombo = new ComboBox();
            cityCombo = new ComboBox();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel5
            // 
            panel5.BackColor = Color.DarkCyan;
            panel5.Controls.Add(label5);
            panel5.Location = new Point(243, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(130, 48);
            panel5.TabIndex = 1;
            panel5.Click += panel5_Click;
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
            label5.Click += label5_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Silver;
            panel3.Controls.Add(label3);
            panel3.Location = new Point(103, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(140, 48);
            panel3.TabIndex = 3;
            panel3.Click += panel3_Click;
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
            label3.Click += label3_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Controls.Add(label2);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(103, 48);
            panel2.TabIndex = 4;
            panel2.Click += panel2_Click;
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
            label2.Click += label2_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.LightGray;
            panel6.Controls.Add(typeTextbox);
            panel6.Controls.Add(label10);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(ClearBtn);
            panel6.Controls.Add(addButton);
            panel6.Controls.Add(updateButton);
            panel6.Controls.Add(saveButton);
            panel6.Controls.Add(deleteButton);
            panel6.Controls.Add(cityTextbox);
            panel6.Controls.Add(objectTextbox);
            panel6.Controls.Add(nameTextbox);
            panel6.Controls.Add(idTextBox);
            panel6.Location = new Point(12, 311);
            panel6.Name = "panel6";
            panel6.Size = new Size(349, 334);
            panel6.TabIndex = 7;
            // 
            // typeTextbox
            // 
            typeTextbox.FormattingEnabled = true;
            typeTextbox.Items.AddRange(new object[] { "online", "offline" });
            typeTextbox.Location = new Point(15, 146);
            typeTextbox.Name = "typeTextbox";
            typeTextbox.Size = new Size(183, 23);
            typeTextbox.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 214);
            label10.Name = "label10";
            label10.Size = new Size(135, 15);
            label10.TabIndex = 2;
            label10.Text = "Іс-шараны өткізу орны";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(16, 170);
            label9.Name = "label9";
            label9.Size = new Size(100, 15);
            label9.TabIndex = 2;
            label9.Text = "Іс-шараның пәні";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 128);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 2;
            label8.Text = "Іс-шара түрі";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ImageAlign = ContentAlignment.BottomCenter;
            label7.Location = new Point(16, 85);
            label7.Name = "label7";
            label7.Size = new Size(109, 15);
            label7.TabIndex = 2;
            label7.Text = "Іс-шараның атауы";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 41);
            label6.Name = "label6";
            label6.Size = new Size(18, 15);
            label6.TabIndex = 2;
            label6.Text = "ID";
            // 
            // ClearBtn
            // 
            ClearBtn.BackColor = Color.White;
            ClearBtn.FlatStyle = FlatStyle.Flat;
            ClearBtn.Location = new Point(218, 50);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(115, 37);
            ClearBtn.TabIndex = 1;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = false;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // addButton
            // 
            addButton.BackColor = Color.White;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Location = new Point(218, 223);
            addButton.Name = "addButton";
            addButton.Size = new Size(115, 37);
            addButton.TabIndex = 1;
            addButton.Text = "ADD";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // updateButton
            // 
            updateButton.BackColor = Color.White;
            updateButton.FlatStyle = FlatStyle.Flat;
            updateButton.Location = new Point(218, 180);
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
            saveButton.Location = new Point(218, 137);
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
            deleteButton.Location = new Point(218, 94);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(115, 37);
            deleteButton.TabIndex = 1;
            deleteButton.Text = "DELETE";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // cityTextbox
            // 
            cityTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cityTextbox.Location = new Point(15, 231);
            cityTextbox.Name = "cityTextbox";
            cityTextbox.Size = new Size(183, 23);
            cityTextbox.TabIndex = 0;
            // 
            // objectTextbox
            // 
            objectTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            objectTextbox.Location = new Point(15, 187);
            objectTextbox.Name = "objectTextbox";
            objectTextbox.Size = new Size(183, 23);
            objectTextbox.TabIndex = 0;
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextbox.Location = new Point(15, 102);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(183, 23);
            nameTextbox.TabIndex = 0;
            // 
            // idTextBox
            // 
            idTextBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            idTextBox.Location = new Point(15, 58);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(183, 23);
            idTextBox.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 99);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(349, 196);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // typeCombo
            // 
            typeCombo.FlatStyle = FlatStyle.Flat;
            typeCombo.FormattingEnabled = true;
            typeCombo.Items.AddRange(new object[] { "online", "offline" });
            typeCombo.Location = new Point(12, 70);
            typeCombo.Name = "typeCombo";
            typeCombo.Size = new Size(65, 23);
            typeCombo.TabIndex = 8;
            typeCombo.Text = "Түрі";
            // 
            // objectCombo
            // 
            objectCombo.FlatStyle = FlatStyle.Flat;
            objectCombo.FormattingEnabled = true;
            objectCombo.Location = new Point(83, 70);
            objectCombo.Name = "objectCombo";
            objectCombo.Size = new Size(85, 23);
            objectCombo.TabIndex = 8;
            objectCombo.Text = "Пәні";
            // 
            // cityCombo
            // 
            cityCombo.FlatStyle = FlatStyle.Flat;
            cityCombo.FormattingEnabled = true;
            cityCombo.Location = new Point(173, 70);
            cityCombo.Name = "cityCombo";
            cityCombo.Size = new Size(93, 23);
            cityCombo.TabIndex = 8;
            cityCombo.Text = "Өтетін жері";
            // 
            // adminEventsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 715);
            Controls.Add(cityCombo);
            Controls.Add(objectCombo);
            Controls.Add(typeCombo);
            Controls.Add(panel6);
            Controls.Add(dataGridView1);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Name = "adminEventsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "   ";
            Load += adminEventsForm_Load;
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel5;
        private Label label5;
        private Panel panel3;
        private Label label3;
        private Panel panel2;
        private Label label2;
        private Panel panel6;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button ClearBtn;
        private Button updateButton;
        private Button saveButton;
        private Button deleteButton;
        private TextBox cityTextbox;
        private TextBox objectTextbox;
        private TextBox nameTextbox;
        private TextBox idTextBox;
        private DataGridView dataGridView1;
        private ComboBox typeCombo;
        private ComboBox objectCombo;
        private ComboBox cityCombo;
        private Button addButton;
        private ComboBox typeTextbox;
    }
}