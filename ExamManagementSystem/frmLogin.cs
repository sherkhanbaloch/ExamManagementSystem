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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

            btnLogin.Click += BtnLogin_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (roleCmb.SelectedItem.ToString() == "Admin")
            {
                UserLogin("tbl_Admin", "Admin");
            }
            else if (roleCmb.SelectedItem.ToString() == "Teacher")
            {
                UserLogin("tbl_Teacher", "Teacher");
            }
            else if (roleCmb.SelectedItem.ToString() == "Student")
            {
                UserLogin("tbl_Student", "Student");
            }
            else
            {
                MessageBox.Show("Invalid Role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UserLogin(string tableName, string loginType)
        {
            MainClass.con.Open();
            string qry = "select * from " + tableName + " where name = @name and password = @password";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@name", nameTxt.Text);
            da.SelectCommand.Parameters.AddWithValue("@password", passwordTxt.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                MainClass.userID = Convert.ToInt32(dt.Rows[0]["id"].ToString());

                MainClass.userName = dt.Rows[0]["name"].ToString();

                if (loginType == "Admin")
                {
                    frmAdminDashboard frm = new frmAdminDashboard();
                    frm.Show();
                    this.Hide();
                }
                else if (loginType == "Teacher")
                {
                    frmTeacherDashboard frm = new frmTeacherDashboard();
                    frm.Show();
                    this.Hide();
                }
                else if (loginType == "Student")
                {
                    frmStudentDashboard frm = new frmStudentDashboard();
                    frm.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Invalid User Name or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }

    }
}
