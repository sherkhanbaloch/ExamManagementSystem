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
    public partial class frmTeacherCourses : Form
    {
        public frmTeacherCourses()
        {
            InitializeComponent();

            this.Load += FrmTeacherCourses_Load;
        }

        private void FrmTeacherCourses_Load(object sender, EventArgs e)
        {
            try
            {
                ShowData();
                MainClass.styleDataGridView(dataGridView1);

                dataGridView1.Columns["TeacherID"].Visible = false;
                dataGridView1.Columns["CourseID"].Visible = false;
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
            string qry = "select * from vw_MyTeacherCourses where TeacherID = @id";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@id", MainClass.userID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }
    }
}
