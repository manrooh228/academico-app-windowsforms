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
    public partial class profileStudent : Form
    {
        Database database = new Database();
        private Label loginLabel = new Label();
        private Label idstudentLabel = new Label();
        public profileStudent()
        {
            InitializeComponent();

        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void profileStudent_Load(object sender, EventArgs e)
        {

            string getIdTeacherQuery = $"SELECT * from Students where login_student = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudentLabel.Text = dataTable1.Rows[0]["id_student"].ToString();
                nameLabel.Text = $"{dataTable1.Rows[0]["name_student"]} {dataTable1.Rows[0]["surname_student"]}";
                surnameLabel.Text = dataTable1.Rows[0]["profession_student"].ToString();
                numberLabel.Text = dataTable1.Rows[0]["curs_student"].ToString();
                label1.Text = dataTable1.Rows[0]["study_place"].ToString();
                label7.Text = dataTable1.Rows[0]["group_student"].ToString();

                string profilePicturePath = dataTable1.Rows[0]["profile_picture"].ToString();

                if (!string.IsNullOrEmpty(profilePicturePath))
                {
                    // Попытка загрузить изображение по указанному пути
                    try
                    {
                        pictureBox1.Image = Image.FromFile(profilePicturePath);
                    }
                    catch (FileNotFoundException)
                    {
                        MessageBox.Show("Файл изображения не найден. Установлено изображение по умолчанию.");
                        pictureBox1.Image = Image.FromFile("C:\\Users\\User\\Desktop\\Субд\\AcademicoDiplom\\AcademicoDiplom\\profilepics\\default.png");
                    }
                }
                else
                {
                    // Установить изображение по умолчанию, если profile_picture пуст или null
                    pictureBox1.Image = Image.FromFile("C:\\Users\\User\\Desktop\\Субд\\AcademicoDiplom\\AcademicoDiplom\\profilepics\\default.png");
                }

            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            studentNotifications a = new studentNotifications();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void SelectImageButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select an Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedImagePath = openFileDialog.FileName;

                // Assuming you have a way to get the current student ID
                int studentId = Convert.ToInt32(idstudentLabel.Text);

                // Save the image path to the database
                SaveProfilePicturePath(studentId, selectedImagePath);

                // Display the selected imag
                pictureBox1.Image = Image.FromFile(selectedImagePath);

            }
        }
        private void SaveProfilePicturePath(int studentId, string imagePath)
        {
            string query = "UPDATE Students SET profile_picture = @ImagePath WHERE id_student = @StudentId";

            using (SqlConnection connection = database.GetConnection())
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ImagePath", imagePath);
                command.Parameters.AddWithValue("@StudentId", studentId);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                MessageBox.Show($"{rowsAffected} rows updated.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            studentInvites a = new studentInvites();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            studentHomeForm a = new studentHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            studentStudyForm a = new studentStudyForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var a = new studentSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
