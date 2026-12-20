
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class ProgressForm : Form
    {
        public ProgressForm()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;

            this.Load -= ProgressForm_Load;
            this.Load += ProgressForm_Load;
        }

        // Form açıldığında bütün istatistikleri yükle
        private void ProgressForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
            LoadCoursePerformance();
        }

        // Genel istatistikleri hesapla
        private void LoadStatistics()
        {
            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    // Average Grade
                    string averageQuery = @"
                        SELECT AVG(Grades.Score)
                        FROM Grades
                        INNER JOIN Exams
                            ON Grades.ExamID = Exams.ExamID
                        INNER JOIN Courses
                            ON Exams.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(averageQuery, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        object result = command.ExecuteScalar();

                        double average = 0;

                        if (result != null && result != DBNull.Value)
                            average = Convert.ToDouble(result);

                        lblAverageValue.Text = average.ToString("0.00");
                    }

                    // Completed Tasks
                    string tasksQuery = @"
                        SELECT COUNT(*)
                        FROM Tasks
                        INNER JOIN Courses
                            ON Tasks.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID
                        AND Tasks.Status = 'Completed'";

                    using (SQLiteCommand command =
                        new SQLiteCommand(tasksQuery, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        lblCompletedTasksValue.Text =
                            Convert.ToInt32(command.ExecuteScalar()).ToString();
                    }

                    // Total Study Hours
                    string hoursQuery = @"
                        SELECT COALESCE(SUM(StudySessions.DurationMinutes), 0)
                        FROM StudySessions
                        INNER JOIN Courses
                            ON StudySessions.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(hoursQuery, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        double minutes =
                            Convert.ToDouble(command.ExecuteScalar());

                        double hours = minutes / 60.0;

                        lblStudyHoursValue.Text = hours.ToString("0.0") + " h";
                    }

                    // Completed Sessions
                    string sessionsQuery = @"
                        SELECT COUNT(*)
                        FROM StudySessions
                        INNER JOIN Courses
                            ON StudySessions.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(sessionsQuery, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        lblCompletedSessionsValue.Text =
                            Convert.ToInt32(command.ExecuteScalar()).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading statistics: " + ex.Message);
            }
        }

        // Ders bazında performans bilgilerini yükle
        private void LoadCoursePerformance()
        {
            try
            {
                dgvCoursePerformance.Rows.Clear();

                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            Courses.CourseID,
                            Courses.CourseName,

                            (
                                SELECT COUNT(*)
                                FROM Tasks
                                WHERE Tasks.CourseID = Courses.CourseID
                                AND Tasks.Status = 'Completed'
                            ) AS CompletedTasks,

                            (
                                SELECT AVG(Grades.Score)
                                FROM Exams
                                INNER JOIN Grades
                                    ON Exams.ExamID = Grades.ExamID
                                WHERE Exams.CourseID = Courses.CourseID
                            ) AS AverageGrade,

                            CASE
                                WHEN (
                                    SELECT COUNT(*)
                                    FROM Tasks
                                    WHERE Tasks.CourseID = Courses.CourseID
                                ) = 0
                                THEN 0

                                ELSE
                                (
                                    SELECT COUNT(*)
                                    FROM Tasks
                                    WHERE Tasks.CourseID = Courses.CourseID
                                    AND Tasks.Status = 'Completed'
                                ) * 100.0 /
                                (
                                    SELECT COUNT(*)
                                    FROM Tasks
                                    WHERE Tasks.CourseID = Courses.CourseID
                                )
                            END AS Progress

                        FROM Courses
                        WHERE Courses.UserID = @userID
                        ORDER BY Courses.CourseName";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        using (SQLiteDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string courseName =
                                    reader["CourseName"].ToString();

                                int completedTasks =
                                    Convert.ToInt32(reader["CompletedTasks"]);

                                string averageGrade = "N/A";

                                if (reader["AverageGrade"] != DBNull.Value)
                                {
                                    averageGrade =
                                        Convert.ToDouble(
                                            reader["AverageGrade"]
                                        ).ToString("0.00");
                                }

                                double progress =
                                    Convert.ToDouble(reader["Progress"]);

                                dgvCoursePerformance.Rows.Add(
                                    courseName,
                                    completedTasks,
                                    averageGrade,
                                    progress.ToString("0.0") + "%"
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading course performance: " + ex.Message);
            }
        }

        // Designer tarafından kullanılan boş olaylar
        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
