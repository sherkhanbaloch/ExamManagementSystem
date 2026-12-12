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
    public partial class frmStudents : Form
    {
        public frmStudents()
        {
            InitializeComponent();

            this.Load += FrmStudents_Load;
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
                nameTxt.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                genderCmb.Text = dataGridView1.CurrentRow.Cells["Gender"].Value.ToString();
                emailTxt.Text = dataGridView1.CurrentRow.Cells["Email"].Value.ToString();
                contactTxt.Text = dataGridView1.CurrentRow.Cells["Contact"].Value.ToString();
                passwordTxt.Text = dataGridView1.CurrentRow.Cells["Password"].Value.ToString();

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

        private void FrmStudents_Load(object sender, EventArgs e)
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
        int id = 0;
        //bool isEdit = false;

        public void ShowData()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewStudent";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void InsertData()
        {
            MainClass.con.Open();
            string qry = "insert into tbl_Student (name, gender, email, contact, password) values (@name, @gender, @email, @contact, @password)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@name", nameTxt.Text);
            cmd.Parameters.AddWithValue("@gender", genderCmb.Text);
            cmd.Parameters.AddWithValue("@email", emailTxt.Text);
            cmd.Parameters.AddWithValue("@contact", contactTxt.Text);
            cmd.Parameters.AddWithValue("@password", passwordTxt.Text);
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
            string qry = "update tbl_Student set name = @name, gender = @gender, email = @email, contact = @contact, password = @password where id = @id";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@name", nameTxt.Text);
            cmd.Parameters.AddWithValue("@gender", genderCmb.Text);
            cmd.Parameters.AddWithValue("@email", emailTxt.Text);
            cmd.Parameters.AddWithValue("@contact", contactTxt.Text);
            cmd.Parameters.AddWithValue("@password", passwordTxt.Text);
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
            string qry = "delete from tbl_Student where id = @id";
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
            string qry = "select * from vw_ViewStudent where Name like '%" + searchTxt.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            MainClass.con.Close();
        }

        public void ResetData()
        {
            nameTxt.Text = genderCmb.Text = emailTxt.Text = contactTxt.Text = passwordTxt.Text = "";
        }
    }
}
