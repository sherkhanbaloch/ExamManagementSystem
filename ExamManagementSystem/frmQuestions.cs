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
using System.Xml.Linq;

namespace ExamManagementSystem
{
    public partial class frmQuestions : Form
    {
        public frmQuestions()
        {
            InitializeComponent();

            this.Load += FrmQuestions_Load;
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
                nameTxt.Text = dataGridView1.CurrentRow.Cells["Question"].Value.ToString();
                optionATxt.Text = dataGridView1.CurrentRow.Cells["Option A"].Value.ToString();
                optionBTxt.Text = dataGridView1.CurrentRow.Cells["Option B"].Value.ToString();
                optionCTxt.Text = dataGridView1.CurrentRow.Cells["Option C"].Value.ToString();
                optionDTxt.Text = dataGridView1.CurrentRow.Cells["Option D"].Value.ToString();
                rightOptionTxt.Text = dataGridView1.CurrentRow.Cells["Right Answer"].Value.ToString();
                marksTxt.Text = dataGridView1.CurrentRow.Cells["Marks"].Value.ToString();
                courseCmb.SelectedValue = dataGridView1.CurrentRow.Cells["CourseID"].Value.ToString();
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

        private void FrmQuestions_Load(object sender, EventArgs e)
        {
            try
            {
                ShowData();
                LoadCourses();
                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.Columns["CourseID"].Visible = false;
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
            string qry = "select * from vw_ViewQuestions";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void InsertData()
        {
            MainClass.con.Open();
            string qry = "insert into tbl_Questions (name, optiona, optionb, optionc, optiond, rightanswer, courseid, marks) values (@name, @optionA, @optionB, @optionC, @optionD, @right, @courseid, @marks)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@name", nameTxt.Text);
            cmd.Parameters.AddWithValue("@optionA", optionATxt.Text);
            cmd.Parameters.AddWithValue("@optionB", optionBTxt.Text);
            cmd.Parameters.AddWithValue("@optionC", optionCTxt.Text);
            cmd.Parameters.AddWithValue("@optionD", optionDTxt.Text);
            cmd.Parameters.AddWithValue("@right", rightOptionTxt.Text);
            cmd.Parameters.AddWithValue("@courseid", courseCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@marks", marksTxt.Text);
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
            string qry = "update tbl_Questions set name = @name, optiona = @optiona, optionb = @optionb, optionc = @optionc, optiond = @optiond, rightanswer= @rightanswer, courseid = @courseid, marks = @marks where id = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@name", nameTxt.Text);
            cmd.Parameters.AddWithValue("@optiona", optionATxt.Text);
            cmd.Parameters.AddWithValue("@optionb", optionBTxt.Text);
            cmd.Parameters.AddWithValue("@optionc", optionCTxt.Text);
            cmd.Parameters.AddWithValue("@optiond", optionDTxt.Text);
            cmd.Parameters.AddWithValue("@rightanswer", rightOptionTxt.Text);
            cmd.Parameters.AddWithValue("@courseid", courseCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@marks", marksTxt.Text);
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
            string qry = "delete from tbl_Questions where id = @id";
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
            string qry = "select * from vw_ViewQuestions where Question like '%" + searchTxt.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void ResetData()
        {
            nameTxt.Text = optionATxt.Text = optionBTxt.Text = optionCTxt.Text = optionDTxt.Text = rightOptionTxt.Text = marksTxt.Text = "";
        }

        public void LoadCourses()
        {
            MainClass.con.Open();
            string qry = "select * from vw_MyTeacherCourses where TeacherID = @id";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@id", MainClass.userID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            courseCmb.DataSource = dt;
            courseCmb.DisplayMember = "Course";
            courseCmb.ValueMember = "CourseID";
            MainClass.con.Close();
        }
    }
}
