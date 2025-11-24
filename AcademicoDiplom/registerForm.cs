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
using Timer = System.Windows.Forms.Timer;

namespace AcademicoDiplom
{
    public partial class registerForm : Form
    {
        Database database = new Database();



        private System.Windows.Forms.Timer timer;
        private bool isMouseOverButton = false;
        private const float scaleFactor = 1.05f; // Фактор увеличения
        private const int animationInterval = 10; // Интервал таймера в миллисекундах
        private Size originalSize;
        private Point originalLocation;
        public registerForm()
        {
            InitializeComponent();
            timer = new Timer();
            originalSize = button1.Size;
            originalLocation = button1.Location;
            timer.Interval = animationInterval;
            timer.Tick += Timer_Tick;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            long iin;
            if (iinTextBox.Text.Length != 12)
            {
                MessageBox.Show("ИИН должен содержать 12 цифр!", "Ошибка");
                return;
            }
            else
            {
                if (!long.TryParse(iinTextBox.Text, out iin))
                {
                    MessageBox.Show("Неправильный формат ИИН!", "Ошибка");
                    return;
                }
            }
            var password = passwordTextBox.Text;
            var login = usernameTextBox.Text;


            if (checkuser())
            {
                return;
            }
            else
            {

                string querystring = $"insert into users(iin_user, login_user, password_user) values({iin},'{login}','{password}')";

                SqlCommand command = new SqlCommand(querystring, database.GetConnection());

                database.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Аккаунт сәтті қосылды!", "SUCCESS");
                    loginForm loginForm = new loginForm();
                    loginForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("АККАУНТ ҚОСЫЛМАДЫ!!!!!", "ERROR228");
                }
                database.closeConnection();


            }
        }

        private Boolean checkuser()
        {
            long iin;
            if (!long.TryParse(iinTextBox.Text, out iin))
            {
                MessageBox.Show("Неправильный формат ИИН!", "Ошибка");
            }

            var loginUser = usernameTextBox.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select * from Users where iin_user = {iin} and login_user = '{loginUser}'";

            SqlCommand command = new SqlCommand(querystring, database.GetConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Account already been created!");
                return true;
            }
            else
            {
                return false;
            }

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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            var a = new loginForm();
            a.Show();
            this.Hide();
        }
    }
}
