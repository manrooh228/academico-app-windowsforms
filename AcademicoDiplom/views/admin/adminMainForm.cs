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
    public partial class adminMainForm : Form
    {

        Database database = new Database();

        int selectedRow;
        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_user", "id");
            dataGridView1.Columns.Add("IIN_user", "IIN");
            dataGridView1.Columns.Add("login_user", "Username");
            dataGridView1.Columns.Add("password_user", "Password");
            dataGridView1.Columns.Add("is_admin", "Admin");
            dataGridView1.Columns.Add("is_teacher", "Teacher");
            dataGridView1.Columns.Add("is_student", "Student");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }
        private void ClearFields()
        {
            idTextBox.Text = "";
            usernameTextbox.Text = "";
            passwordTextbox.Text = "";
            iinTextbox.Text = "";
            adminTextbox.Text = "";
            teacherTextbox.Text = "";
            studentTextbox.Text = "";
        }
        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetInt64(1), record.GetString(2), record.GetString(3), record.GetBoolean(4), record.GetBoolean(5), record.GetBoolean(6), RowState.ModifiedNew);


        }
        enum RowState
        {
            Existed,
            New,
            Modified,
            ModifiedNew,
            Deleted
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from Users";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSinleRow(dgw, reader);
            }
            reader.Close();
        }
        public adminMainForm()
        {
            InitializeComponent();
        }

        private void adminMainForm_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);
        }










        private void deleteRow()
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[7].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[7].Value = RowState.Deleted;
        }

        private void Update()
        {
            database.openConnection();

            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {

                var rowState = (RowState)dataGridView1.Rows[index].Cells[7].Value;

                if (rowState == RowState.Existed)
                {

                    continue;
                }

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from Users where id_user = {id}";


                    var command = new SqlCommand(deleteQuery, database.GetConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();

                    var username = dataGridView1.Rows[index].Cells[2].Value.ToString();

                    var password = dataGridView1.Rows[index].Cells[3].Value.ToString();

                    var iin = dataGridView1.Rows[index].Cells[1].Value.ToString();

                    var adm = dataGridView1.Rows[index].Cells[4].Value.ToString();

                    var cas = dataGridView1.Rows[index].Cells[5].Value.ToString();

                    var del = dataGridView1.Rows[index].Cells[6].Value.ToString();

                    var changeQuery = $"update users set iin_user = '{iin}', login_user = '{username}', password_user = '{password}', is_admin = '{adm}', is_teacher = '{cas}', is_student = '{del}' where id_user = '{id}'";

                    var command = new SqlCommand(changeQuery, database.GetConnection());
                    command.ExecuteNonQuery();
                }
            }
            database.closeConnection();
        }


        private void Change()
        {
            var selectedRowIndex = dataGridView1.CurrentCell.RowIndex;

            var id = idTextBox.Text;
            var user = usernameTextbox.Text;
            var pass = passwordTextbox.Text;
            var abon = iinTextbox.Text;
            var adm = adminTextbox.Text;
            var cas = teacherTextbox.Text;
            var del = studentTextbox.Text;

            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {

                dataGridView1.Rows[selectedRowIndex].SetValues(id, abon, user, pass, adm, cas, del);
                dataGridView1.Rows[selectedRowIndex].Cells[7].Value = RowState.Modified;

            }
            else
            {
                MessageBox.Show("Еңгізілген мәліметтің форматы дұрыс емес!");
            }
        }
        private void Searchq(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (id_user, login_user, password_user) like '%" + searchTextbox.Text + "%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }


        private void All(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }
        private void Teachers(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (is_teacher, '') like '%1%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }
        private void Students(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (is_student, '') like '%1%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }




        private void panel2_Click(object sender, EventArgs e)
        {
            ClearFields();
            RefreshDataGrid(dataGridView1);
        }
        private void label2_Click(object sender, EventArgs e)
        {
            ClearFields();
            RefreshDataGrid(dataGridView1);
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                idTextBox.Text = row.Cells[0].Value.ToString();
                usernameTextbox.Text = row.Cells[2].Value.ToString();
                passwordTextbox.Text = row.Cells[3].Value.ToString();
                iinTextbox.Text = row.Cells[1].Value.ToString();
                adminTextbox.Text = row.Cells[4].Value.ToString();
                teacherTextbox.Text = row.Cells[5].Value.ToString();
                studentTextbox.Text = row.Cells[6].Value.ToString();
            }
        }

        private void allButton_Click(object sender, EventArgs e)
        {
            All(dataGridView1);
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Searchq(dataGridView1);
        }

        private void teacheButton_Click(object sender, EventArgs e)
        {
            Teachers(dataGridView1);
        }

        private void studentButton_Click(object sender, EventArgs e)
        {
            Students(dataGridView1);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            Change();
            ClearFields();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            Update();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            Change();
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            adminQueryForm a = new adminQueryForm();
            a.Show();
            this.Hide();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            adminQueryForm a = new adminQueryForm();
            a.Show();
            this.Hide();
        }
        private void panel4_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void panel5_Click(object sender, EventArgs e)
        {
            adminEventsForm a = new adminEventsForm();
            a.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            adminEventsForm a = new adminEventsForm();
            a.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            adminQueryForm a = new adminQueryForm();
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
