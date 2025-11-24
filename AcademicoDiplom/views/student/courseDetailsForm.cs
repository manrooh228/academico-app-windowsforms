using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicoDiplom.views.student
{
    public partial class courseDetailsForm : Form
    {
        private Label loginLabel = new Label();
        private Label idstudentLabel = new Label();
        Database database = new Database();
        private int courseId;
        private int studId;
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-4JG7JH0\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True");
        public courseDetailsForm(int courseId)
        {
            InitializeComponent();
            this.courseId = courseId;
            LoadCourseDetails();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void LoadCourseDetails()
        {
            DataTable lessonsDataTable = GetLessonsAndScoresFromDatabase();

            foreach (DataRow row in lessonsDataTable.Rows)
            {
                Panel panel = new Panel
                {
                    ForeColor = Color.DarkCyan,
                    BorderStyle = BorderStyle.FixedSingle,
                    Width = 328,
                    Height = 80,
                    Margin = new Padding(10, 10, 0, 0)
                };

                Label lessonLabel = new Label
                {
                    Padding = new Padding(5, 10, 0, 0),
                    Font = new Font("Segoe UI", 10, FontStyle.Regular),
                    ForeColor = Color.DarkCyan,
                    Text = $"Сабақтың аты: {row["name_lesson"]}\nКүні: {row["date_lesson"]}",
                    MaximumSize = new Size(250, 0),
                    Dock = DockStyle.Fill
                };
                Label scoreLabel = new Label
                {
                    Padding = new Padding(15, 15, 0, 0),
                    Font = new Font("Segoe UI", 19, FontStyle.Regular),
                    Text = $"{row["student_score"]}",
                    Dock = DockStyle.Right,
                    MaximumSize = new Size(75, 0)
                };
                // Определяем цвет текста в зависимости от оценки
                int score = int.Parse(row["student_score"].ToString());

                if (score >= 90)
                {
                    scoreLabel.ForeColor = Color.DarkCyan;
                }
                else if (score >= 70)
                {
                    scoreLabel.ForeColor = Color.Green;
                }
                else if (score >= 50)
                {
                    scoreLabel.ForeColor = Color.Olive;
                }
                else
                {
                    scoreLabel.ForeColor = Color.Red;
                }
                panel.Controls.Add(lessonLabel);
                panel.Controls.Add(scoreLabel);
                panelContainer.Controls.Add(panel);
            }
        }
        private void courseDetailsForm_Load(object sender, EventArgs e)
        {
            database.openConnection();




            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, connection);
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                studId = Convert.ToInt32(dataTable1.Rows[0]["id_user"]);

                LoadCourseDetails();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
        private DataTable GetLessonsAndScoresFromDatabase()
        {
            DataTable dataTable = new DataTable();

            string query = @"
            SELECT l.*, s.student_score
            FROM Lessons l
            JOIN Scores s ON l.id_lesson = s.id_lesson
            WHERE l.id_curs = @courseId AND s.id_student = @studentId
        ";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@courseId", courseId);
                command.Parameters.AddWithValue("@studentId", studId); // Используйте реальный идентификатор студента
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            cursSettings a = new cursSettings(courseId);
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }





    }




















}
