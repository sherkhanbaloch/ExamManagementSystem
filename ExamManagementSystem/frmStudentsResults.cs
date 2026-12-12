using System.Data.SqlClient;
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

namespace ExamManagementSystem
{
    public partial class frmStudentsResults : Form
    {
        public frmStudentsResults()
        {
            InitializeComponent();

            this.Load += FrmStudentsResults_Load;
        }

        DataTable dt = new DataTable();
        private void FrmStudentsResults_Load(object sender, EventArgs e)
        {
            try
            {
                dt.Columns.Add("Course", typeof(string));
                dt.Columns.Add("Attempt", typeof(string));
                dt.Columns.Add("Correct", typeof(string));
                dt.Columns.Add("Wrong", typeof(string));
                dt.Columns.Add("Percentage", typeof(string));
                dt.Columns.Add("Grade", typeof(string));
                dt.Columns.Add("Status", typeof(string));

                ShowData();
                MainClass.styleDataGridView(dataGridView1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Custom Methods
        public void ShowData()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewResults where StudentID = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", MainClass.userID);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    if (reader["Status"].ToString() == "Not Approved")
                    {
                        dt.Rows.Add(reader["Course"].ToString(), "-", "-", "-", "-", "-", reader["Status"].ToString());
                    }
                    else
                    {
                        dt.Rows.Add(reader["Course"].ToString(), reader["Attempt"].ToString(), reader["Correct"].ToString(), reader["Wrong"].ToString(), reader["Percentage"].ToString(), reader["Grade"].ToString(), reader["Status"].ToString());
                    }
                }
            }

            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }
    }
}
