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
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();

            btnAdmin.Click += BtnAdmin_Click;
            btnCourses.Click += BtnCourses_Click;
            btnStudent.Click += BtnStudent_Click;
            btnTeachers.Click += BtnTeachers_Click;
            btnAssignCourses.Click += BtnAssignCourses_Click;
            btnLogout.Click += BtnLogout_Click;
            this.Load += FrmAdminDashboard_Load;
            btnQuestions.Click += BtnQuestions_Click;
            btnResults.Click += BtnResults_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnResults_Click(object sender, EventArgs e)
        {
            frmResultsForAdmin frm = new frmResultsForAdmin();
            frm.Show();
        }

        private void BtnQuestions_Click(object sender, EventArgs e)
        {
            frmQuestions frm = new frmQuestions();
            frm.Show();
        }

        private void FrmAdminDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.con.State == ConnectionState.Open)
                {
                    MainClass.con.Close();
                }

                lblUserName.Text = MainClass.userName;

                lblAdmins.Text = CountAdmins().ToString();
                lblStudents.Text = CountStudents().ToString();
                lblTeachers.Text = CountTeachers().ToString();
                lblCourses.Text = CountCourses().ToString();
                lblQuestions.Text = CountQuestions().ToString();
                lblAssignedCourses.Text = CountAssignedCourses().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            this.Hide();
            frm.Show();
        }

        private void BtnAssignCourses_Click(object sender, EventArgs e)
        {
            frmAssignCourses frm = new frmAssignCourses();
            frm.Show();
        }

        private void BtnTeachers_Click(object sender, EventArgs e)
        {
            frmTeachers frm = new frmTeachers();
            frm.Show();
        }

        private void BtnStudent_Click(object sender, EventArgs e)
        {
            frmStudents frm = new frmStudents();
            frm.Show();
        }

        private void BtnCourses_Click(object sender, EventArgs e)
        {
            frmCourses frm = new frmCourses();
            frm.Show();
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            frmAdmins frm = new frmAdmins();
            frm.Show();
        }

        // Custom Methods
        public int CountAdmins()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_admin";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }

        public int CountStudents()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_student";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }

        public int CountTeachers()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_teacher";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }

        public int CountCourses()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_course";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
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

        public int CountAssignedCourses()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_teacherscourses";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            MainClass.con.Close();
            return count;
        }
    }
}
