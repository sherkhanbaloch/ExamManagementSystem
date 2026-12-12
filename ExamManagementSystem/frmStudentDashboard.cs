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
    public partial class frmStudentDashboard : Form
    {
        public frmStudentDashboard()
        {
            InitializeComponent();

            btnAttemptExam.Click += BtnAttemptExam_Click;
            btnLogout.Click += BtnLogout_Click;
            btnCourses.Click += BtnCourses_Click;
            btnResult.Click += BtnResult_Click;
            btnExit.Click += BtnExit_Click;
            this.Load += FrmStudentDashboard_Load;
        }

        private void FrmStudentDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                if (MainClass.con.State == ConnectionState.Open)
                {
                    MainClass.con.Close();
                }

                lblUserName.Text = MainClass.userName;

                lblPendingResults.Text = CountPendingResults().ToString();
                lblCourses.Text = CountCourses().ToString();
                lblQuestions.Text = CountQuestions().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnResult_Click(object sender, EventArgs e)
        {
            frmStudentsResults frm = new frmStudentsResults();
            frm.Show();
        }

        private void BtnCourses_Click(object sender, EventArgs e)
        {
            frmStudentRegistration frm = new frmStudentRegistration();
            frm.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            this.Hide();
            frm.Show();
        }

        private void BtnAttemptExam_Click(object sender, EventArgs e)
        {
            frmAttemptExam frm = new frmAttemptExam();
            frm.Show();
        }

        // Custom Methods

        public int CountPendingResults()
        {
            MainClass.con.Open();
            string qry = "select count(id) from tbl_results where resultstatus = 'Not Approved' and studentId = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@id", MainClass.userID);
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
    }
}
