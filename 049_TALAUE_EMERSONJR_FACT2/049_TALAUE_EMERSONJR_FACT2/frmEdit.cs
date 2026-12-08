using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _049_TALAUE_EMERSONJR_FACT2
{
    public partial class frmEdit : Form
    {
        private const int CB_SETCUEBANNER = 0x1703;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        String connStr = "server=localhost; database=dbwoodworks; uid=root; pwd=metallica; port=3328;";

        string furnitureName;
        string netWeight;
        string woodType;

        public frmEdit(string _furnitureName, string _netWeight, string _woodType)
        {
            InitializeComponent();
            SendMessage(cmbWoodType.Handle, CB_SETCUEBANNER, 0, "Select Woodtype...");

            txtFurnitureFieldName.Text = _furnitureName;
            txtNetWeight.Text = _netWeight;
            cmbWoodType.Text = _woodType;

            woodType = _woodType;
            netWeight = _netWeight;
            furnitureName = _furnitureName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = new MySqlConnection(connStr);
            string query = $"UPDATE `dbwoodworks`.`furniture` " +
                           $"SET name = '{txtFurnitureFieldName.Text}', " +
                           $"net_weight = '{txtNetWeight.Text}', " +
                           $"wood_type = '{cmbWoodType.Text}' " +
                           $"WHERE name = '{furnitureName}' AND net_weight = '{netWeight}' AND wood_type = '{woodType}';";

            connection.Open();
            MySqlCommand command = new MySqlCommand(query, connection);
            command.ExecuteNonQuery();
            connection.Close();

            this.Close();
        }
    }
}