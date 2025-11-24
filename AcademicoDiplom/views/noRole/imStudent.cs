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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AcademicoDiplom.views.noRole
{
    public partial class imTeacher : Form
    {
        Database database = new Database();
        Label idLoginlabel = new Label();
        public imTeacher()
        {
            InitializeComponent();
        }
        public string TextBoxValueTeacher
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }
        private void imTeacher_Load(object sender, EventArgs e)
        {
            statusCombo.KeyPress += (sender, e) => e.Handled = true;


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
            var experience = statusCombo.Text;
            var curs = comboBox1.Text;
            var gr = grouptextBox.Text;
            var st = studytextBox.Text;




            string proverka1 = nameTextbox.Text;
            string proverka2 = surnameTextbox.Text;
            string proverka5 = numberTextbox.Text;
            string proverka4 = statusCombo.Text;

            if (proverka1 == "")
            {
                MessageBox.Show("Error!");
            }
            else if (proverka2 == "")
            {
                MessageBox.Show("Error!");
            }
            else if (proverka4 == "")
            {
                MessageBox.Show("Error!");
            }
            else if (proverka5 == "")
            {
                MessageBox.Show("Error!");
            }
            else if (curs == "")
            {
                MessageBox.Show("Error!");
            }
            else if (gr == "")
            {
                MessageBox.Show("Error!");
            }
            else if (st == "")
            {
                MessageBox.Show("Error!");
            }
            else
            {
                var addQuery = $"insert into Students (id_student, login_student, name_student, surname_student, number_student, profession_student, curs_student, group_student, study_place) values ('{id}','{login}', '{name}', '{sur}','{num}','{experience}','{curs}','{gr}','{st}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                var addQuery1 = $"insert into queryRole(type_query, text_query) values ('Student role request', 'login: {login},толык аты: {name} {sur} оку орны: {st}, топ: {gr}')";

                var command1 = new SqlCommand(addQuery1, database.GetConnection());
                command1.ExecuteNonQuery();

               MessageBox.Show("Cіздің сұрауныз өнделіп жатыр\nӨтініш администратор сізді верификациядан өткізу қажет!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
            database.closeConnection();
        }
    }
}
