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
    public partial class teacherCursSettings : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;

        private FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        Database database = new Database();
        public string namecurs
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }
        public string idcurs
        {
            get { return idcursLabel.Text; }
            set { idcursLabel.Text = value; }
        }
        public string TextBoxValue1
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public teacherCursSettings()
        {
            InitializeComponent();
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void teacherCursSettings_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            settingsRequest a = new settingsRequest();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            teacherCursForm a = new teacherCursForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            teacherStudentsForm a = new teacherStudentsForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            teacherEditCourse a = new teacherEditCourse();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            teacherInviteStudentForm a = new teacherInviteStudentForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            teacherCursForm a = new teacherCursForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }
    }
}
