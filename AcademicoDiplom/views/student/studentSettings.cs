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
    public partial class studentSettings : Form
    {
        Database database = new Database();
        private Label loginLabel = new Label();
        int id;
        string name;
        public studentSettings()
        {
            InitializeComponent();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void label5_Click(object sender, EventArgs e)
        {
            studentNotifications a = new studentNotifications();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            studentInvites a = new studentInvites();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var a = new profileStudent();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var a = new studentStudyForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            var a = new studentHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
        private double GetAverageScore()
        {
            using (SqlConnection connection = database.GetConnection())
            {
                connection.Open();
                string query = @"
            SELECT TOP 150 CAST(student_score AS FLOAT) AS student_score
            FROM Scores where concat(id_student,'') = @studentId
            ORDER BY id_score DESC";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@studentId", id);
                SqlDataReader reader = command.ExecuteReader();

                double totalScore = 0;
                int count = 0;

                while (reader.Read())
                {
                    totalScore += reader.GetDouble(0);
                    count++;
                }
                connection.Close();
                return count > 0 ? totalScore / count : 0;

            }
        }
        private void studentSettings_Load(object sender, EventArgs e)
        {
            database.openConnection();
            string getIdTeacherQuery = $"SELECT * from Students where login_student = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                id = Convert.ToInt32(dataTable1.Rows[0]["id_student"]);
                name = Convert.ToString(dataTable1.Rows[0]["name_student"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
            database.closeConnection();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            double averageScore = GetAverageScore();
            PerformanceStatisticsForm statsForm = new PerformanceStatisticsForm(averageScore);
            statsForm.TextBoxValue = loginLabel.Text;
            statsForm.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            var a = new changePassword();
            a.TextBoxValue = loginLabel.Text;
            a.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Показать MessageBox с кнопками "Да" и "Нет"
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
                int studentId = id; // Получите идентификатор студента из вашего источника данных
                string studentName = name; // Получите имя студента из вашего источника данных
                int userId = id; // Получите идентификатор пользователя из вашего источника данных

                DeleteStudentRecords(studentId, studentName, userId);

                var a = new loginForm();
                a.Show();
                this.Hide();
            }
            else if (result == DialogResult.No)
            {
                return;
            }
        }


        private void DeleteStudentRecords(int studentId, string studentName, int userId)
        {
            using (SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-4JG7JH0\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True"))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Удаление записей на основе id_student
                        string deleteStudentRecordsQuery = @"
                    DELETE FROM CourseStudents WHERE id_student = @studentId;
                    DELETE FROM Students WHERE id_student = @studentId;
                    DELETE FROM Scores WHERE id_student = @studentId;
                    DELETE FROM queryCourse WHERE id_student = @studentId;
                    DELETE FROM studentNotifications WHERE name_student = @studentName;
                    DELETE FROM queryInvite WHERE id_student = @studentId;
                ";

                        using (SqlCommand command = new SqlCommand(deleteStudentRecordsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);
                            command.Parameters.AddWithValue("@studentName", studentName);

                            command.ExecuteNonQuery();
                        }

                        // Удаление записей на основе id_user
                        string deleteUserRecordsQuery = "DELETE FROM Users WHERE id_user = @userId;";

                        using (SqlCommand command = new SqlCommand(deleteUserRecordsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@userId", userId);

                            command.ExecuteNonQuery();
                        }

                        // Подтверждение транзакции
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Откат транзакции в случае ошибки
                        transaction.Rollback();
                        MessageBox.Show("An error occurred while deleting records: " + ex.Message);
                    }
                }
            }
        }

    }
}
