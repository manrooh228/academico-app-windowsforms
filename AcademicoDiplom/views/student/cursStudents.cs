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
    public partial class cursStudents : Form
    {
        int idC;
        private Label loginLabel = new Label();
        Database database = new Database();
        public cursStudents(int idCurs)
        {
            InitializeComponent();
            this.idC = idCurs;
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        private void IntComp()
        {
            database.openConnection();

            string query = @"
SELECT c.*, s.*
FROM Curs c
JOIN CourseStudents cs ON c.id_curs = cs.id_curs
JOIN Students s ON cs.id_student = s.id_student
WHERE c.id_curs = @idcursLabel;
";

            SqlCommand command = new SqlCommand(query, database.GetConnection());
            command.Parameters.AddWithValue("@idcursLabel", idC);
            SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);






            foreach (DataRow row in dataTable.Rows)
            {

                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.None;
                panel.Width = 350;
                panel.Height = 100;
                panel.BackColor = Color.White;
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
                label.ForeColor = Color.Gray;
                label.Text = $"ID: {row["id_student"]}\nАты-жөні: {row["name_student"]} {row["surname_student"]}\nНөмері: {row["number_student"]}";
                label.MaximumSize = new Size(250, 0);
                label.Padding = new Padding(0, 5, 0, 0);
                label.Dock = DockStyle.Right;
                label.Width = 250;
                panel.Controls.Add(label);


                panelContainer.Controls.Add(panel);
            }
        }
        private void cursStudents_Load(object sender, EventArgs e)
        {
            IntComp();
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            var a = new cursSettings(idC);
            a.TextBoxValue1 = loginLabel.Text;
            a.Show();
            this.Hide();
        }
    }
}
