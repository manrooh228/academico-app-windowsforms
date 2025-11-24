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

namespace AcademicoDiplom.views.admin
{
    public partial class adminQueryForm : Form
    {
        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        Database database = new Database();
        public adminQueryForm()
        {
            InitializeComponent();
            InitializeComponents();
        }
        private void InitializeComponents()
        {

            panelContainer = new FlowLayoutPanel();
            panelContainer.Dock = DockStyle.Fill; // Заполняет оставшееся пространство под topPanel
            panelContainer.FlowDirection = FlowDirection.LeftToRight;
            panelContainer.AutoScroll = true; // Включаем автоматическую прокрутку

            Controls.Add(panelContainer);
            Controls.Add(topPanel);




            database.openConnection();

            //SELECT id_query, type_query, text_query FROM queryRole
            string query = "SELECT id_query, type_query, text_query FROM queryRole";

            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);




            panel2.Controls.Add(label2);
            panelContainer.Controls.Add(panel2);

            panel3.Controls.Add(label3);
            panelContainer.Controls.Add(panel3);



            panelContainer.Controls.Add(panel5);
            panel5.Controls.Add(label5);

            foreach (DataRow row in dataTable.Rows)
            {
                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Width = 350;
                panel.Height = 170;
                panel.Margin = new Padding(10, 10, 0, 0);

                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_query"]}\nТүру: {row["type_query"]}\nСұрау: {row["text_query"]}";
                label.MaximumSize = new Size(250, 0);
                label.Dock = DockStyle.Fill;
                panel.Controls.Add(label);

                Button deleteButton = new Button();
                deleteButton.Text = "Oк";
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

        public void DeleteQuery(int id)
        {
            try
            {
                // Открываем соединение с базой данных

                database.openConnection();

                // SQL-запрос для удаления записи по id_query
                string query = $"DELETE FROM queryRole WHERE id_query = {id}";

                // Создаем команду для выполнения запроса
                using (SqlCommand command = new SqlCommand(query, database.GetConnection()))
                {
                    // Выполняем команду
                    int rowsAffected = command.ExecuteNonQuery();

                    // Проверяем, была ли удалена хотя бы одна запись
                    if (rowsAffected > 0)
                    {
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Error", "Error ocured during the process");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
        private void adminQueryForm_Load(object sender, EventArgs e)
        {

        }
        private void label_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            adminMainForm a = new adminMainForm();
            a.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            adminEventsForm a = new adminEventsForm();
            a.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            adminMainForm a = new adminMainForm();
            a.Show();
            this.Hide();
        }

        private void label5_Click_1(object sender, EventArgs e)
        {
            adminEventsForm a = new adminEventsForm();
            a.Show();
            this.Hide();
        }
    }
}
