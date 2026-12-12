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
    public partial class frmAttemptExam : Form
    {
        public frmAttemptExam()
        {
            InitializeComponent();

            this.Load += FrmAttemptExam_Load;
            btnStart.Click += BtnStart_Click;
            btnNext.Click += BtnNext_Click;
            timer1.Tick += Timer1_Tick;
        }

        int seconds = 60;

        private void Timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (seconds == 0)
                {
                    if (btnNext.Text == "Next ✔")
                    {
                        if (optionA.Checked == true || optionB.Checked == true || optionC.Checked == true || optionD.Checked == true)
                        {
                            if (optionA.Checked == true)
                            {
                                userAnswer = "A";
                            }
                            else if (optionB.Checked == true)
                            {
                                userAnswer = "B";
                            }
                            else if (optionC.Checked == true)
                            {
                                userAnswer = "C";
                            }
                            else if (optionD.Checked == true)
                            {
                                userAnswer = "D";
                            }

                            if (rightAnswer == userAnswer)
                            {
                                attempts++;
                                right++;
                            }
                            else
                            {
                                attempts++;
                                wrong++;
                            }
                        }
                        else
                        {
                            attempts += 0;
                        }

                        index++;
                        seconds = 60;

                        if (index < totalQuestions)
                        {
                            LoadQuestion();
                            ResetOptions();
                        }
                        else
                        {
                            lblMessage.Text = "Questions Over.";
                            btnNext.Text = "Save Result";
                            timer1.Stop();
                        }
                    }
                    else
                    {
                        SaveResults();
                    }
                }
                else
                {
                    lblTotalTime.Text = seconds.ToString();
                    seconds--;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnNext.Text == "Next ✔")
                {
                    if (optionA.Checked == true || optionB.Checked == true || optionC.Checked == true || optionD.Checked == true)
                    {
                        if (optionA.Checked == true)
                        {
                            userAnswer = "A";
                        }
                        else if (optionB.Checked == true)
                        {
                            userAnswer = "B";
                        }
                        else if (optionC.Checked == true)
                        {
                            userAnswer = "C";
                        }
                        else if (optionD.Checked == true)
                        {
                            userAnswer = "D";
                        }

                        if (rightAnswer == userAnswer)
                        {
                            attempts++;
                            right++;
                            obtainedMarks += Convert.ToDouble(dt.Rows[index]["Marks"].ToString());
                        }
                        else
                        {
                            attempts++;
                            wrong++;
                        }

                        index++;
                        seconds = 60;

                        if (index < totalQuestions)
                        {
                            LoadQuestion();
                            ResetOptions();
                        }
                        else
                        {
                            lblMessage.Text = "Questions Over.";
                            btnNext.Text = "Save Result";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Please Select any Option.";
                    }
                }
                else
                {
                    SaveResults();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                GetQuestions();
                LoadQuestion();
                panel1.Visible = true;

                lblCourseName.Text = lblCourse.Text;
                GetInstructorName();
                lblTotalQuestions.Text = totalQuestions.ToString();
                lblTotalMarks.Text = totalMarks.ToString();
                lblDate.Text = DateTime.Now.ToString("dd-MMMM-yyyy");

                timer1.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmAttemptExam_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCourses();
                ResetOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Custom Methods
        public void LoadCourses()
        {
            MainClass.con.Open();
            string qry = "select * from vw_GetCoursesForExam where StudentID = @id";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@id", MainClass.userID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            courseCmb.DataSource = dt;
            courseCmb.DisplayMember = "CourseName";
            courseCmb.ValueMember = "CourseID";
            MainClass.con.Close();
        }

        DataTable dt = new DataTable();
        int totalQuestions = 0;
        double totalMarks = 0;
        int index = 0;
        int attempts = 0, right = 0, wrong = 0;
        string userAnswer;
        string rightAnswer;
        string teacherID;
        double obtainedMarks = 0;

        public void GetQuestions()
        {
            MainClass.con.Open();
            string qry = "select * from vw_ViewQuestions where CourseID = @id";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@id", courseCmb.SelectedValue);
            da.Fill(dt);
            totalQuestions = dt.Rows.Count; // Count Total Rows and store that value in variable.

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                totalMarks += Convert.ToDouble(dt.Rows[i]["Marks"].ToString());
            }

            MainClass.con.Close();
        }

        public void GetInstructorName()
        {
            MainClass.con.Open();
            string qry = "select * from vw_viewteachercourses where [Course ID] = @id";
            SqlDataAdapter da = new SqlDataAdapter(qry, MainClass.con);
            da.SelectCommand.Parameters.AddWithValue("@id", courseCmb.SelectedValue);
            DataTable dt = new DataTable();
            da.Fill(dt);
            teacherID = dt.Rows[0]["Teacher ID"].ToString();
            lblInstructorName.Text = dt.Rows[0]["Teacher"].ToString();
            MainClass.con.Close();
        }

        public void LoadQuestion()
        {
            lblCourse.Text = dt.Rows[index]["Course"].ToString();

            lblQuestionNumber.Text = "Question " + (index + 1) + " of " + totalQuestions;
            lblQuestion.Text = dt.Rows[index]["Question"].ToString() + " (" + dt.Rows[index]["Marks"].ToString() + " Mark)";

            optionA.Text = dt.Rows[index]["Option A"].ToString();
            optionB.Text = dt.Rows[index]["Option B"].ToString();
            optionC.Text = dt.Rows[index]["Option C"].ToString();
            optionD.Text = dt.Rows[index]["Option D"].ToString();

            rightAnswer = dt.Rows[index]["Right Answer"].ToString();
        }

        public void SaveResults()
        {
            float percentage = Convert.ToSingle(right) / Convert.ToSingle(attempts) * 100;

            string grade;

            if (percentage > 90)
            {
                grade = "A+";
            }
            else if (percentage > 80)
            {
                grade = "A";
            }
            else if (percentage > 70)
            {
                grade = "B";
            }
            else if (percentage > 60)
            {
                grade = "C";
            }
            else if (percentage > 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }

            MainClass.con.Open();
            string qry = "insert into tbl_Results (studentid, courseid, totalAttempt, rightAnswers, wrongAnswers, percentage, grade, resultStatus) values (@studentid, @courseid, @totalAttempt, @rightAnswers, @wrongAnswers, @percentage, @grade, @resultStatus)";
            SqlCommand cmd = new SqlCommand(qry, MainClass.con);
            cmd.Parameters.AddWithValue("@studentid", MainClass.userID);
            cmd.Parameters.AddWithValue("@courseid", courseCmb.SelectedValue);
            cmd.Parameters.AddWithValue("@totalAttempt", attempts);
            cmd.Parameters.AddWithValue("@rightAnswers", right);
            cmd.Parameters.AddWithValue("@wrongAnswers", wrong);
            cmd.Parameters.AddWithValue("@percentage", percentage);
            cmd.Parameters.AddWithValue("@grade", grade);
            cmd.Parameters.AddWithValue("@resultStatus", "Not Approved");

            int a = cmd.ExecuteNonQuery();

            if (a > 0)
            {
                MessageBox.Show("Results Uploaded Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Results Could Not Uploaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MainClass.con.Close();
        }

        public void ResetOptions()
        {
            optionA.Checked = false;
            optionB.Checked = false;
            optionC.Checked = false;
            optionD.Checked = false;

            lblMessage.Text = "";
        }

    }
}
