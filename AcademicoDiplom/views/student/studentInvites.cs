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
    public partial class studentInvites : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        private Label idstudentLabel = new Label();
        private Label namecursLabel = new Label();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        Database database = new Database();
        public studentInvites()
        {
            InitializeComponent();
            IntComp();
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void IntComp()
        {

            panelContainer = new FlowLayoutPanel();
            panelContainer.Dock = DockStyle.Fill; // Заполняет оставшееся пространство под topPanel
            panelContainer.FlowDirection = FlowDirection.LeftToRight;
            panelContainer.AutoScroll = true; // Включаем автоматическую прокрутку

            Controls.Add(panelContainer);
            Controls.Add(topPanel);




            database.openConnection();

            //SELECT id_query, type_query, text_query FROM queryRole
            string query = $"select * from queryInvite where concat (id_student, text_query) like '%{idstudentLabel.Text}%'";

            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);


            panel1.Controls.Add(label1);
            panel1.Controls.Add(backLabel);
            panelContainer.Controls.Add(panel1);


            foreach (DataRow row in dataTable.Rows)
            {
                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Width = 350;
                panel.Height = 150;
                panel.Margin = new Padding(10, 10, 0, 0);

                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_query"]}\n\nСұрау: {row["text_query"]}";
                label.MaximumSize = new Size(250, 0);
                label.Dock = DockStyle.Fill;
                panel.Controls.Add(label);

                Button confirmButton = new Button();
                confirmButton.Text = "Confirm";
                confirmButton.Click += (sender, e) =>
                {
                    // Получение id_query из данных строки
                    int id = Convert.ToInt32(row["id_student"]);
                    int idt = Convert.ToInt32(row["id_teacher"]);
                    int id1 = Convert.ToInt32(row["id_query"]);
                    int idc = Convert.ToInt32(row["id_curs"]);
                    Confirm(id, idt, idc);
                    DeleteQuery(id1);
                    // После удаления, удаляем панель из контейнера
                    panelContainer.Controls.Remove(panel);
                };
                confirmButton.Dock = DockStyle.Bottom;
                panel.Controls.Add(confirmButton);

                panelContainer.Controls.Add(panel);

                Button deleteButton = new Button();
                deleteButton.Text = "Decline";
                deleteButton.Click += (sender, e) =>
                {
                    // Получение id_query из данных строки
                    int id = Convert.ToInt32(row["id_query"]);

                    DeleteQuery(id);

                    // После удаления, удаляем панель из контейнера
                    panelContainer.Controls.Remove(panel);
                };
                deleteButton.Dock = DockStyle.Bottom;
                panel.Controls.Add(deleteButton);

                panelContainer.Controls.Add(panel);
            }
        }

        public void DeleteQuery(int id1)
        {
            try
            {
                // Открываем соединение с базой данных

                database.openConnection();

                // SQL-запрос для удаления записи по id_query
                string query = $"DELETE FROM queryInvite WHERE id_query = {id1}";

                // Создаем команду для выполнения запроса
                using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
                {
                    // Выполняем команду
                    int rowsAffected = command.ExecuteNonQuery();

                    // Проверяем, была ли удалена хотя бы одна запись
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Жауабіңізға рақмет!", "Прогресс");
                    }
                    else
                    {
                        MessageBox.Show("Не удалось найти Query с указанным ID.", "Ошибка");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении запроса: {ex.Message}", "Ошибка");
            }
        }

        private void Confirm(int id, int idt, int idc)
        {

            database.openConnection();
            getnamecurs(idc);
            var name = namecursLabel.Text;


            if (name == "")
            {
                MessageBox.Show("error!");
            }
            else
            {

                var addQuery = $"INSERT INTO CourseStudents(id_curs, id_student) VALUES('{idc}','{id}')";


                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Қош келдіңіз. Бұл сабақты Менің сабақтарым парақшасында көре аласыз!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            database.closeConnection();
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            var a = new studentSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void studentInvites_Load(object sender, EventArgs e)
        {
            getuserid();
        }

        private void getuserid()
        {


            string getIdTeacherQuery = $"SELECT * from Users where login_user = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudentLabel.Text = dataTable1.Rows[0]["id_user"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }

        private void getnamecurs(int id)
        {

            string getIdTeacherQuery = $"SELECT * from Curs where id_curs = '{id}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                namecursLabel.Text = dataTable1.Rows[0]["name_curs"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
    }
}
