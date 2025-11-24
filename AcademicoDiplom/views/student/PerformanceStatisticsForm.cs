using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicoDiplom.views.student
{
    public partial class PerformanceStatisticsForm : Form
    {
        private double score;
        private PerformancePanel performancePanel;
        private Label loginLabel = new Label();
        public PerformanceStatisticsForm(double score)
        {
            InitializeComponent();
            this.score = score;
            performancePanel = new PerformancePanel
            {
                Score = score,
                Width = 150,
                Height = 150,
                Location = new Point(79, 59)
            };

            panel1.Controls.Add(performancePanel);
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }

        private void PerformanceStatisticsForm_Load(object sender, EventArgs e)
        {
            if (score >= 90)
            {
                pictureBox1.Image = Image.FromFile("C:\\Users\\User\\Desktop\\Субд\\AcademicoDiplom\\AcademicoDiplom\\profilepics\\галочка зелен.png");
            }
            else
            {
                pictureBox1.Image = Image.FromFile("C:\\Users\\User\\Desktop\\Субд\\AcademicoDiplom\\AcademicoDiplom\\profilepics\\галочка красн.png");
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void PerformanceStatisticsForm_Paint(object sender, PaintEventArgs e)
        {
            //DrawPerformanceCircle(e.Graphics, score);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            studentSettings a = new studentSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}

