
using System;
using System.Data;
using System.Data.SQLite;
using System.Text;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

            this.Load += DashboardForm_Load;
            this.Activated += DashboardForm_Activated;
        }

        // Dashboard ilk açıldığında
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        // Başka formdan geri dönüldüğünde yenile
        private void DashboardForm_Activated(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        // Bütün Dashboard bilgilerini yükle
        private void LoadDashboardData()
        {
            try
            {
                LoadCoursesCount();
                LoadTasksCount();
                LoadStudyHours();
                LoadExamsCount();
                LoadRecentActivity();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dashboard loading error: " + ex.Message);
            }
        }

        // Toplam ders sayısı
        private void LoadCoursesCount()
        {
            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Courses
                    WHERE UserID = @userID";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    lblCoursesCount.Text =
                        Convert.ToInt32(
                            command.ExecuteScalar()).ToString();
                }
            }
        }

        // Bekleyen görev sayısı
        private void LoadTasksCount()
        {
            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Tasks
                    INNER JOIN Courses
                        ON Tasks.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID
                    AND Tasks.Status = 'Pending'";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    lblTasksCount.Text =
                        Convert.ToInt32(
                            command.ExecuteScalar()).ToString();
                }
            }
        }

        // Toplam çalışma saati
        private void LoadStudyHours()
        {
            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COALESCE(
                        SUM(StudySessions.DurationMinutes), 0)
                    FROM StudySessions
                    INNER JOIN Courses
                        ON StudySessions.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    double minutes =
                        Convert.ToDouble(command.ExecuteScalar());

                    double hours = minutes / 60.0;

                    lblStudyHoursCount.Text =
                        hours.ToString("0.0") + " h";
                }
            }
        }

        // Yaklaşan sınav sayısı
        private void LoadExamsCount()
        {
            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM Exams
                    INNER JOIN Courses
                        ON Exams.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID
                    AND date(Exams.ExamDate) >= date('now')";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    lblExamsCount.Text =
                        Convert.ToInt32(
                            command.ExecuteScalar()).ToString();
                }
            }
        }

        // Son çalışma aktiviteleri
        private void LoadRecentActivity()
        {
            StringBuilder activity = new StringBuilder();

            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        Courses.CourseName,
                        StudySessions.StudyDate,
                        StudySessions.DurationMinutes,
                        StudySessions.Notes
                    FROM StudySessions
                    INNER JOIN Courses
                        ON StudySessions.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID
                    ORDER BY StudySessions.StudyDate DESC
                    LIMIT 3";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        int count = 0;

                        while (reader.Read())
                        {
                            count++;

                            string courseName =
                                reader["CourseName"].ToString();

                            string studyDate =
                                reader["StudyDate"].ToString();

                            int minutes =
                                Convert.ToInt32(
                                    reader["DurationMinutes"]);

                            string notes =
                                reader["Notes"] == DBNull.Value
                                ? ""
                                : reader["Notes"].ToString();

                            activity.AppendLine(
                                courseName + " - " +
                                studyDate + " - " +
                                minutes + " minutes");

                            if (!string.IsNullOrWhiteSpace(notes))
                            {
                                activity.AppendLine(
                                    "Notes: " + notes);
                            }

                            activity.AppendLine();
                        }

                        if (count == 0)
                        {
                            activity.Append(
                                "No recent study activity yet.");
                        }
                    }
                }
            }

            label3.Text = activity.ToString();
            label3.MaximumSize =
                new System.Drawing.Size(750, 0);
            label3.AutoSize = true;
        }

        // Eski boş event metotları
        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void pnlCoursesCard_Paint(
            object sender, PaintEventArgs e)
        {
        }

        private void pnlTasksCard_Paint(
            object sender, PaintEventArgs e)
        {
        }

        // Courses sayfası
        private void btnCourses_Click(object sender, EventArgs e)
        {
            CoursesForm coursesForm = new CoursesForm();
            coursesForm.Show();
        }

        // Tasks sayfası
        private void btnTasks_Click(object sender, EventArgs e)
        {
            TasksExamsForm tasksForm = new TasksExamsForm();
            tasksForm.Show();
        }

        // Study Planner sayfası
        private void btnStudyPlanner_Click(
            object sender, EventArgs e)
        {
            StudyPlannerForm studyForm = new StudyPlannerForm();
            studyForm.Show();
        }

        // Progress sayfası
        private void btnProgress_Click(object sender, EventArgs e)
        {
            ProgressForm progressForm = new ProgressForm();
            progressForm.Show();
        }

        // Reports sayfası
        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
        }

        // Çıkış
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUserID = 0;

            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            this.Close();
        }

        private void DashboardForm_Activated_Old(
            object sender, EventArgs e)
        {
        }
    }
}
