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

namespace AcademicoDiplom.views.noRole
{
    public partial class imStudent : Form
    {
        Database database = new Database();
        Label idLoginlabel = new Label();
        public imStudent()
        {
            InitializeComponent();
        }
        public string TextBoxValueStudent
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }
        private void imStudent_Load(object sender, EventArgs e)
        {
            experienceCombo.KeyPress += (sender, e) => e.Handled = true;


            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{label1.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idLoginlabel.Text = dataTable1.Rows[0]["id_user"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            noRoleMainForm frm = new noRoleMainForm();
            frm.TextBoxValue1 = label1.Text;
            frm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            database.openConnection();
            var id = idLoginlabel.Text;
            var login = label1.Text;
            var name = nameTextbox.Text;
            var sur = surnameTextbox.Text;
            var num = numberTextbox.Text;
            var obj = objectTextbox.Text;
            var experience = experienceCombo.Text;



            string proverka1 = nameTextbox.Text;
            string proverka2 = surnameTextbox.Text;
            string proverka5 = numberTextbox.Text;
            string proverka3 = objectTextbox.Text;
            string proverka4 = experienceCombo.Text;

            if (proverka1 == "")
            {
                MessageBox.Show("Erorr enter your name!");
            }
            else if (proverka2 == "")
            {
                MessageBox.Show("Error enter your surname!");
            }
            else if (proverka3 == "")
            {
                MessageBox.Show("Error enter your name object!");
            }
            else if (proverka4 == "")
            {
                MessageBox.Show("Error select your experience!");
            }
            else if (proverka5 == "")
            {
                MessageBox.Show("Error enter your number!");
            }
            else
            {
                var addQuery = $"insert into Teachers (id_teacher, login_teacher, name_teacher, surname_teacher, number_teacher, objects_teacher, stash_teacher) values ('{id}','{login}', '{name}', '{sur}','{num}','{obj}','{experience}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                var addQuery1 = $"insert into queryRole(type_query, text_query) values ('Teacher role request', 'login: {login}, толык аты {name} {sur}, оку саласы {obj}, тажирибеси {experience}')";

                var command1 = new SqlCommand(addQuery1, database.GetConnection());
                command1.ExecuteNonQuery();

                MessageBox.Show("Thank you for registering, please wait until your request is processed!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
            database.closeConnection();
        }
    }
}
