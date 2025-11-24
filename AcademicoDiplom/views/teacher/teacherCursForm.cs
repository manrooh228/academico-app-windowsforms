using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherCursForm : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;

        private FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        Database database = new Database();
        public teacherCursForm()
        {
            InitializeComponent();


        }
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
        private void teacherCursForm_Load(object sender, EventArgs e)
        {
            IntComp(idcursLabel.Text);
        }
        private void IntComp(string courseId)
        {
            // Подключение к базе данных
            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();

                // Получаем список уроков
                SqlDataAdapter lessonAdapter = new SqlDataAdapter(
                    "SELECT id_lesson, date_lesson, id_curs FROM Lessons WHERE CONCAT(id_curs, '') LIKE '%' + @courseId + '%' ORDER BY date_lesson",
                    connection);
                lessonAdapter.SelectCommand.Parameters.AddWithValue("@courseId", courseId);
                DataTable lessonsTable = new DataTable();
                lessonAdapter.Fill(lessonsTable);

                // Получаем список студентов
                SqlDataAdapter studentAdapter = new SqlDataAdapter(
                    "SELECT DISTINCT s.id_student, s.name_student FROM Students s " +
                    "JOIN CourseStudents cs ON s.id_student = cs.id_student WHERE CONCAT(cs.id_curs, '') LIKE '%' + @courseId + '%'",
                    connection);
                studentAdapter.SelectCommand.Parameters.AddWithValue("@courseId", courseId);
                DataTable studentsTable = new DataTable();
                studentAdapter.Fill(studentsTable);

                // Получаем оценки студентов за уроки
                SqlDataAdapter scoreAdapter = new SqlDataAdapter(
                    @"
        SELECT sc.id_student, sc.id_lesson, sc.student_score, sc.id_curs 
        FROM Scores sc
        JOIN Lessons l ON sc.id_lesson = l.id_lesson 
        WHERE concat(sc.id_curs,'')  LIKE '%' + @courseId + '%'
        ",
                    connection);
                scoreAdapter.SelectCommand.Parameters.AddWithValue("@courseId", courseId);
                DataTable scoresTable = new DataTable();
                scoreAdapter.Fill(scoresTable);

                // Создаем DataTable для DataGridView
                DataTable dataTable = new DataTable();
                dataTable.Columns.Add("Student Name");

                // Добавляем столбцы для каждого урока
                foreach (DataRow lessonRow in lessonsTable.Rows)
                {
                    dataTable.Columns.Add(lessonRow["date_lesson"].ToString());
                }

                // Добавляем строки для каждого студента
                foreach (DataRow studentRow in studentsTable.Rows)
                {
                    DataRow dataRow = dataTable.NewRow();
                    dataRow["Student Name"] = studentRow["name_student"];

                    foreach (DataRow lessonRow in lessonsTable.Rows)
                    {
                        int lessonId = Convert.ToInt32(lessonRow["id_lesson"]);
                        int studentId = Convert.ToInt32(studentRow["id_student"]);
                        int courseId1 = Convert.ToInt32(lessonRow["id_curs"]);

                        DataRow[] scoreRows = scoresTable.Select($"id_lesson = {lessonId} AND id_student = {studentId} AND id_curs = {courseId1}");

                        if (scoreRows.Length > 0)
                        {
                            dataRow[lessonRow["date_lesson"].ToString()] = scoreRows[0]["student_score"];
                        }
                        else
                        {
                            dataRow[lessonRow["date_lesson"].ToString()] = DBNull.Value;
                        }
                    }

                    dataTable.Rows.Add(dataRow);
                }

                // Привязываем DataTable к DataGridView
                dataGridView1.DataSource = dataTable;
            }


        }

        private void SaveChanges()
        {
            bool allScoresFilled = true;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.ColumnIndex == dataGridView1.Columns["Student Name"].Index) continue;

                    if (cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString()))
                    {
                        allScoresFilled = false;
                        break;
                    }
                }

                if (!allScoresFilled)
                {
                    break;
                }
            }

            if (!allScoresFilled)
            {
                MessageBox.Show("Барлық өрістерді бағалармен толтырыңыз.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-4JG7JH0\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True"))
            {
                connection.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string studentName = row.Cells["Student Name"].Value.ToString();

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.ColumnIndex == dataGridView1.Columns["Student Name"].Index) continue;

                        string lessonDate = dataGridView1.Columns[cell.ColumnIndex].HeaderText;
                        if (cell.Value != null && int.TryParse(cell.Value.ToString(), out int newScore))
                        {
                            UpdateScore(studentName, lessonDate, newScore);
                        }
                    }
                }

                MessageBox.Show("Changes saved!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateScore(string studentName, string lessonDate, int newScore)
        {
            using (SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-4JG7JH0\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True"))
            {
                connection.Open();

                // Проверка существования записи
                string checkQuery = @"
            SELECT COUNT(*) 
            FROM Scores 
            WHERE id_student = (SELECT id_student FROM Students WHERE name_student = @studentName)
            AND id_lesson = (SELECT id_lesson FROM Lessons WHERE date_lesson = @lessonDate)";

                SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                checkCommand.Parameters.AddWithValue("@studentName", studentName);
                checkCommand.Parameters.AddWithValue("@lessonDate", lessonDate);

                int count = (int)checkCommand.ExecuteScalar();

                if (count > 0)
                {
                    // Обновление существующей записи
                    string updateQuery = @"
                UPDATE Scores
                SET student_score = @newScore
                WHERE id_student = (SELECT id_student FROM Students WHERE name_student = @studentName)
                AND id_lesson = (SELECT id_lesson FROM Lessons WHERE date_lesson = @lessonDate)";

                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@newScore", newScore);
                    updateCommand.Parameters.AddWithValue("@studentName", studentName);
                    updateCommand.Parameters.AddWithValue("@lessonDate", lessonDate);

                    updateCommand.ExecuteNonQuery();


                    

                }
                else
                {
                    // Вставка новой записи
                    string insertQuery = @"
                INSERT INTO Scores (student_score, id_student, id_lesson, id_curs)
                VALUES (@newScore, 
                        (SELECT id_student FROM Students WHERE name_student = @studentName),
                        (SELECT id_lesson FROM Lessons WHERE date_lesson = @lessonDate),
                        (SELECT id_curs FROM Lessons WHERE date_lesson = @lessonDate))";

                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                    insertCommand.Parameters.AddWithValue("@newScore", newScore);
                    insertCommand.Parameters.AddWithValue("@studentName", studentName);
                    insertCommand.Parameters.AddWithValue("@lessonDate", lessonDate);

                    insertCommand.ExecuteNonQuery();


                    // Вставка новой записи
                    string insertQuery1 = $"insert into studentNotifications(text_query, name_student) values ('Выставленна оценка за {lessonDate} : {newScore}', '{studentName}')\t";

                    SqlCommand insertCommand1 = new SqlCommand(insertQuery1, connection);

                    insertCommand1.ExecuteNonQuery();

                }

                string insertQuery12 = $"insert into studentNotifications(text_query, name_student) values ('База оценок обновлена', '{studentName}')\t";

                SqlCommand insertCommand12 = new SqlCommand(insertQuery12, connection);

                insertCommand12.ExecuteNonQuery();
            }
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            teacherMainForm a = new teacherMainForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void addLabel_Click(object sender, EventArgs e)
        {
            addLesson a = new addLesson();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            teacherCursSettings a = new teacherCursSettings();
            a.idcurs = idcursLabel.Text;
            a.TextBoxValue1 = loginLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            addLesson a = new addLesson();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveChanges();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            teacherCursSettings a = new teacherCursSettings();
            a.idcurs = idcursLabel.Text;
            a.TextBoxValue1 = loginLabel.Text;
            a.namecurs = label1.Text;
            a.Show();
            this.Hide();
        }

        private void addRatingsButton_Click(object sender, EventArgs e)
        {

        }
    }
}
