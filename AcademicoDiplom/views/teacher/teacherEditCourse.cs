using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Label = System.Windows.Forms.Label;

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherEditCourse : Form
    {
        public teacherEditCourse()
        {
            InitializeComponent();
        }
        Database database = new Database();
        private Label idteacherLabel = new Label();
        private Label namecursLabel = new Label();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        public string namecurs
        {
            get { return namecursLabel.Text; }
            set { namecursLabel.Text = value; }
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
        private void teacherEditCourse_Load(object sender, EventArgs e)
        {
            database.openConnection();
            nameTextbox.Text = namecursLabel.Text;
            string getIdTeacherQuery = $"SELECT * from Curs where concat(id_curs,'') like '%{idcursLabel.Text}%'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                textBox1.Text = Convert.ToString(dataTable1.Rows[0]["object_curs"]);
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"
        UPDATE Curs
            SET name_curs = @NewName, 
                object_curs = @NewObject
            WHERE concat(id_curs, '') like @CourseId";

            using (SqlConnection connection = database.GetConnection())
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CourseId", $"%{idcursLabel.Text}%");
                command.Parameters.AddWithValue("@NewName", nameTextbox.Text);
                command.Parameters.AddWithValue("@NewObject", textBox1.Text);

                int rowsAffected = command.ExecuteNonQuery();
                MessageBox.Show($"{rowsAffected} rows updated.");
            }
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            teacherCursSettings a = new teacherCursSettings();
            a.idcurs = idcursLabel.Text;
            a.TextBoxValue1 = loginLabel.Text;
            a.namecurs = namecursLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            database.openConnection();
            string idc = idcursLabel.Text;
            

            if (!string.IsNullOrEmpty(idc))
            {
                var result = MessageBox.Show("Cіз кестені өшіргіңіз келе ме?", "Confirm Deletion", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM Curs WHERE concat(id_curs, '') = @CourseId";

                    using (SqlConnection connection = database.GetConnection())
                    {
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@CourseId", $"%{idc}%");

                        teacherMainForm a = new teacherMainForm();
                        a.TextBoxValue1 = loginLabel.Text;
                        a.Show();
                        this.Hide();

                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid course ID.");
            }
        }
    }
}
