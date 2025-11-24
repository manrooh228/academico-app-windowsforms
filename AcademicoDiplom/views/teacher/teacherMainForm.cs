using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using AcademicoDiplom.views.noRole;
using System.Reflection.Emit;
using Label = System.Windows.Forms.Label;

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherMainForm : Form
    {

        private VScrollBar vScrollBar;
        private Panel topPanel;
        Database database = new Database();
        Label idcursLabel = new Label();
        Label loginLabel = new Label();
        int idteacher;
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public string TextBoxValue1
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public teacherMainForm()
        {
            InitializeComponent();
            
        }
        
        private void LoadSubjects()
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Получаем предметы, где id_teacher = заданному значению
                string subjectsQuery = "SELECT * FROM Subjects WHERE id_teacher = @teacherId";
                SqlCommand subjectsCommand = new SqlCommand(subjectsQuery, connection);
                subjectsCommand.Parameters.AddWithValue("@teacherId", idteacher);
                SqlDataAdapter subjectsAdapter = new SqlDataAdapter(subjectsCommand);
                DataTable subjectsTable = new DataTable();
                subjectsAdapter.Fill(subjectsTable);

                foreach (DataRow subjectRow in subjectsTable.Rows)
                {
                    FlowLayoutPanel subjectPanel = new FlowLayoutPanel();
                    subjectPanel.BorderStyle = BorderStyle.None;
                    subjectPanel.Size = new Size(320, 220);
                    subjectPanel.FlowDirection = FlowDirection.TopDown;
                    subjectPanel.BackColor = SystemColors.Control;

                    Panel topPanel = new Panel();
                    topPanel.BorderStyle = BorderStyle.None;
                    topPanel.Size = new Size(320, 55);
                    topPanel.Dock = DockStyle.Top;

                    Label subjectLabel = new Label();
                    subjectLabel.Text = subjectRow["name_subject"].ToString();
                    subjectLabel.Font = new Font("Arial", 14, FontStyle.Bold);
                    subjectLabel.Dock = DockStyle.Top;
                    subjectLabel.Padding = new Padding(5, 5, 0, 0);
                    subjectLabel.Margin = new Padding(0, 0, 0, 2);
                    subjectPanel.Controls.Add(topPanel);

                    Label descLabel = new Label();
                    descLabel.Text = subjectRow["desc_subject"].ToString();
                    descLabel.Dock = DockStyle.Fill;
                    descLabel.Font = new Font("Arial", 11, FontStyle.Regular);
                    descLabel.ForeColor = Color.LightSlateGray;
                    descLabel.Padding = new Padding(5, 10, 0, 0);
                    /*
                    Label deleteButton = new Label();
                    deleteButton.Text = ">";
                    deleteButton.ForeColor = Color.DarkCyan;
                    deleteButton.Font = new Font("Arial", 16, FontStyle.Bold);
                    deleteButton.Click += (sender, e) =>
                    {
                        
                    };
                    deleteButton.TextAlign = ContentAlignment.MiddleCenter;
                    deleteButton.Location = new Point(280, 0);
                    deleteButton.Size = new Size(25, 25);
                    topPanel.Controls.Add(deleteButton);*/
                    topPanel.Controls.Add(descLabel);
                    topPanel.Controls.Add(subjectLabel);

                    FlowLayoutPanel curPanel = new FlowLayoutPanel();
                    curPanel.Size = new Size(320, 150);
                    curPanel.FlowDirection = FlowDirection.TopDown;
                    curPanel.AutoScroll = true;

                    // Загружаем курсы для текущего предмета
                    LoadCurs(curPanel, Convert.ToInt32(subjectRow["id_subject"]));

                    // Добавляем кнопку "+" после загрузки курсов
                    AddAddButton(curPanel, Convert.ToInt32(subjectRow["id_subject"]));

                    subjectPanel.Controls.Add(curPanel);
                    panelContainer.Controls.Add(subjectPanel);
                }
            }
        }
        private void LoadCurs(FlowLayoutPanel subjectPanel, int subjectId)
        {
            // Подключение к базе данных
            string connectionString = "Data Source=DESKTOP-4JG7JH0\\SQLEXPRESS;Initial Catalog=Diplom;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Получаем курсы для текущего предмета
                string cursQuery = "SELECT * FROM Curs WHERE id_subject = @subjectId";
                SqlCommand cursCommand = new SqlCommand(cursQuery, connection);
                cursCommand.Parameters.AddWithValue("@subjectId", subjectId);
                SqlDataAdapter cursAdapter = new SqlDataAdapter(cursCommand);
                DataTable cursTable = new DataTable();
                cursAdapter.Fill(cursTable);

                foreach (DataRow cursRow in cursTable.Rows)
                {
                    Panel cursPanel = new Panel();
                    cursPanel.BorderStyle = BorderStyle.FixedSingle;
                    cursPanel.Padding = new Padding(5);
                    cursPanel.Margin = new Padding(5);
                    cursPanel.BackColor = Color.White;
                    cursPanel.Size = new Size(200, 100);

                    cursPanel.Click += (sender, e) =>
                    {
                        int id = Convert.ToInt32(cursRow["id_curs"]);
                        var name = cursRow["name_curs"].ToString();
                        buttonclick(id, name);
                    };
                    Label cursNameLabel = new Label();
                    cursNameLabel.Dock = DockStyle.Fill;
                    cursNameLabel.Padding = new Padding(5, 10, 0, 0);
                    cursNameLabel.Font = new Font("Arial", 12, FontStyle.Bold);
                    cursNameLabel.Text = "Топ: " + cursRow["name_curs"].ToString();
                    cursNameLabel.AutoSize = true;
                    cursPanel.Controls.Add(cursNameLabel);

                    Label cursObjectLabel = new Label();
                    cursObjectLabel.Dock = DockStyle.Fill;
                    cursObjectLabel.Padding = new Padding(5, 35, 0, 0);
                    cursObjectLabel.Font = new Font("Arial", 12, FontStyle.Regular);
                    cursObjectLabel.ForeColor = Color.LightSlateGray;
                    cursObjectLabel.Text = "Түрі: " + cursRow["object_curs"].ToString();
                    cursObjectLabel.AutoSize = true;
                    cursPanel.Controls.Add(cursObjectLabel);

                    subjectPanel.Controls.Add(cursPanel);
                }
            }
        }
        public void buttonclick(int id, string name)
        {
            string cursConverted = Convert.ToString(id);
            string name1 = Convert.ToString(name);
            idcursLabel.Text = cursConverted;


            teacherCursForm a = new teacherCursForm();
            a.idcurs = idcursLabel.Text;
            a.namecurs = name1;
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }
        private void AddAddButton(FlowLayoutPanel subjectPanel, int subjectId)
        {
            Panel addPanel = new Panel();
            addPanel.BorderStyle = BorderStyle.FixedSingle;
            addPanel.Padding = new Padding(5);
            addPanel.Margin = new Padding(5);
            addPanel.BackColor = Color.White;
            addPanel.Size = new Size(200, 100);

            Label addButton = new Label();
            addButton.Text = "+";
            addButton.ForeColor = Color.DarkCyan;
            addButton.Font = new Font("Arial", 22, FontStyle.Bold);
            addButton.TextAlign = ContentAlignment.MiddleCenter;
            addButton.Dock = DockStyle.Fill;
            addButton.Click += (sender, e) =>
            {
                // Действие при нажатии на кнопку "+"
                AddNewCurs(subjectId);
            };

            addPanel.Controls.Add(addButton);
            subjectPanel.Controls.Add(addPanel);
        }
        private void AddNewCurs(int subjectId)
        {
            // Открываем форму для добавления нового курса
            teacherAddCurs a = new teacherAddCurs(subjectId);
            a.getTeacherLogin = loginLabel.Text;
            a.Show();
            this.Hide();
        }
        private void teacherMainForm_Load(object sender, EventArgs e)
        {

            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idteacher = Convert.ToInt32(dataTable1.Rows[0]["id_user"]);
                LoadSubjects();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            profileTeacher a = new profileTeacher();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var a = new addSubjectForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            teacherHomeForm a = new teacherHomeForm();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            profileTeacher a = new profileTeacher();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var a = new teacherSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
