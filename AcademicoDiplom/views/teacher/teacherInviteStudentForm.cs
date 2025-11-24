using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

namespace AcademicoDiplom.views.teacher
{
    public partial class teacherInviteStudentForm : Form
    {
        private Label idteacherLabel = new Label();

        private VScrollBar vScrollBar;
        private Panel topPanel;
        private Label namecursLabel = new Label();
        private Label idcursLabel = new Label();
        private Label loginLabel = new Label();
        private Label name = new Label();
        private Label surname = new Label();

        Database database = new Database();
        public teacherInviteStudentForm()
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
        private void IntComp()
        {
            UpdateStudentPanels(); // Инициализация панели студентов при загрузке формы
        }

        private void UpdateStudentPanels()
        {
            database.openConnection();
            string query = "SELECT * FROM Students WHERE name_student LIKE @searchText OR surname_student LIKE @searchText";
            SqlCommand command = new SqlCommand(query, database.GetConnection());
            command.Parameters.AddWithValue("@searchText", $"%{textBox1.Text}%");
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            panelContainer.Controls.Clear();

            foreach (DataRow row in dataTable.Rows)
            {
                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Width = 350;
                panel.Height = 150;
                panel.Margin = new Padding(10, 10, 0, 0);

                FlowLayoutPanel picturePanel = new FlowLayoutPanel();
                picturePanel.Dock = DockStyle.Left;
                picturePanel.Width = 75;
                panel.Controls.Add(picturePanel);
                PictureBox selectedPictureBox = new PictureBox();
                selectedPictureBox.Image = Image.FromFile(row["profile_picture"].ToString());
                selectedPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                selectedPictureBox.Width = 75;
                selectedPictureBox.Height = 75;
                picturePanel.Controls.Add(selectedPictureBox);

                Label label = new Label();
                label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                label.Text = $"ID: {row["id_student"]}\nName Student: {row["name_student"]} {row["surname_student"]} \n Топ: {row["group_student"]}";
                label.MaximumSize = new Size(250, 0);
                label.Dock = DockStyle.Right;
                label.Width = 250;
                panel.Controls.Add(label);

                Button inviteButton = new Button();
                inviteButton.Text = "Invite Student";
                inviteButton.Click += (sender, e) =>
                {
                    // Получение id_student из данных строки
                    int id = Convert.ToInt32(row["id_student"]);
                    Invite(id);
                };
                inviteButton.Dock = DockStyle.Bottom;
                panel.Controls.Add(inviteButton);

                panelContainer.Controls.Add(panel);
            }

            database.closeConnection();
        }
        private void Invite(int idStudent)
        {
            database.openConnection();
            var addQuery = $"insert into queryInvite (text_query, id_curs,id_teacher, id_student) values ('{surname.Text} {name.Text} сизди {namecursLabel.Text}-га шакырып жатыр!','{idcursLabel.Text}','{idteacherLabel.Text}',{idStudent})";
            var command = new SqlCommand(addQuery, database.GetConnection());
            command.ExecuteNonQuery();
            database.closeConnection();
            MessageBox.Show("Сіздің сұрауныз студентке жеткізілді, өтініш күте тұрыныз.\nPlease Wait");
        }
        private void teacherInviteStudentForm_Load(object sender, EventArgs e)
        {

            string getIdTeacherQuery = $"SELECT * from Teachers where login_teacher = '{loginLabel.Text}'";

            SqlCommand command1 = new SqlCommand(getIdTeacherQuery, database.GetConnection());
            SqlDataAdapter adapter1 = new SqlDataAdapter(command1);

            DataTable dataTable1 = new DataTable();
            adapter1.Fill(dataTable1);

            if (dataTable1.Rows.Count > 0)
            {
                idteacherLabel.Text = dataTable1.Rows[0]["id_teacher"].ToString();
                name.Text = dataTable1.Rows[0]["name_teacher"].ToString();
                surname.Text = dataTable1.Rows[0]["surname_teacher"].ToString();
            }
            else
            {
                MessageBox.Show("ERORR", "ERROR");
                this.Hide();
            }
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateStudentPanels();
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
