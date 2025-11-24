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

namespace AcademicoDiplom.views.teacher
{
    public partial class profileTeacher : Form
    {
        Database database = new Database();
        private Label loginLabel = new Label();
        private Label idteacherLabel = new Label();
        public profileTeacher()
        {
            InitializeComponent();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void backLabel_Click(object sender, EventArgs e)
        {
            teacherMainForm a = new teacherMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void profileTeacher_Load(object sender, EventArgs e)
        {

            string getIdTeacherQuery = $"SELECT * from Teachers where login_teacher = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idteacherLabel.Text = dataTable1.Rows[0]["id_teacher"].ToString();
                nameLabel.Text = dataTable1.Rows[0]["name_teacher"].ToString();
                surnameLabel.Text = dataTable1.Rows[0]["surname_teacher"].ToString();
                numberLabel.Text = dataTable1.Rows[0]["number_teacher"].ToString();
                objectsLabel.Text = dataTable1.Rows[0]["objects_teacher"].ToString();
                stashLabel.Text = dataTable1.Rows[0]["stash_teacher"].ToString();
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

        private void SelectImageButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select an Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedImagePath = openFileDialog.FileName;

                // Assuming you have a way to get the current student ID
                int studentId = Convert.ToInt32(idteacherLabel.Text);

                // Save the image path to the database
                SaveProfilePicturePath(studentId, selectedImagePath);

                // Display the selected imag
                pictureBox1.Image = Image.FromFile(selectedImagePath);

            }
        }
        private void SaveProfilePicturePath(int studentId, string imagePath)
        {
            string query = "UPDATE Teachers SET profile_picture = @ImagePath WHERE id_teacher = @StudentId";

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

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            teacherHomeForm a = new teacherHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            teacherMainForm a = new teacherMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var a = new teacherSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
