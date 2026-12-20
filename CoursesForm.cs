using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class CoursesForm : Form
    {
        public CoursesForm()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;
            LoadCourses();
        }

        private void lblCourseList_Click(object sender, EventArgs e)
        {

        }

        private void CoursesForm_Load(object sender, EventArgs e)
        {

        }


        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            string courseName = txtCourseName.Text.Trim();
            string instructor = txtInstructor.Text.Trim();
            int credits = Convert.ToInt32(numCredits.Value);

            if (courseName == "")
            {
                MessageBox.Show("Please enter course name.");
                return;
            }

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Courses
                             (UserID, CourseName, Instructor, Credits, CreatedAt)
                             VALUES
                             (@userID, @courseName, @instructor, @credits, @createdAt)";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", Session.CurrentUserID);
                        command.Parameters.AddWithValue("@courseName", courseName);
                        command.Parameters.AddWithValue("@instructor", instructor);
                        command.Parameters.AddWithValue("@credits", credits);
                        command.Parameters.AddWithValue("@createdAt",
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Course added successfully!");

                txtCourseName.Clear();
                txtInstructor.Clear();
                numCredits.Value = numCredits.Minimum;

                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding course: " + ex.Message);
            }
        }

        private void LoadCourses()
        {
            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT CourseID, CourseName, Instructor, Credits
                             FROM Courses
                             WHERE UserID = @userID";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", Session.CurrentUserID);

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvCourses.DataSource = null;
                            dgvCourses.Columns.Clear();

                            dgvCourses.AutoGenerateColumns = true;
                            dgvCourses.DataSource = table;

                            dgvCourses.Columns["CourseID"].HeaderText = "Course ID";
                            dgvCourses.Columns["CourseName"].HeaderText = "Course Name";
                            dgvCourses.Columns["Instructor"].HeaderText = "Instructor";
                            dgvCourses.Columns["Credits"].HeaderText = "Credits";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load courses: " + ex.Message);
            }
        }


        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
                txtInstructor.Text = row.Cells["Instructor"].Value.ToString();
                numCredits.Value = Convert.ToDecimal(row.Cells["Credits"].Value);
            }
        }

        private void btnUpdateCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            int courseID = Convert.ToInt32(
                dgvCourses.CurrentRow.Cells["CourseID"].Value);

            string courseName = txtCourseName.Text.Trim();
            string instructor = txtInstructor.Text.Trim();
            int credits = Convert.ToInt32(numCredits.Value);

            if (courseName == "")
            {
                MessageBox.Show("Please enter course name.");
                return;
            }

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE Courses
                             SET CourseName = @courseName,
                                 Instructor = @instructor,
                                 Credits = @credits
                             WHERE CourseID = @courseID
                             AND UserID = @userID";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseName", courseName);
                        command.Parameters.AddWithValue("@instructor", instructor);
                        command.Parameters.AddWithValue("@credits", credits);
                        command.Parameters.AddWithValue("@courseID", courseID);
                        command.Parameters.AddWithValue("@userID", Session.CurrentUserID);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                            MessageBox.Show("Course updated successfully!");
                        else
                            MessageBox.Show("Course could not be updated.");
                    }
                }

                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating course: " + ex.Message);
            }
        }

        private void btnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            int courseID = Convert.ToInt32(
                dgvCourses.CurrentRow.Cells["CourseID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this course?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"DELETE FROM Courses
                             WHERE CourseID = @courseID
                             AND UserID = @userID";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseID", courseID);
                        command.Parameters.AddWithValue("@userID", Session.CurrentUserID);

                        int deleted = command.ExecuteNonQuery();

                        if (deleted > 0)
                            MessageBox.Show("Course deleted successfully!");
                        else
                            MessageBox.Show("Course could not be deleted.");
                    }
                }

                txtCourseName.Clear();
                txtInstructor.Clear();
                numCredits.Value = numCredits.Minimum;

                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting course: " + ex.Message);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
