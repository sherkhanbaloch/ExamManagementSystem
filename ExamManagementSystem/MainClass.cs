using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamManagementSystem
{
    internal class MainClass
    {
        public static SqlConnection con = new SqlConnection("Data Source = " + Environment.MachineName + "; Initial Catalog = ExamManagementSystem; User ID = \"Afaque Buledi\"; Password = afaque@awbsoftwares");

        public static int userID;
        public static string userName;

        public static void styleDataGridView(DataGridView dataGridView)
        {
            try
            {
                dataGridView.BackgroundColor = Color.White;
                dataGridView.BorderStyle = BorderStyle.None;
                dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView.RowHeadersVisible = false;
                dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                dataGridView.ReadOnly = true;
                dataGridView.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error - Main Class", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
