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
    public partial class frmTeacherDashboard : Form
    {
        public frmTeacherDashboard()
        {
            InitializeComponent();

            btnQuestions.Click += BtnQuestions_Click;
            btnLogout.Click += BtnLogout_Click;
            btnCourses.Click += BtnCourses_Click;
            btnResults.Click += BtnResults_Click;
            this.Load += FrmTeacherDashboard_Load;
            btnExit.Click += BtnExit_Click;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmTeacherDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.con.State == ConnectionState.Open)
                {
                    MainClass.con.Close();
                }

                lblUserName.Text = MainClass.userName;

                lblStudents.Text = CountStudents().ToString();
                lblCourses.Text = CountCourses().ToString();
                lblQuestions.Text = CountQuestions().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnResults_Click(object sender, EventArgs e)
        {
            frmApproveResults frm = new frmApproveResults();
            frm.Show();
        }

        private void BtnCourses_Click(object sender, EventArgs e)
        {
            frmTeacherCourses frm = new frmTeacherCourses();
            frm.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            this.Hide();
            frm.Show();
        }

        private void BtnQuestions_Click(object sender, EventArgs e)
        {
            frmQuestions frm = new frmQuestions();
            frm.Show();
        }

        // Custom Methods

        public int CountStudents()
        {
            MainClass.con.Open();
            string qry = "select count(distinct studentID) from vw_MyTeacherCourses as tc inner join vw_GetCoursesForExam  as sc on tc.CourseID = sc.CourseID where TeacherID = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", MainClass.userID);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }

        public int CountCourses()
        {
            MainClass.con.Open();
            string qry = "select count(ID) from vw_MyTeacherCourses where TeacherID = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", MainClass.userID);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }

        public int CountQuestions()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_questions";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }
    }
}
