using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamManagementSystem
{
    public partial class frmApproveResults : Form
    {
        public frmApproveResults()
        {
            InitializeComponent();

            this.Load += FrmApproveResults_Load;

            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == dataGridView1.Columns["approveLink"].Index)
                    {
                        UpdateData();
                        dt.Clear();
                        ShowData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MainClass.con.Close();
            }
        }

        DataTable dt = new DataTable();
        private void FrmApproveResults_Load(object sender, EventArgs e)
        {
            try
            {
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("Course", typeof(string));
                dt.Columns.Add("Attempt", typeof(string));
                dt.Columns.Add("Correct", typeof(string));
                dt.Columns.Add("Wrong", typeof(string));
                dt.Columns.Add("Percentage", typeof(string));
                dt.Columns.Add("Grade", typeof(string));
                dt.Columns.Add("Status", typeof(string));

                DataGridViewLinkColumn linkColumn = new DataGridViewLinkColumn();
                linkColumn.Name = "approveLink";
                linkColumn.HeaderText = "Approve";
                linkColumn.Text = "Approve";
                linkColumn.LinkBehavior = LinkBehavior.HoverUnderline;
                linkColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                linkColumn.LinkColor = Color.Blue;
                linkColumn.VisitedLinkColor = Color.Blue;
                linkColumn.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(linkColumn);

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
            string qry = "select * from vw_ViewResults as r where CourseID in (select CourseID from vw_MyTeacherCourses as tc where TeacherID = @id);";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", MainClass.userID);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    dt.Rows.Add(reader["ID"].ToString(), reader["Course"].ToString(), reader["Attempt"].ToString(), reader["Correct"].ToString(), reader["Wrong"].ToString(), reader["Percentage"].ToString(), reader["Grade"].ToString(), reader["Status"].ToString());
                }
            }
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void UpdateData()
        {
            MainClass.con.Open();
            string qry = "update tbl_results set resultStatus = 'Approved' where id = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
            int a = cmd.ExecuteNonQuery();

            if (a > 0)
            {
                MessageBox.Show("Result Approved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Could Not Approved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }
    }
}
