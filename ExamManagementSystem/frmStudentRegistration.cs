using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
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
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();

            this.Load += FrmStudentRegistration_Load;

            btnSave.Click += BtnSave_Click;

            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == dataGridView1.Columns["checkBoxSelect"].Index)
                    {
                        if (Convert.ToBoolean(dataGridView1.CurrentRow.Cells["checkBoxSelect"].Value) == true)
                        {
                            dataGridView1.CurrentRow.Cells["checkBoxSelect"].Value = false;
                        }
                        else
                        {
                            dataGridView1.CurrentRow.Cells["checkBoxSelect"].Value = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnSave.Text == "Save Record")
                {
                    InsertData();
                    dataGridView1.Rows.Clear();
                    ShowData();
                }
                //else if (btnSave.Text == "Update Record")
                //{
                //    UpdateData();
                //    btnSave.Text = "Save Record";
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmStudentRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.HeaderText = "Select";
                checkBoxColumn.Name = "checkBoxSelect";
                checkBoxColumn.ValueType = typeof(bool);
                checkBoxColumn.FalseValue = false;
                checkBoxColumn.TrueValue = true;
                dataGridView1.Columns.Add(checkBoxColumn);

                dataGridView1.Columns.Add("ID", "ID");
                dataGridView1.Columns.Add("Course", "Course");
                dataGridView1.Columns.Add("Faculty", "Faculty");

                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.ReadOnly = false;

                ShowData();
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
            string qry = "select * from vw_ViewCoursesForRegistration";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    dataGridView1.Rows.Add(false, Convert.ToInt32(reader["ID"]), reader["Course"].ToString(), reader["Faculty"].ToString());
                }
            }
            MainClass.con.Close();
        }

        public void InsertData()
        {
            int count = dataGridView1.Rows.Count;
            int count2 = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(row.Cells["checkBoxSelect"].Value) == false)
                {
                    count2++;
                }
            }

            if (count == count2)
            {
                MessageBox.Show("Please Select Atleat One Course In Order To Continue.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MainClass.con.Open();
                int a = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["checkBoxSelect"].Value) == true)
                    {
                        string qry = "insert into tbl_StudentsCourses (studentid, courseid) values (@studentID, @courseID)";
                        SqlCommand cmd = new SqlCommand(qry, MainClass.con);
                        cmd.Parameters.AddWithValue("@studentID", MainClass.userID);
                        cmd.Parameters.AddWithValue("@courseID", dataGridView1.Rows[i].Cells["ID"].Value.ToString());
                        a = cmd.ExecuteNonQuery();
                    }
                }

                if (a > 0)
                {
                    MessageBox.Show("Data inserted successfully.", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data could not inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                MainClass.con.Close();
            }
        }
    }
}
