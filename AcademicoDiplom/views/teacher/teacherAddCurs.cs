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
    public partial class teacherAddCurs : Form
    {
        private Label loginLabel = new Label();
        private Label idteacherLabel = new Label();
        int ids;
        Database database = new Database();
        public teacherAddCurs(int id)
        {
            InitializeComponent();
            this.ids = id;
        }
        public string getTeacherLogin
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            database.openConnection();

            var id = idteacherLabel.Text;
            var name = nameTextbox.Text;
            var obj = objTextbox.Text;

            /*
            else if (DoesCourseExist(idc))
            {
                MessageBox.Show("A course with this CODE already exists.");
            }
            */
            if (name == "")
            {
                MessageBox.Show("Erorr!");
            }
            else if (obj == "")
            {
                MessageBox.Show("Error!");
            }
            else if (id == "")
            {
                MessageBox.Show("Error!!!!!!!");
                this.Hide();
            }
            else
            {
                var addQuery = $"insert into Curs (id_subject, name_curs, object_curs, id_teacher) values ('{ids}','{name}', '{obj}', '{id}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("New Curs has been added!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                teacherMainForm a = new teacherMainForm();
                a.TextBoxValue1 = loginLabel.Text;
                a.Show();
                this.Hide();
            }

        }
        /*
        private bool DoesCourseExist(string courseId)
        {

            string query = "SELECT COUNT(*) FROM Curs WHERE id_curs = @CourseId";

            using (SqlConnection connection = database.GetConnection())
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CourseId", courseId);

                int count = (int)command.ExecuteScalar();
                return count > 0;
            }

        }
        */
        private void teacherAddCurs_Load(object sender, EventArgs e)
        {
            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idteacherLabel.Text = Convert.ToString(dataTable1.Rows[0]["id_user"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var a = new teacherMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
