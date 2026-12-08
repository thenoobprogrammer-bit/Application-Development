using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data;

namespace _049_TALAUE_EMERSONJR_FACT2
{
    public partial class frmHome : Form
    {

        private const int CB_SETCUEBANNER = 0x1703;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        String connStr = "server=localhost; database=dbwoodworks; uid=root; pwd=metallica; port=3328;";

        public frmHome()
        {
            InitializeComponent();
            SendMessage(cmbWoodType.Handle, CB_SETCUEBANNER, 0, "Select Woodtype...");
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT furniture_id, " +
                           "name AS 'FURNITURE', " +
                           "net_weight AS 'NET WEIGHT', " +
                           "wood_type AS 'WOOD TYPE' " +
                           "FROM `dbwoodworks`.`furniture`;";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvWoodRecords.DataSource = dt;
            dgvWoodRecords.Columns["furniture_id"].Visible = false;
            connection.Close();
        }

        private void ts_btnEdit_Click(object sender, EventArgs e)
        {
            string furnitureName = dgvWoodRecords.CurrentRow.Cells[1].Value.ToString();
            string netWeight = dgvWoodRecords.CurrentRow.Cells[2].Value.ToString();
            string woodType = dgvWoodRecords.CurrentRow.Cells[3].Value.ToString();
            frmEdit edit = new frmEdit(furnitureName, netWeight, woodType);
            edit.ShowDialog();
        }

        private void ts_btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);

            if (string.IsNullOrWhiteSpace(txtFurnitureFieldName.Text) ||
               string.IsNullOrWhiteSpace(txtNetWeight.Text) ||
               string.IsNullOrWhiteSpace(cmbWoodType.Text))
            {
                MessageBox.Show("All field are required!");
            }
            else
            {
                string query = $"INSERT INTO `dbwoodworks`.`furniture` (`name`, `net_weight`, `wood_type`)" +
                               $"VALUES ('{txtFurnitureFieldName.Text}', '{txtNetWeight.Text}', '{cmbWoodType.Text}');";

                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();

                string queryLoad = "SELECT furniture_id, " +
                                   "name AS 'FURNITURE', " +
                                   "net_weight AS 'NET WEIGHT', " +
                                   "wood_type AS 'WOOD TYPE' " +
                                   "FROM `dbwoodworks`.`furniture`;";

                connection.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(queryLoad, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvWoodRecords.DataSource = dt;
                dgvWoodRecords.Columns["furniture_id"].Visible = false;
                connection.Close();

                txtFurnitureFieldName.Clear();
                txtNetWeight.Clear();
                cmbWoodType.SelectedIndex = -1;
            }
        }

        private void ts_btnReload_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = "SELECT furniture_id, " +
                           "name AS 'FURNITURE', " +
                           "net_weight AS 'NET WEIGHT', " +
                           "wood_type AS 'WOOD TYPE' " +
                           "FROM `dbwoodworks`.`furniture`;";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvWoodRecords.DataSource = dt;
            dgvWoodRecords.Columns["furniture_id"].Visible = false;
            connection.Close();
        }

        private void ts_btnDelete_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string deleteQuery = $"DELETE FROM `dbwoodworks`.`furniture` " +
                                 $"WHERE name = '{dgvWoodRecords.CurrentRow.Cells[1].Value.ToString()}' " +
                                 $"AND net_weight = '{dgvWoodRecords.CurrentRow.Cells[2].Value.ToString()}' " +
                                 $"AND wood_type = '{dgvWoodRecords.CurrentRow.Cells[3].Value.ToString()}';";
            connection.Open();
            MySqlCommand command = new MySqlCommand(deleteQuery, connection);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Record Deleted Successfully!");

            string queryLoad = "SELECT furniture_id, " +
                                   "name AS 'FURNITURE', " +
                                   "net_weight AS 'NET WEIGHT', " +
                                   "wood_type AS 'WOOD TYPE' " +
                                   "FROM `dbwoodworks`.`furniture`;";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(queryLoad, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvWoodRecords.DataSource = dt;
            dgvWoodRecords.Columns["furniture_id"].Visible = false;
            connection.Close();
        }

        private void ts_btnSearch_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = $"SELECT furniture_id, " +
                           $"name AS 'FURNITURE', " +
                           $"net_weight AS 'NET WEIGHT', " +
                           $"wood_type AS 'WOOD TYPE' " +
                           $"FROM `dbwoodworks`.`furniture` " +
                           $"WHERE name LIKE '%{ts_txtSearch.Text}%' OR net_weight LIKE '%{ts_txtSearch.Text}%' OR wood_type LIKE '%{ts_txtSearch.Text}%';";

            connection.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvWoodRecords.DataSource = dt;
            dgvWoodRecords.Columns["furniture_id"].Visible = false;
            connection.Close();
        }
    }
}
