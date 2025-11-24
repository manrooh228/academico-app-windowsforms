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
    public partial class teacherDetailsForm : Form
    {
        int idT;
        private Label loginLabel = new Label();
        Database database = new Database();
        public teacherDetailsForm(int id)
        {
            InitializeComponent();
            this.idT = id;
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void teacherDetailsForm_Load(object sender, EventArgs e)
        {

            string getIdTeacherQuery = $"SELECT * from Teachers where id_teacher = {idT}";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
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

        private void label2_Click(object sender, EventArgs e)
        {
            var a = new studentTeachersForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
