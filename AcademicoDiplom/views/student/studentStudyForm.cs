using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AcademicoDiplom.views.student
{
    public partial class studentStudyForm : Form
    {
        private Label loginLabel = new Label();
        public studentStudyForm()
        {
            InitializeComponent();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            profileStudent a = new profileStudent();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            studentHomeForm a = new studentHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            studentCourseForm a = new studentCourseForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            studentTeachersForm a = new studentTeachersForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            studentSettings a = new studentSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
