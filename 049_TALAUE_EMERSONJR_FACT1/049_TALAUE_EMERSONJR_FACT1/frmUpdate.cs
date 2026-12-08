using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _049_TALAUE_EMERSONJR_FACT1
{
    public partial class frmUpdate : Form
    {

        String connStr = "server=localhost; database=dbschool; uid=root; pwd=uslt; port=3306;";

        public frmUpdate(DataGridViewRow row)
        {
            InitializeComponent();
            txtID.Text = row.Cells["student_id"].Value.ToString();
            txtFName.Text = row.Cells["FIRST NAME"].Value.ToString();
            txtLName.Text = row.Cells["LAST NAME"].Value.ToString();
            txtAge.Text = row.Cells["AGE"].Value.ToString();
            txtAddress.Text = row.Cells["ADDRESS"].Value.ToString();

            if (row.Cells["SEX"].Value.ToString() == "Male")
            {
                radMale.Checked = true;
            }
            else if (row.Cells["SEX"].Value.ToString() == "Female")
            {
                radFemale.Checked = true;
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            MySqlConnection connection = new MySqlConnection(connStr);

            if (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("All fields are required!", "Warning");
            }
            else
            {
                if (radMale.Checked)
                {
                    string queryUpdate = $"UPDATE `dbschool`.`students` " +
                            $"SET `first_name` = '{txtFName.Text}', `" +
                            $"last_name` = '{txtLName.Text}', " +
                            $"`sex` = '{radMale.Text}', " +
                            $"`address` = '{txtAddress.Text}', " +
                            $"`age` = '{txtAge.Text}' " +
                            $"WHERE (`student_id` = '{txtID.Text}');";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(queryUpdate, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();

                }
                else if (radFemale.Checked)
                {
                    string queryUpdate = $"UPDATE `dbschool`.`students` " +
                            $"SET `first_name` = '{txtFName.Text}', `" +
                            $"last_name` = '{txtLName.Text}', " +
                            $"`sex` = '{radFemale.Text}', " +
                            $"`address` = '{txtAddress.Text}', " +
                            $"`age` = '{txtAge.Text}' " +
                            $"WHERE (`student_id` = '{txtID.Text}');";

                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(queryUpdate, connection);
                    cmd.ExecuteNonQuery();
                    connection.Close();

                }
                MessageBox.Show("Information Updated Successfully", "Success");
                this.Hide();
            }
        }
    }
}
