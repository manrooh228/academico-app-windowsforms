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

namespace AcademicoDiplom
{
    public partial class changePassword : Form
    {
        public changePassword()
        {
            InitializeComponent();
        }
        private Label loginLabel = new Label();
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string newPassword = textBox1.Text;

            // Валидация пароля
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }

            // Получение текущего логина пользователя
            string currentUserLogin = loginLabel.Text; // Напишите этот метод для получения текущего логина

            // Обновление пароля в базе данных
            UpdateUserPassword(currentUserLogin, newPassword);

            this.Hide();
        }
        private void UpdateUserPassword(string login, string newPassword)
        {
            using (SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-4JG7JH0\SQLEXPRESS; Initial Catalog=Diplom; Integrated Security=True"))
            {
                connection.Open();

                string query = "UPDATE Users SET password_user = @newPassword WHERE login_user = @login";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@newPassword", newPassword);
                    command.Parameters.AddWithValue("@login", login);

                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Құпия сөз өзгертілді.");
        }

    }
}
