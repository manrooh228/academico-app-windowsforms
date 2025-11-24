using AcademicoDiplom.views.teacher;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AcademicoDiplom.views.student
{
    public partial class studentMainForm : Form
    {

        private VScrollBar vScrollBar;
        private Panel topPanel;
        private FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
        Database database = new Database();
        Label idcursLabel = new Label();
        Label loginLabel = new Label();
        int idstudent;

        public studentMainForm()
        {
            InitializeComponent();
            database.openConnection();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void LoadSubjectsForStudent()
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Получаем предметы, в которых есть курсы с участием студента
                string subjectsQuery = @"
                    SELECT DISTINCT s.*
                    FROM Subjects s
                    JOIN Curs c ON s.id_subject = c.id_subject
                    JOIN CourseStudents cs ON c.id_curs = cs.id_curs
                    WHERE cs.id_student = @studentId";

                SqlCommand subjectsCommand = new SqlCommand(subjectsQuery, connection);
                subjectsCommand.Parameters.AddWithValue("@studentId", idstudent);
                SqlDataAdapter subjectsAdapter = new SqlDataAdapter(subjectsCommand);
                DataTable subjectsTable = new DataTable();
                subjectsAdapter.Fill(subjectsTable);

                foreach (DataRow subjectRow in subjectsTable.Rows)
                {
                    FlowLayoutPanel subjectPanel = new FlowLayoutPanel();
                    subjectPanel.BorderStyle = BorderStyle.None;
                    subjectPanel.Size = new Size(340, 250);
                    subjectPanel.FlowDirection = FlowDirection.TopDown;
                    subjectPanel.BackColor = SystemColors.Control;

                    Panel topPanel = new Panel();
                    topPanel.BorderStyle = BorderStyle.None;
                    topPanel.Size = new Size(280, 80);
                    topPanel.Dock = DockStyle.Top;

                    Label subjectLabel = new Label();
                    subjectLabel.Text = subjectRow["name_subject"].ToString();
                    subjectLabel.Font = new Font("Arial", 14, FontStyle.Bold);
                    subjectLabel.Dock = DockStyle.Top;
                    subjectLabel.Padding = new Padding(5, 0, 0, 0);
                    subjectLabel.Margin = new Padding(0, 0, 0, 2);
                    subjectPanel.Controls.Add(topPanel);

                    Label descLabel = new Label();
                    descLabel.Text = subjectRow["desc_subject"].ToString();
                    descLabel.Dock = DockStyle.Fill;
                    descLabel.Font = new Font("Arial", 11, FontStyle.Regular);
                    descLabel.ForeColor = Color.LightSlateGray;
                    descLabel.Padding = new Padding(5, 8, 0, 0);

                    Label avgScoreLabel = new Label();
                    avgScoreLabel.Font = new Font("Arial", 8, FontStyle.Regular);
                    avgScoreLabel.ForeColor = Color.LightSlateGray;
                    avgScoreLabel.Dock = DockStyle.Bottom;
                    avgScoreLabel.Padding = new Padding(5, 0, 0, 0);

                    double avgSubjectScore = CalculateAverageScoreForSubject(Convert.ToInt32(subjectRow["id_subject"]), idstudent);
                    avgScoreLabel.Text = "Средняя оценка за предмет: " + avgSubjectScore.ToString("0.00");



                    topPanel.Controls.Add(descLabel);
                    topPanel.Controls.Add(avgScoreLabel);
                    topPanel.Controls.Add(subjectLabel);


                    FlowLayoutPanel curPanel = new FlowLayoutPanel();
                    curPanel.Size = new Size(320, 150);
                    curPanel.FlowDirection = FlowDirection.TopDown;
                    curPanel.Padding = new Padding(0, 10, 0, 0);
                    curPanel.AutoScroll = true;

                    // Загружаем курсы для текущего предмета
                    LoadCursForStudent(curPanel, Convert.ToInt32(subjectRow["id_subject"]));

                    subjectPanel.Controls.Add(curPanel);
                    panelContainer.Controls.Add(subjectPanel);
                }
            }
        }

        private void LoadCursForStudent(FlowLayoutPanel subjectPanel, int subjectId)
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Получаем курсы для текущего предмета, в которых участвует студент
                string cursQuery = @"
                    SELECT c.*
                    FROM Curs c
                    JOIN CourseStudents cs ON c.id_curs = cs.id_curs
                    WHERE c.id_subject = @subjectId AND cs.id_student = @studentId";

                SqlCommand cursCommand = new SqlCommand(cursQuery, connection);
                cursCommand.Parameters.AddWithValue("@subjectId", subjectId);
                cursCommand.Parameters.AddWithValue("@studentId", idstudent);
                SqlDataAdapter cursAdapter = new SqlDataAdapter(cursCommand);
                DataTable cursTable = new DataTable();
                cursAdapter.Fill(cursTable);

                foreach (DataRow cursRow in cursTable.Rows)
                {
                    Panel cursPanel = new Panel();
                    cursPanel.BorderStyle = BorderStyle.FixedSingle;
                    cursPanel.Padding = new Padding(5);
                    cursPanel.Margin = new Padding(5);
                    cursPanel.BackColor = Color.White;
                    cursPanel.Size = new Size(200, 100);

                    cursPanel.Click += (sender, e) =>
                    {
                        int id = Convert.ToInt32(cursRow["id_curs"]);
                        buttonclick(id);
                    };

                    Label cursNameLabel = new Label();
                    cursNameLabel.Dock = DockStyle.Fill;
                    cursNameLabel.Padding = new Padding(5, 10, 0, 0);
                    cursNameLabel.Font = new Font("Arial", 12, FontStyle.Bold);
                    cursNameLabel.Text = "Топ: " + cursRow["name_curs"].ToString();
                    cursNameLabel.AutoSize = true;
                    cursNameLabel.Click += (sender, e) =>
                    {
                        int id = Convert.ToInt32(cursRow["id_curs"]);
                        buttonclick(id);
                    };
                    cursPanel.Controls.Add(cursNameLabel);

                    Label cursObjectLabel = new Label();
                    cursObjectLabel.Dock = DockStyle.Fill;
                    cursObjectLabel.Padding = new Padding(5, 35, 0, 0);
                    cursObjectLabel.Font = new Font("Arial", 12, FontStyle.Regular);
                    cursObjectLabel.ForeColor = Color.LightSlateGray;
                    cursObjectLabel.Text = "Түрі: " + cursRow["object_curs"].ToString();
                    cursObjectLabel.AutoSize = true;
                    cursObjectLabel.Click += (sender, e) =>
                    {
                        int id = Convert.ToInt32(cursRow["id_curs"]);
                        buttonclick(id);
                    };
                    cursPanel.Controls.Add(cursObjectLabel);

                    Label avgScoreLabel = new Label();
                    avgScoreLabel.Dock = DockStyle.Fill;
                    avgScoreLabel.Padding = new Padding(5, 55, 0, 0);
                    avgScoreLabel.Font = new Font("Arial", 8, FontStyle.Regular);
                    avgScoreLabel.ForeColor = Color.LightSlateGray;

                    double avgCursScore = CalculateAverageScoreForCurs(Convert.ToInt32(cursRow["id_curs"]), idstudent);
                    avgScoreLabel.Text = "Ортақ баға: " + avgCursScore.ToString("0.00");
                    avgScoreLabel.AutoSize = true;
                    cursPanel.Controls.Add(avgScoreLabel);

                    subjectPanel.Controls.Add(cursPanel);
                }
            }
        }

        private double CalculateAverageScoreForSubject(int subjectId, int studentId)
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string avgScoreQuery = @"
                    SELECT AVG(CAST(student_score AS FLOAT)) AS AvgScore
                    FROM Scores s
                    JOIN Curs c ON s.id_curs = c.id_curs
                    WHERE c.id_subject = @subjectId AND s.id_student = @studentId";

                SqlCommand avgScoreCommand = new SqlCommand(avgScoreQuery, connection);
                avgScoreCommand.Parameters.AddWithValue("@subjectId", subjectId);
                avgScoreCommand.Parameters.AddWithValue("@studentId", studentId);

                object result = avgScoreCommand.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
            }
        }

        private double CalculateAverageScoreForCurs(int cursId, int studentId)
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string avgScoreQuery = @"
                    SELECT AVG(CAST(student_score AS FLOAT)) AS AvgScore
                    FROM Scores
                    WHERE id_curs = @cursId AND id_student = @studentId";

                SqlCommand avgScoreCommand = new SqlCommand(avgScoreQuery, connection);
                avgScoreCommand.Parameters.AddWithValue("@cursId", cursId);
                avgScoreCommand.Parameters.AddWithValue("@studentId", studentId);

                object result = avgScoreCommand.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
            }
        }

        public void buttonclick(int id)
        {
            var a = new courseDetailsForm(id);
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
        private void studentMainForm_Load(object sender, EventArgs e)
        {


            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudent = Convert.ToInt32(dataTable1.Rows[0]["id_user"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }

            LoadSubjectsForStudent();
        }





















        /*
        private Panel CreateCoursePanel(DataRow row, HashSet<int> processedIds, string timePeriod)
        {
            int studentId = Convert.ToInt32(row["id_student"]);
            int courseId = Convert.ToInt32(row["id_curs"]);

            // Проверка, был ли уже обработан этот курс
            if (processedIds.Contains(courseId))
            {
                return null; // Пропускаем дублирующий курс
            }

            // Добавляем идентификатор курса в набор
            processedIds.Add(courseId);

            Panel panel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Width = 320,
                Height = 120,
                Margin = new Padding(10, 10, 0, 0)
            };

            Label label = new Label
            {
                Padding = new Padding(5, 10, 0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Text = $"Name of Course: {row["name_curs"]}\nObject of Course: {row["object_curs"]}",
                MaximumSize = new Size(250, 0),
                Dock = DockStyle.Fill
            };
            panel.Controls.Add(label);
            double score;
            if (timePeriod == "Сонғы 3 күн")
            {
                score = GetAverageScore3(courseId, studentId);
            }
            else if (timePeriod == "Сонғы 1 апта")
            {
                score = GetAverageScore7(courseId, studentId);
            }
            else
            {
                score = GetAverageScore30(courseId, studentId);
            }

            Label scoreLabel = new Label
            {
                Padding = new Padding(15, 25, 0, 0),
                Font = new Font("Segoe UI", 22, FontStyle.Regular),
                Text = $"{score}",
                Dock = DockStyle.Right,
                MaximumSize = new Size(100, 0)
            };

            // Определяем цвет текста в зависимости от оценки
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
                scoreLabel.ForeColor = Color.Yellow;
            }
            else
            {
                scoreLabel.ForeColor = Color.Red;
            }

            panel.Controls.Add(scoreLabel);

            Button deleteButton = new Button
            {
                Text = "Send Request",
                Dock = DockStyle.Bottom,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.DarkCyan
            };
            deleteButton.Click += (sender, e) =>
            {
                int id = Convert.ToInt32(row["id_curs"]);
                buttonclick(id);
            };

            panel.Controls.Add(deleteButton);

            return panel;
        }
        private void UpdateCoursePanels()
        {
            // Очистите существующие панели
            panelContainer.Controls.Clear();

            // Получите данные курсов
            DataTable dataTable = GetStudentCoursesFromDatabase(); // Ваш метод для получения данных курсов
            HashSet<int> processedIds = new HashSet<int>();
            string timePeriod = comboBox1.SelectedItem.ToString();

            foreach (DataRow row in dataTable.Rows)
            {
                Panel panel = CreateCoursePanel(row, processedIds, timePeriod);

                panelContainer.Controls.Add(panel);

            }
        }








        public void buttonclick(int courseId)
        {
            var courseDetailsForm = new courseDetailsForm(courseId);
            courseDetailsForm.TextBoxValue = loginLabel.Text;
            courseDetailsForm.Show();
            this.Hide();
        }




        private void studentMainForm_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 1;
            comboBox1.KeyPress += (sender, e) => e.Handled = true;
            UpdateCoursePanels();



            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudentLabel.Text = dataTable1.Rows[0]["id_user"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
        private DataTable GetStudentCoursesFromDatabase()
        {
            DataTable dataTable = new DataTable();

            string query = @"
        SELECT c.*, s.name_student, s.surname_student, s.number_student, s.id_student
        FROM Curs c
        JOIN CourseStudents cs ON c.id_curs = cs.id_curs
        JOIN Students s ON cs.id_student = s.id_student
        WHERE CONCAT(c.name_curs, cs.id_student) LIKE '%' + @studentId + '%';
    ";


            using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
            {
                command.Parameters.AddWithValue("@studentId", idstudentLabel.Text);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }







        private double GetAverageScore30(int courseId, int studentId)
        {
            double averageScore = 0;

            string query = @"
    SELECT AVG(CAST(t.student_score AS FLOAT)) AS average_score
    FROM (
        SELECT TOP 30 s.student_score
        FROM Lessons l
        JOIN Scores s ON l.id_lesson = s.id_lesson
        WHERE l.id_curs = @courseId AND s.id_student = @studentId
        ORDER BY l.date_lesson DESC
    ) AS t
    ";

            using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
            {
                command.Parameters.AddWithValue("@courseId", courseId);
                command.Parameters.AddWithValue("@studentId", studentId);


                object result = command.ExecuteScalar();


                if (result != DBNull.Value)
                {
                    averageScore = Convert.ToDouble(result);
                }
            }

            return averageScore;
        }

        private double GetAverageScore3(int courseId, int studentId)
        {
            double averageScore = 0;

            string query = @"
    SELECT AVG(CAST(t.student_score AS FLOAT)) AS average_score
    FROM (
        SELECT TOP 3 s.student_score
        FROM Lessons l
        JOIN Scores s ON l.id_lesson = s.id_lesson
        WHERE l.id_curs = @courseId AND s.id_student = @studentId
        ORDER BY l.date_lesson DESC
    ) AS t
    ";

            using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
            {
                command.Parameters.AddWithValue("@courseId", courseId);
                command.Parameters.AddWithValue("@studentId", studentId);


                object result = command.ExecuteScalar();


                if (result != DBNull.Value)
                {
                    averageScore = Convert.ToDouble(result);
                }
            }

            return averageScore;
        }
        private double GetAverageScore7(int courseId, int studentId)
        {
            double averageScore = 0;

            string query = @"
    SELECT AVG(CAST(t.student_score AS FLOAT)) AS average_score
    FROM (
        SELECT TOP 7 s.student_score
        FROM Lessons l
        JOIN Scores s ON l.id_lesson = s.id_lesson
        WHERE l.id_curs = @courseId AND s.id_student = @studentId
        ORDER BY l.date_lesson DESC
    ) AS t
    ";

            using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
            {
                command.Parameters.AddWithValue("@courseId", courseId);
                command.Parameters.AddWithValue("@studentId", studentId);


                object result = command.ExecuteScalar();


                if (result != DBNull.Value)
                {
                    averageScore = Convert.ToDouble(result);
                }
            }

            return averageScore;
        }


        */








        private void label4_Click(object sender, EventArgs e)
        {
            studentTeachersForm a = new studentTeachersForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            profileStudent a = new profileStudent();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            studentStudyForm a = new studentStudyForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //UpdateCoursePanels();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //UpdateCoursePanels();
        }

    }
}
