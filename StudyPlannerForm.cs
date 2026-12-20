
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class StudyPlannerForm : Form
    {
        public StudyPlannerForm()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;

            this.Load += StudyPlannerForm_Load;

            btnAddSession.Click += btnAddSession_Click;
            btnUpdateSession.Click += btnUpdateSession_Click;
            btnDeleteSession.Click += btnDeleteSession_Click;

            dgvStudySessions.CellClick += dgvStudySessions_CellClick;
        }

        // Form açıldığında
        private void StudyPlannerForm_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureTimeColumns();

                LoadSubjects();
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Study Planner: " + ex.Message);
            }
        }

        // Veritabanına başlangıç ve bitiş saati sütunlarını ekle
        private void EnsureTimeColumns()
        {
            using (SQLiteConnection connection = Database.GetConnection())
            {
                connection.Open();

                List<string> columns = new List<string>();

                string checkQuery = "PRAGMA table_info(StudySessions)";

                using (SQLiteCommand command =
                    new SQLiteCommand(checkQuery, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            columns.Add(reader["name"].ToString());
                        }
                    }
                }

                if (!columns.Contains("StartTime"))
                {
                    using (SQLiteCommand command = new SQLiteCommand(
                        "ALTER TABLE StudySessions ADD COLUMN StartTime TEXT",
                        connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                if (!columns.Contains("EndTime"))
                {
                    using (SQLiteCommand command = new SQLiteCommand(
                        "ALTER TABLE StudySessions ADD COLUMN EndTime TEXT",
                        connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        // Kullanıcının derslerini Subject kutusuna yükle
        private void LoadSubjects()
        {
            using (SQLiteConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT CourseID, CourseName
                    FROM Courses
                    WHERE UserID = @userID
                    ORDER BY CourseName";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(command))
                    {
                        System.Data.DataTable table =
                            new System.Data.DataTable();

                        adapter.Fill(table);

                        cmbSubject.DataSource = null;
                        cmbSubject.DisplayMember = "CourseName";
                        cmbSubject.ValueMember = "CourseID";
                        cmbSubject.DataSource = table;
                        cmbSubject.SelectedIndex = -1;
                    }
                }
            }
        }

        // Çalışma kayıtlarını tabloya yükle
        private void LoadSessions()
        {
            dgvStudySessions.Rows.Clear();

            using (SQLiteConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        StudySessions.SessionID,
                        Courses.CourseName,
                        StudySessions.StudyDate,
                        StudySessions.StartTime,
                        StudySessions.EndTime,
                        StudySessions.DurationMinutes,
                        StudySessions.Notes,
                        StudySessions.CourseID
                    FROM StudySessions
                    INNER JOIN Courses
                        ON StudySessions.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID
                    ORDER BY StudySessions.StudyDate DESC";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string duration =
                                reader["DurationMinutes"].ToString() + " min";

                            dgvStudySessions.Rows.Add(
                                reader["SessionID"],
                                reader["CourseName"],
                                Convert.ToDateTime(
                                    reader["StudyDate"]).ToString("dd.MM.yyyy"),
                                reader["StartTime"].ToString(),
                                reader["EndTime"].ToString(),
                                duration
                            );
                        }
                    }
                }
            }
        }

        // Yeni çalışma oturumu ekle
        private void btnAddSession_Click(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedValue == null ||
                cmbSubject.SelectedValue is DataRowView)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            int courseID = Convert.ToInt32(cmbSubject.SelectedValue);

            DateTime startTime = dtpStartTime.Value;
            DateTime endTime = dtpEndTime.Value;

            if (endTime <= startTime)
            {
                MessageBox.Show(
                    "End Time must be later than Start Time.");
                return;
            }

            int duration = (int)(endTime - startTime).TotalMinutes;

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO StudySessions
                        (CourseID, StudyDate, DurationMinutes, Notes,
                         StartTime, EndTime)
                        VALUES
                        (@courseID, @studyDate, @duration, @notes,
                         @startTime, @endTime)";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseID", courseID);

                        command.Parameters.AddWithValue(
                            "@studyDate",
                            dtpStudyDate.Value.ToString("yyyy-MM-dd"));

                        command.Parameters.AddWithValue("@duration", duration);
                        command.Parameters.AddWithValue("@notes", txtNotes.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@startTime", startTime.ToString("HH:mm:ss"));

                        command.Parameters.AddWithValue(
                            "@endTime", endTime.ToString("HH:mm:ss"));

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Study session added successfully!");

                ClearFields();
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding session: " + ex.Message);
            }
        }

        // Tablodan kayıt seç
        private void dgvStudySessions_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStudySessions.Rows[e.RowIndex];

            int sessionID = Convert.ToInt32(row.Cells[0].Value);

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            StudySessions.*,
                            Courses.CourseName
                        FROM StudySessions
                        INNER JOIN Courses
                            ON StudySessions.CourseID = Courses.CourseID
                        WHERE StudySessions.SessionID = @sessionID
                        AND Courses.UserID = @userID";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@sessionID", sessionID);
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbSubject.SelectedValue =
                                    Convert.ToInt32(reader["CourseID"]);

                                dtpStudyDate.Value =
                                    Convert.ToDateTime(reader["StudyDate"]);

                                if (reader["StartTime"] != DBNull.Value)
                                {
                                    dtpStartTime.Value = DateTime.Today.Add(
                                        TimeSpan.Parse(reader["StartTime"].ToString()));
                                }

                                if (reader["EndTime"] != DBNull.Value)
                                {
                                    dtpEndTime.Value = DateTime.Today.Add(
                                        TimeSpan.Parse(reader["EndTime"].ToString()));
                                }

                                txtNotes.Text =
                                    reader["Notes"] == DBNull.Value
                                    ? ""
                                    : reader["Notes"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting session: " + ex.Message);
            }
        }

        // Seçilen çalışma oturumunu güncelle
        private void btnUpdateSession_Click(object sender, EventArgs e)
        {
            if (dgvStudySessions.CurrentRow == null)
            {
                MessageBox.Show("Please select a session first.");
                return;
            }

            if (cmbSubject.SelectedValue == null ||
                cmbSubject.SelectedValue is DataRowView)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            DateTime startTime = dtpStartTime.Value;
            DateTime endTime = dtpEndTime.Value;

            if (endTime <= startTime)
            {
                MessageBox.Show(
                    "End Time must be later than Start Time.");
                return;
            }

            int sessionID = Convert.ToInt32(
                dgvStudySessions.CurrentRow.Cells[0].Value);

            int courseID = Convert.ToInt32(cmbSubject.SelectedValue);

            int duration = (int)(endTime - startTime).TotalMinutes;

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE StudySessions
                        SET CourseID = @courseID,
                            StudyDate = @studyDate,
                            DurationMinutes = @duration,
                            Notes = @notes,
                            StartTime = @startTime,
                            EndTime = @endTime
                        WHERE SessionID = @sessionID
                        AND CourseID IN
                        (
                            SELECT CourseID
                            FROM Courses
                            WHERE UserID = @userID
                        )";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseID", courseID);

                        command.Parameters.AddWithValue(
                            "@studyDate",
                            dtpStudyDate.Value.ToString("yyyy-MM-dd"));

                        command.Parameters.AddWithValue("@duration", duration);
                        command.Parameters.AddWithValue("@notes", txtNotes.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@startTime", startTime.ToString("HH:mm:ss"));

                        command.Parameters.AddWithValue(
                            "@endTime", endTime.ToString("HH:mm:ss"));

                        command.Parameters.AddWithValue("@sessionID", sessionID);
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                            MessageBox.Show("Study session updated successfully!");
                        else
                            MessageBox.Show("Session could not be updated.");
                    }
                }

                ClearFields();
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating session: " + ex.Message);
            }
        }

        // Seçilen çalışma oturumunu sil
        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            if (dgvStudySessions.CurrentRow == null)
            {
                MessageBox.Show("Please select a session first.");
                return;
            }

            int sessionID = Convert.ToInt32(
                dgvStudySessions.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this study session?",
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

                    string query = @"
                        DELETE FROM StudySessions
                        WHERE SessionID = @sessionID
                        AND CourseID IN
                        (
                            SELECT CourseID
                            FROM Courses
                            WHERE UserID = @userID
                        )";

                    using (SQLiteCommand command =
                        new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@sessionID", sessionID);
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        int deleted = command.ExecuteNonQuery();

                        if (deleted > 0)
                            MessageBox.Show("Study session deleted successfully!");
                        else
                            MessageBox.Show("Session could not be deleted.");
                    }
                }

                ClearFields();
                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting session: " + ex.Message);
            }
        }

        // Alanları temizle
        private void ClearFields()
        {
            cmbSubject.SelectedIndex = -1;
            dtpStudyDate.Value = DateTime.Today;
            dtpStartTime.Value = DateTime.Now;
            dtpEndTime.Value = DateTime.Now.AddHours(1);
            txtNotes.Clear();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

