using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherSettings : Form
    {
        string name;
        int id;
        private Label loginLabel = new Label();
        Database database = new Database();
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public teacherSettings()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            var a = new changePassword();
            a.TextBoxValue = loginLabel.Text;
            a.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {// Показать MessageBox с кнопками "Да" и "Нет"
            DialogResult result = MessageBox.Show(
                "Сіз аккаунтан шыққыңыз келе ме??",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Обработка ответа пользователя
            if (result == DialogResult.Yes)
            {
                var a = new loginForm();
                a.Show();
                this.Hide();
            }
            else if (result == DialogResult.No)
            {
                return;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Показать MessageBox с кнопками "Да" и "Нет"
            DialogResult result = MessageBox.Show(
                "Аккаунтті жойғыңыз келе ме???",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Обработка ответа пользователя
            if (result == DialogResult.Yes)
            {


                var a = new loginForm();
                a.Show();
                this.Hide();
            }
            else if (result == DialogResult.No)
            {
                return;
            }
        }

        private void teacherSettings_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var a = new teacherHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var a = new teacherMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var a = new profileTeacher();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();

        }
    }
}
