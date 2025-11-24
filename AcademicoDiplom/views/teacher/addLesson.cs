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
    public partial class addLesson : Form
    {
        Database database = new Database();
        private Label loginLabel = new Label();
        private Label idteacherLabel = new Label();
        private Label idcursLabel = new Label();
        private Label namecursLabel = new Label();
        public addLesson()
        {
            InitializeComponent();
        }
        public string namecurs
        {
            get { return namecursLabel.Text; }
            set { namecursLabel.Text = value; }
        }
        public string TextBoxValue1
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public string idcurs
        {
            get { return idcursLabel.Text; }
            set { idcursLabel.Text = value; }
        }
        private void addLesson_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {

            database.openConnection();
            var idc = idcursLabel.Text;
            var id = idteacherLabel.Text;
            var name = nameTextbox.Text;
            var obj = objTextbox.Text;
            var date = dateTimePicker1.Text;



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
            else if (date == "")
            {
                MessageBox.Show("Дата таңдаңыз!", "Қате", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var addQuery = $"insert into Lessons (date_lesson, name_lesson, text_lesson, id_teacher, id_curs) values ('{date}','{name}', '{obj}', '{id}','{idc}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Жаңа сабақ сәтті қосылды!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                teacherCursForm a = new teacherCursForm();
                a.namecurs = namecursLabel.Text;
                a.idcurs = idcursLabel.Text;
                a.TextBoxValue1 = loginLabel.Text;
                a.Show();
            }
            database.closeConnection();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            var a = new teacherCursForm();
            a.TextBoxValue1 = loginLabel.Text;
            a.idcurs = idcursLabel.Text;
            a.namecurs = namecursLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
