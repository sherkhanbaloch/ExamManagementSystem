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
    public partial class frmResultsForAdmin : Form
    {
        public frmResultsForAdmin()
        {
            InitializeComponent();

            this.Load += FrmResultsForAdmin_Load;
        }

        private void FrmResultsForAdmin_Load(object sender, EventArgs e)
        {
            try
            {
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
            string qry = "select * from vw_ViewResults";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }
    }
}
