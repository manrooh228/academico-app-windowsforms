using System.Data.SqlClient;
using System.Data;
using AcademicoDiplom.views.admin;
using AcademicoDiplom.views.noRole;
using AcademicoDiplom.views.student;
using AcademicoDiplom.views.teacher;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Timer = System.Windows.Forms.Timer;

namespace AcademicoDiplom
{
    public partial class loginForm : Form
    {
        Database dataBase = new Database();



        private System.Windows.Forms.Timer timer;
        private bool isMouseOverButton = false;
        private const float scaleFactor = 1.05f; // Фактор увеличения
        private const int animationInterval = 10; // Интервал таймера в миллисекундах
        private Size originalSize;
        private Point originalLocation;
        public loginForm()
        {
            InitializeComponent();
            timer = new Timer();
            originalSize = button1.Size;
            originalLocation = button1.Location;
            timer.Interval = animationInterval;
            timer.Tick += Timer_Tick;
            dataBase.openConnection();

            // Проверяем, заходил ли кто-то уже в систему

        }

        private void button1_Click(object sender, EventArgs e)
        {


            var username = usernameTextBox.Text;
            var password = passwordTextBox.Text;

            // Проверка логина и пароля

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select id_user, login_user, password_user, is_admin, is_teacher, is_student from Users where login_user = '{username}'";

            SqlCommand command = new SqlCommand(querystring, dataBase.GetConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);


            if (table.Rows.Count > 0)
            {
                bool isAdmin = Convert.ToBoolean(table.Rows[0]["is_admin"]);
                bool isTeacher = Convert.ToBoolean(table.Rows[0]["is_teacher"]);
                bool isStudent = Convert.ToBoolean(table.Rows[0]["is_student"]);

                if (password != Convert.ToString(table.Rows[0]["password_user"]))
                {
                    MessageBox.Show("Құпия сөз дұрыс емес!");
                }
                else if (isAdmin)
                {
                    adminMainForm adminWindow = new adminMainForm();
                    adminWindow.Show();
                    this.Hide();
                }
                else if (isTeacher)
                {
                    teacherHomeForm cashierWindow = new teacherHomeForm();
                    cashierWindow.TextBoxValue = usernameTextBox.Text; ;
                    cashierWindow.Show();
                    this.Hide();
                }
                else if (isStudent)
                {
                    studentHomeForm delieveryWindow = new studentHomeForm();
                    delieveryWindow.TextBoxValue = usernameTextBox.Text;
                    delieveryWindow.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Кош келдіңіз!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    noRoleMainForm userWindow = new noRoleMainForm();
                    userWindow.TextBoxValue = usernameTextBox.Text; // Передача значения из textBox1 на Form1 в textBox2 на Form2
                    userWindow.Show();
                    this.Hide();

                }
                //Id = Convert.ToInt32(table.Rows[0]["id_user"]);


            }
            else
            {
                MessageBox.Show("Мұндай аккаунт жоқ!", "ERROR111", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void RedirectUserBasedOnRole(int userId)
        {
            using (SqlConnection connection = dataBase.GetConnection())
            {


                string query = "SELECT is_admin, is_teacher, is_student, login_user FROM Users WHERE id_user = @userId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userId", userId);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    bool isAdmin = Convert.ToBoolean(reader["is_admin"]);
                    bool isTeacher = Convert.ToBoolean(reader["is_teacher"]);
                    bool isStudent = Convert.ToBoolean(reader["is_student"]);
                    string username = reader["login_user"].ToString();

                    if (isAdmin)
                    {
                        adminMainForm adminWindow = new adminMainForm();
                        adminWindow.Show();
                    }
                    else if (isTeacher)
                    {
                        teacherHomeForm teacherWindow = new teacherHomeForm();
                        teacherWindow.TextBoxValue = username;
                        teacherWindow.Show();
                    }
                    else if (isStudent)
                    {
                        studentHomeForm studentWindow = new studentHomeForm();
                        studentWindow.TextBoxValue = username;
                        studentWindow.Show();
                    }
                    else
                    {
                        MessageBox.Show("Кош келдіңіз!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        noRoleMainForm userWindow = new noRoleMainForm();
                        userWindow.TextBoxValue = username;
                        userWindow.Show();
                    }
                }
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
            registerForm regWindow = new registerForm();
            regWindow.Show();
            this.Hide();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {

        }



        private void button1_MouseEnter(object sender, EventArgs e)
        {
            isMouseOverButton = true;
            timer.Start();
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            isMouseOverButton = false;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (isMouseOverButton)
            {
                if (button1.Width < originalSize.Width * scaleFactor)
                {
                    int newWidth = (int)(button1.Width * 1.01);
                    int newHeight = (int)(button1.Height * 1.02);
                    button1.Size = new Size(newWidth, newHeight);
                    button1.Location = new Point(
                        originalLocation.X - (button1.Width - originalSize.Width) / 2,
                        originalLocation.Y - (button1.Height - originalSize.Height) / 2
                    );
                }
                else
                {
                    timer.Stop();
                }
            }
            else
            {
                if (button1.Width > originalSize.Width)
                {
                    int newWidth = (int)(button1.Width / 1.01);
                    int newHeight = (int)(button1.Height / 1.01);
                    button1.Size = new Size(newWidth, newHeight);
                    button1.Location = new Point(
                        originalLocation.X - (button1.Width - originalSize.Width) / 2,
                        originalLocation.Y - (button1.Height - originalSize.Height) / 2
                    );
                }
                else
                {
                    button1.Size = originalSize;
                    button1.Location = originalLocation;
                    timer.Stop();
                }
            }
        }



    }
}