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
    public partial class adminEventsForm : Form
    {
        Database database = new Database();
        public adminEventsForm()
        {
            InitializeComponent();
        }





        /*//////////////FILL COMBOS FUCTIONS//////////////*/
        private void FillObjectCombo()
        {
            database.openConnection();

            string query = "SELECT object_event FROM Events";
            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string namePub = reader["object_event"].ToString();
                objectCombo.Items.Add(namePub);
            }

            reader.Close();
            database.closeConnection();
        }
        private void FillCityCombo()
        {
            database.openConnection();

            string query = "SELECT city_event FROM Events";
            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string namePub = reader["city_event"].ToString();
                cityCombo.Items.Add(namePub);
            }

            reader.Close();
            database.closeConnection();
        }

        /*///////////DATAGRIDVIEW/////////////*/


        int selectedRow;
        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_event", "id");
            dataGridView1.Columns.Add("name_event", "name");
            dataGridView1.Columns.Add("type_event", "type");
            dataGridView1.Columns.Add("object_event", "object");
            dataGridView1.Columns.Add("city_event", "city");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }
        private void ClearFields()
        {
            idTextBox.Text = "";
            nameTextbox.Text = "";
            typeTextbox.Text = "";
            objectTextbox.Text = "";
            cityTextbox.Text = "";
        }
        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), RowState.ModifiedNew);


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

            string queryString = $"select * from Events";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSinleRow(dgw, reader);
            }
            reader.Close();
        }

        private void deleteRow()
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[5].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[5].Value = RowState.Deleted;
        }






        /*///////////CRUD FUNCTIONS//////////*/


        private void Update()
        {
            database.openConnection();

            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {

                var rowState = (RowState)dataGridView1.Rows[index].Cells[5].Value;

                if (rowState == RowState.Existed)
                {

                    continue;
                }

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from Events where id_event = {id}";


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


                    var changeQuery = $"update Events set name_event = '{iin}', type_event = '{username}', object_event = '{password}', city_event = '{adm}' where id_event = '{id}'";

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
            var abon = nameTextbox.Text;
            var user = typeTextbox.Text;
            var pass = objectTextbox.Text;
            var adm = cityTextbox.Text;


            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {

                dataGridView1.Rows[selectedRowIndex].SetValues(id, abon, user, pass, adm);
                dataGridView1.Rows[selectedRowIndex].Cells[5].Value = RowState.Modified;

            }
            else
            {
                MessageBox.Show("Еңгізілген мәліметтің форматы дұрыс емес!");
            }
        }







        /*////////Clicks and other operations///////////////*/



        private void panel5_Click(object sender, EventArgs e)
        {

            ClearFields();
            RefreshDataGrid(dataGridView1);

        }
        private void label5_Click(object sender, EventArgs e)
        {

            ClearFields();
            RefreshDataGrid(dataGridView1);
        }

        private void adminEventsForm_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);

            FillCityCombo();
            FillObjectCombo();
            typeCombo.KeyPress += (sender, e) => e.Handled = true;
            objectCombo.KeyPress += (sender, e) => e.Handled = true;
            cityCombo.KeyPress += (sender, e) => e.Handled = true;
            typeTextbox.KeyPress += (sender, e) => e.Handled = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                idTextBox.Text = row.Cells[0].Value.ToString();
                nameTextbox.Text = row.Cells[1].Value.ToString();
                typeTextbox.Text = row.Cells[2].Value.ToString();
                objectTextbox.Text = row.Cells[3].Value.ToString();
                cityTextbox.Text = row.Cells[4].Value.ToString();
            }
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

        private void label2_Click(object sender, EventArgs e)
        {
            adminMainForm a = new adminMainForm();
            a.Show();
            this.Hide();
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            adminMainForm a = new adminMainForm();
            a.Show();
            this.Hide();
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

        private void addButton_Click(object sender, EventArgs e)
        {

            database.openConnection();


            var name = nameTextbox.Text;
            var type = typeTextbox.Text;
            var obj = objectTextbox.Text;
            var city = cityTextbox.Text;



            string proverka1 = nameTextbox.Text;
            string proverka2 = typeTextbox.Text;
            string proverka3 = objectTextbox.Text;
            string proverka4 = cityTextbox.Text;

            if (proverka1 == "")
            {
                MessageBox.Show("Erorr enter a name!");
            }
            else if (proverka2 == "")
            {
                MessageBox.Show("Error select a type!");
            }
            else if (proverka3 == "")
            {
                MessageBox.Show("Error select an object!");
            }
            else if (proverka4 == "")
            {
                MessageBox.Show("Error select a city!");
            }
            else
            {
                var addQuery = $"insert into Events (name_event, type_event, object_event, city_event) values ('{name}', '{type}', '{obj}','{city}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("New event has been added!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid(dataGridView1);
            }
            database.closeConnection();
        }
    }
}
