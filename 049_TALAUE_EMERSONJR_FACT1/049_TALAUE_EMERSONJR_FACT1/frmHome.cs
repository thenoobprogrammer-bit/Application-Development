using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data;

namespace _049_TALAUE_EMERSONJR_FACT1
{
    public partial class frmHome : Form
    {
        String connStr = "server=localhost; database=dbschool; uid=root; pwd=uslt; port=3306;";

        public frmHome()
        {
            InitializeComponent();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT student_id, first_name AS 'FIRST NAME', " +
                           "last_name AS 'LAST NAME', " +
                           "sex AS 'SEX', " +
                           "address AS 'ADDRESS', " +
                           "age AS 'AGE'" +
                           "FROM `dbschool`.`students`;";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvRecords.DataSource = dt;
            dgvRecords.Columns["student_id"].Visible = false;
            connection.Close();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT student_id, first_name AS 'FIRST NAME', " +
                           "last_name AS 'LAST NAME', " +
                           "sex AS 'SEX', " +
                           "address AS 'ADDRESS', " +
                           "age AS 'AGE'" +
                           "FROM `dbschool`.`students`;";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvRecords.DataSource = dt;
            dgvRecords.Columns["student_id"].Visible = false;
            connection.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);

            if (string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("All fields are required!", "Warning");
            }
            else
            {
                if (radMale.Checked)
                {
                    string query = $"INSERT INTO `dbschool`.`students` (`first_name`, `last_name`, `sex`, `address`, `age`) " +
                                   $"VALUES ('{txtFName.Text}', '{txtLName.Text}', '{radMale.Text}', '{txtAddress.Text}', '{txtAge.Text}');";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();

                }
                else if (radFemale.Checked)
                {
                    string query = $"INSERT INTO `dbschool`.`students` (`first_name`, `last_name`, `sex`, `address`, `age`) " +
                                   $"VALUES ('{txtFName.Text}', '{txtLName.Text}', '{radFemale.Text}', '{txtAddress.Text}', '{txtAge.Text}');";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();

                }
                else
                {
                    MessageBox.Show("Please select your gender!");
                }
                txtFName.Clear();
                txtLName.Clear();
                txtAddress.Clear();
                txtAge.Clear();
                radFemale.Checked = false;
                radMale.Checked = false;

                string queryLoad = "SELECT student_id, first_name AS 'FIRST NAME', " +
                                   "last_name AS 'LAST NAME', " +
                                   "sex AS 'SEX', " +
                                   "address AS 'ADDRESS', " +
                                   "age AS 'AGE'" +
                                   "FROM `dbschool`.`students`;";

                connection.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(queryLoad, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvRecords.DataSource = dt;
                connection.Close();

            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {

                frmUpdate formUpdate = new frmUpdate(dgvRecords.CurrentRow);
                formUpdate.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a row in the data view: (" + ex + ")", "Warning!");
            }

        }

        private void dgvRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            frmUpdate formUpdate = new frmUpdate(dgvRecords.CurrentRow);
            formUpdate.ShowDialog();
        }
    }
}
