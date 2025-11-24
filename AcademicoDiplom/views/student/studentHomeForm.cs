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
    public partial class studentHomeForm : Form
    {
        private Label loginLabel = new Label();
        Database database = new Database();
        public studentHomeForm()
        {
            InitializeComponent();
            loaddata();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void studentHomeForm_Load(object sender, EventArgs e)
        {

        }

        private void loaddata()
        {
            DataTable dataTable = GetStudentCoursesFromDatabase();
            HashSet<int> processedIds = new HashSet<int>();

            foreach (DataRow row in dataTable.Rows)
            {
                int courseId = Convert.ToInt32(row["id_event"]);

                // Проверка, был ли уже обработан этот курс
                if (processedIds.Contains(courseId))
                {
                    continue; // Пропускаем дублирующий курс
                }

                // Добавляем идентификатор курса в набор
                processedIds.Add(courseId);

                Panel panel = new Panel
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Width = 330,
                    Height = 105,
                    Margin = new Padding(10, 5, 0, 0)
                };

                Label label = new Label
                {
                    Padding = new Padding(5, 10, 0, 0),
                    Font = new Font("Segoe UI", 12, FontStyle.Regular),
                    ForeColor = Color.DimGray,
                    Text = $"{row["name_event"]} деп аталатын {row["object_event"]} бойынша жана олимпиада {row["city_event"]} каласында отеди. Олимпиада {row["type_event"]} форматында отеди",
                    MaximumSize = new Size(325, 0),
                    Dock = DockStyle.Fill
                };
                panel.Controls.Add(label);



                panelContainer.Controls.Add(panel);
            }
        }
        private DataTable GetStudentCoursesFromDatabase()
        {
            DataTable dataTable = new DataTable();

            string query = @"select * from Events";


            using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable);
            }

            return dataTable;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            profileStudent a = new profileStudent();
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

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}
