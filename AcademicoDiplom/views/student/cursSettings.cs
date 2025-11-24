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
using System.Xml.Linq;

namespace AcademicoDiplom.views.student
{
    public partial class cursSettings : Form
    {
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        int idStud;
        int idCurs;
        Database database = new Database();
        public cursSettings(int courseId)
        {
            InitializeComponent();
            this.idCurs = courseId;
            database.openConnection();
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
        private void cursSettings_Load(object sender, EventArgs e)
        {
            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idStud = Convert.ToInt32(dataTable1.Rows[0]["id_user"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

            string query = $"DELETE FROM CourseStudents WHERE id_student = {idStud} and id_curs = {idCurs}";


            var command = new SqlCommand(query, database.GetConnection());
            command.ExecuteNonQuery();
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
            MessageBox.Show("Сұрауңыз өнделді!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            var a = new courseDetailsForm(idCurs);
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            var a = new cursStudents(idCurs);
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
