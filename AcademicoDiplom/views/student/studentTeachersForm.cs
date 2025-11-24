using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicoDiplom.views.student
{
    public partial class studentTeachersForm : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        private FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
        Database database = new Database();
        Label loginLabel = new Label();
        public studentTeachersForm()
        {
            InitializeComponent();
            IntComp();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void IntComp()
        {

            panelContainer = new FlowLayoutPanel();
            panelContainer.Dock = DockStyle.Fill; // Заполняет оставшееся пространство под topPanel
            panelContainer.FlowDirection = FlowDirection.LeftToRight;
            panelContainer.AutoScroll = true; // Включаем автоматическую прокрутку
            bottomPanel.Height = 58;
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.FlowDirection = FlowDirection.LeftToRight;
            Controls.Add(bottomPanel);
            Controls.Add(panelContainer);

            Controls.Add(topPanel);




            database.openConnection();
            string query = $"select * from Teachers";//Izmeni na concat id_student = loginLabel

            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);


            panel1.Controls.Add(label1);
            panelContainer.Controls.Add(panel1);



            foreach (DataRow row in dataTable.Rows)
            {

                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.BackColor = Color.White;
                panel.Width = 350;
                panel.Height = 150;
                panel.Margin = new Padding(10, 10, 0, 0);

                FlowLayoutPanel picturePanel = new FlowLayoutPanel();
                picturePanel.Dock = DockStyle.Left;
                picturePanel.Width = 100;
                panel.Controls.Add(picturePanel);
                PictureBox selectedPictureBox = new PictureBox();
                selectedPictureBox.Image = Image.FromFile(row["profile_picture"].ToString());
                selectedPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                selectedPictureBox.Width = 75;
                selectedPictureBox.Height = 75;
                selectedPictureBox.Padding = new Padding(5, 5, 0, 0);
                picturePanel.Controls.Add(selectedPictureBox);


                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_teacher"]}\nАты-жөні: {row["name_teacher"]} {row["surname_teacher"]}\nНөмері: {row["number_teacher"]}\nБілімдері: {row["objects_teacher"]}\nЖұмыс тәжірибесі: {row["stash_teacher"]}";
                label.MaximumSize = new Size(250, 0);
                label.Padding = new Padding(0, 5, 0, 0);
                label.ForeColor = Color.DarkCyan;
                label.Dock = DockStyle.Right;
                label.Width = 250;
                panel.Controls.Add(label);
                Button deleteButton = new Button();
                deleteButton.Text = "Select";
                deleteButton.Click += (sender, e) =>
                {

                    int id = Convert.ToInt32(row["id_teacher"]);
                    buttonclick(id);

                };
                deleteButton.Dock = DockStyle.Bottom;
                panel.Controls.Add(deleteButton);

                panelContainer.Controls.Add(panel);
            }
        }
        private void buttonclick(int id)
        {
            var a = new teacherDetailsForm(id);
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void studentTeachersForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            studentCourseForm a = new studentCourseForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            studentStudyForm a = new studentStudyForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
