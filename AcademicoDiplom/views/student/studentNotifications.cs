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
    public partial class studentNotifications : Form
    {
        private Label loginLabel = new Label();
        public studentNotifications()
        {
            InitializeComponent();
            IntComp();
        }
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        private Label idstudentLabel = new Label();
        private Label namecursLabel = new Label();
        private Label idcursLabel = new Label();
        Database database = new Database();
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
            string query = $"select * from studentNotifications where concat (name_student, text_query) like '%{idstudentLabel.Text}%'";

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
                panel.Height = 100;
                panel.Margin = new Padding(10, 10, 0, 0);

                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_query"]}\nХабарлама: {row["text_query"]}";
                label.MaximumSize = new Size(250, 0);
                label.Dock = DockStyle.Fill;
                panel.Controls.Add(label);
                panelContainer.Controls.Add(panel);

                Button deleteButton = new Button();
                deleteButton.Text = "x";
                deleteButton.Click += (sender, e) =>
                {
                    // Получение id_query из данных строки
                    int id = Convert.ToInt32(row["id_query"]);

                    DeleteQuery(id);

                    // После удаления, удаляем панель из контейнера
                    panelContainer.Controls.Remove(panel);
                };
                deleteButton.TextAlign = ContentAlignment.MiddleCenter;
                deleteButton.Location = new Point(320, 5);
                deleteButton.Size = new Size(25, 25);


                panel.Controls.Add(deleteButton);

                panelContainer.Controls.Add(panel);
            }
        }
        private void studentNotifications_Load(object sender, EventArgs e)
        {
            string getIdTeacherQuery = $"SELECT * from Students where login_student = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idstudentLabel.Text = dataTable1.Rows[0]["name_student"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
        }
        public void DeleteQuery(int id1)
        {
            try
            {
                // Открываем соединение с базой данных

                database.openConnection();

                // SQL-запрос для удаления записи по id_query
                string query = $"DELETE FROM studentNotifications WHERE id_query = {id1}";

                // Создаем команду для выполнения запроса
                using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
                {
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            var a = new studentSettings();
            a.TextBoxValue = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
