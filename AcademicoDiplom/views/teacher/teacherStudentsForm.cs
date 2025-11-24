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

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherStudentsForm : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        private Label namecursLabel = new Label();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        Database database = new Database();
        public teacherStudentsForm()
        {
            InitializeComponent();
            IntComp();
        }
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
        private void backLabel_Click(object sender, EventArgs e)
        {
            teacherCursSettings a = new teacherCursSettings();
            a.idcurs = idcursLabel.Text;
            a.TextBoxValue1 = loginLabel.Text;
            a.namecurs = namecursLabel.Text;
            a.Show();
            this.Hide();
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

            string query = @"
SELECT c.*, s.*
FROM Curs c
JOIN CourseStudents cs ON c.id_curs = cs.id_curs
JOIN Students s ON cs.id_student = s.id_student
WHERE CONCAT(c.name_curs, c.id_curs) LIKE @idcursLabel;
";

            SqlCommand command = new SqlCommand(query, database.GetConnection());
            command.Parameters.AddWithValue("@idcursLabel", $"%{idcursLabel.Text}%");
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
                panel.Height = 120;
                panel.Margin = new Padding(10, 10, 0, 0);
                panel.BackColor = Color.White;

                FlowLayoutPanel picturePanel = new FlowLayoutPanel();
                picturePanel.Dock = DockStyle.Left;
                picturePanel.Width = 100;
                panel.Controls.Add(picturePanel);
                PictureBox selectedPictureBox = new PictureBox();
                selectedPictureBox.Image = Image.FromFile(row["profile_picture"].ToString());
                selectedPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                selectedPictureBox.Width = 75;
                selectedPictureBox.Height = 75;
                selectedPictureBox.Padding = new Padding(5, 5, 0, 0);
                picturePanel.Controls.Add(selectedPictureBox);


                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_student"]}\nАты-жөні: {row["name_student"]} {row["surname_student"]}\nНөмері: {row["number_student"]}";
                label.MaximumSize = new Size(250, 0);
                label.Padding = new Padding(0, 5, 0, 0);
                label.Dock = DockStyle.Right;
                label.Width = 250;
                panel.Controls.Add(label);

                Button deleteButton = new Button();
                deleteButton.Text = "Delete";
                deleteButton.Click += (sender, e) =>
                {
                    // Получение id_query из данных строки
                    int id = Convert.ToInt32(row["id_student"]);

                    DeleteStudent(id);

                    // После удаления, удаляем панель из контейнера
                    panelContainer.Controls.Remove(panel);
                };
                deleteButton.Dock = DockStyle.Bottom;
                panel.Controls.Add(deleteButton);

                panelContainer.Controls.Add(panel);
            }
        }

        private void teacherStudentsForm_Load(object sender, EventArgs e)
        {


        }
        public void DeleteStudent(int id)
        {
            try
            {
                // Открываем соединение с базой данных

                database.openConnection();

                // SQL-запрос для удаления записи по id_query
                string query = $"DELETE FROM CourseStudents WHERE id_student = {id}  and concat(id_curs, '') LIKE '%" + idcursLabel.Text + "%'";

                // Создаем команду для выполнения запроса
                using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
                {
                    // Выполняем команду
                    int rowsAffected = command.ExecuteNonQuery();

                    // Проверяем, была ли удалена хотя бы одна запись
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Студент сәтті өшірілді!", "Success");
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
    }
}
