using System;
using System.Collections;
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
using Button = System.Windows.Forms.Button;
using Label = System.Windows.Forms.Label;

namespace AcademicoDiplom.views.student
{
    public partial class studentCourseForm : Form
    {

        private VScrollBar vScrollBar;
        private Panel topPanel;
        Database database = new Database();
        private FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        private Label idstudentLabel = new Label();
        private Label group = new Label();
        private Label prof = new Label();
        private Label name = new Label();
        private Label surname = new Label();
        public studentCourseForm()
        {

            database.openConnection();
            InitializeComponent();

        }
        public string TextBoxValue1
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private Panel CreateCoursePanel(DataRow row, HashSet<int> processedIds, string timePeriod)
        {

            int courseId = Convert.ToInt32(row["id_curs"]);

            if (processedIds.Contains(courseId))
            {
                return null; // Пропускаем дублирующий курс
            }

            // Добавляем идентификатор курса в набор
            processedIds.Add(courseId);

            Panel panel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Width = 350,
                Height = 120,
                Margin = new Padding(10, 10, 0, 0)
            };

            Label label = new Label
            {
                Padding = new Padding(5, 10, 0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Text = $"ID: {row["id_curs"]}\nТоп: {row["name_curs"]}\nТүрі: {row["object_curs"]}",
                MaximumSize = new Size(250, 0),
                Dock = DockStyle.Fill
            };
            panel.Controls.Add(label);

            Button deleteButton = new Button
            {
                Text = "Cұрау жіберу",
                Dock = DockStyle.Bottom,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.DarkCyan
            };
            deleteButton.Click += (sender, e) =>
            {
                int id = Convert.ToInt32(row["id_curs"]);
                SendRequest(id);
            };
            panel.Controls.Add(deleteButton);



            return panel;
        }
        private void UpdateCoursePanels()
        {
            // Очистите существующие панели
            panelContainer.Controls.Clear();

            // Получите данные курсов
            DataTable dataTable = GetDataFromDatabase(); // Ваш метод для получения данных курсов
            HashSet<int> processedIds = new HashSet<int>();
            string timePeriod = textBox1.Text;

            foreach (DataRow row in dataTable.Rows)
            {
                Panel panel = CreateCoursePanel(row, processedIds, timePeriod);

                panelContainer.Controls.Add(panel);

            }
        }
        private void studentCourseForm_Load(object sender, EventArgs e)
        {
            UpdateCoursePanels();
            string getIdTeacherQuery = $"SELECT * from Students where login_student = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudentLabel.Text = dataTable1.Rows[0]["id_student"].ToString();
                group.Text = dataTable1.Rows[0]["group_student"].ToString();
                prof.Text = dataTable1.Rows[0]["profession_student"].ToString();
                name.Text = dataTable1.Rows[0]["name_student"].ToString();
                surname.Text = dataTable1.Rows[0]["surname_student"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
        private DataTable GetDataFromDatabase()
        {
            DataTable dataTable = new DataTable();
            // Создание объекта SqlCommand
            string query = "SELECT * FROM Curs WHERE name_curs LIKE @courseName";
            SqlCommand command = new SqlCommand(query, database.GetConnection());
            command.Parameters.AddWithValue("@courseName", $"%{textBox1.Text}%");
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            adapter.Fill(dataTable);
            return dataTable;
        }







        private void SendRequest(int id)
        {
            database.openConnection();
            var addQuery = $"insert into queryCourse (text_query, id_curs, id_student) values ('{group.Text} тобынан {surname.Text} {name.Text} сиздин программынызга киргиси келеди','{id}','{idstudentLabel.Text}')";
            var command = new SqlCommand(addQuery, database.GetConnection());
            command.ExecuteNonQuery();
            database.closeConnection();
            MessageBox.Show("Сіздің сұрауңыз өнделіп жатыр!");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            studentMainForm a = new studentMainForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            studentTeachersForm a = new studentTeachersForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            studentStudyForm a = new studentStudyForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateCoursePanels();

        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
