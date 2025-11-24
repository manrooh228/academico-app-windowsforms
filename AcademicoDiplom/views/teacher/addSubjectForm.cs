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
    public partial class addSubjectForm : Form
    {
        private Label loginLabel = new Label();
        Database database = new Database();
        int idteacher;

        public addSubjectForm()
        {
            InitializeComponent();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var a = new teacherMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            database.openConnection();


            var name = nameTextbox.Text;
            var obj = objTextbox.Text;

            if (name == "")
            {
                MessageBox.Show("Атыңауын енгізіңіз!");
            }
            else if (obj == "")
            {
                MessageBox.Show("Түрін енгізіңіз!");
            }
            else
            {
                var addQuery = $"insert into Subjects (name_subject, id_teacher, desc_subject) values ('{name}', '{idteacher}', '{obj}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Сабақ енгізілді!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                teacherMainForm a = new teacherMainForm();
                a.TextBoxValue1 = loginLabel.Text;
                a.Show();
                this.Hide();
            }

        }

        private void addSubjectForm_Load(object sender, EventArgs e)
        {
            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idteacher = Convert.ToInt32(dataTable1.Rows[0]["id_user"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
    }
}
