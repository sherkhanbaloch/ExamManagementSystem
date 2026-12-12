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
    public partial class frmAssignCourses : Form
    {
        public frmAssignCourses()
        {
            InitializeComponent();

            this.Load += FrmAssignCourses_Load;
            btnSave.Click += BtnSave_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnReset.Click += BtnReset_Click;
            searchTxt.TextChanged += SearchTxt_TextChanged;
        }

        private void SearchTxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SearchData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteData();
                ResetData();
                ShowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
                teacherCmb.SelectedValue = dataGridView1.CurrentRow.Cells["Teacher ID"].Value.ToString();
                teacherCmb.Text = dataGridView1.CurrentRow.Cells["Teacher"].Value.ToString();
                courseCmb.SelectedValue = dataGridView1.CurrentRow.Cells["Course ID"].Value.ToString();
                courseCmb.Text = dataGridView1.CurrentRow.Cells["Course"].Value.ToString();
                btnSave.Text = "Update Record";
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
                }
                else if (btnSave.Text == "Update Record")
                {
                    UpdateData();
                    btnSave.Text = "Save Record";
                }
                ResetData();
                ShowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmAssignCourses_Load(object sender, EventArgs e)
        {
            try
            {
                ShowData();
                LoadTeachers();
                LoadCourses();
                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.Columns["Teacher ID"].Visible = false;
                dataGridView1.Columns["Course ID"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Custom Methods
        int id = 0;
        //bool isEdit = false;

        public void ShowData()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewTeacherCourses";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void InsertData()
        {
            MainClass.con.Open();
            string qry = "insert into tbl_TeachersCourses (teacherid,courseid) values(@teacherid,@courseid)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@teacherid", teacherCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@courseid", courseCmb.SelectedValue);
            int a = cmd.ExecuteNonQuery();

            if (a > 0)
            {
                MessageBox.Show("Data Inserted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Could Not Inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }

        public void UpdateData()
        {
            MainClass.con.Open();
            string qry = "update tbl_TeachersCourses set courseid = @courseid, teacherid = @teacherid where id = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@teacherid", teacherCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@courseid", courseCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@id", id);
            int a = cmd.ExecuteNonQuery();

            if (a > 0)
            {
                MessageBox.Show("Data Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Could Not Updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }

        public void DeleteData()
        {
            MainClass.con.Open();
            string qry = "delete from tbl_TeachersCourses where id = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Data Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Could Not Deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }

        public void SearchData()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewTeacherCourses where Teacher like '%" + searchTxt.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void ResetData()
        {
            teacherCmb.Text = courseCmb.Text = "";
        }

        public void LoadTeachers()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewTeacher";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            teacherCmb.DataSource = dt;
            teacherCmb.DisplayMember = "Name";
            teacherCmb.ValueMember = "ID";
            MainClass.con.Close();
        }

        public void LoadCourses()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewCourse";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            courseCmb.DataSource = dt;
            courseCmb.DisplayMember = "Name";
            courseCmb.ValueMember = "ID";
            MainClass.con.Close();
        }
    }
}
