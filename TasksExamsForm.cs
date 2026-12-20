
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class TasksExamsForm : Form
    {
        public TasksExamsForm()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;

            // Form ve tablo olaylarını bağla
            this.Load -= TasksExamsForm_Load;
            this.Load += TasksExamsForm_Load;

            dgvTasks.CellClick -= dgvTasks_CellClick;
            dgvTasks.CellClick += dgvTasks_CellClick;
        }

        private void TasksExamsForm_Load(object sender, EventArgs e)
        {
            cmbTaskType.Items.Clear();
            cmbTaskType.Items.Add("Task");
            cmbTaskType.Items.Add("Exam");
            cmbTaskType.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;

            LoadCourses();
            LoadTasks();
        }

        // Kullanıcının derslerini ComboBox'a yükle
        private void LoadCourses()
        {
            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
    SELECT CourseID, UserID, CourseName
    FROM Courses
    ORDER BY CourseID";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                       

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                           


                            cmbCourse.DataSource = null;
                            cmbCourse.DisplayMember = "CourseName";
                            cmbCourse.ValueMember = "CourseID";
                            cmbCourse.DataSource = table;
                            cmbCourse.SelectedIndex = -1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load courses: " + ex.Message);
            }
        }

        // Task ve Exam kayıtlarını tabloya yükle
        private void LoadTasks()
        {
            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            Tasks.TaskID AS RecordID,
                            Tasks.Title AS Title,
                            Courses.CourseName AS Course,
                            Tasks.CourseID AS CourseID,
                            'Task' AS Type,
                            Tasks.DueDate AS DueDate,
                            Tasks.Status AS Status,
                            Tasks.Description AS Description
                        FROM Tasks
                        INNER JOIN Courses
                            ON Tasks.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID

                        UNION ALL

                        SELECT
                            Exams.ExamID AS RecordID,
                            Exams.ExamName AS Title,
                            Courses.CourseName AS Course,
                            Exams.CourseID AS CourseID,
                            'Exam' AS Type,
                            Exams.ExamDate AS DueDate,
                            'N/A' AS Status,
                            '' AS Description
                        FROM Exams
                        INNER JOIN Courses
                            ON Exams.CourseID = Courses.CourseID
                        WHERE Courses.UserID = @userID

                        ORDER BY DueDate";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvTasks.DataSource = null;
                            dgvTasks.Columns.Clear();

                            dgvTasks.AutoGenerateColumns = true;
                            dgvTasks.DataSource = table;

                            dgvTasks.Columns["RecordID"].HeaderText = "Task ID";
                            dgvTasks.Columns["CourseID"].Visible = false;
                            dgvTasks.Columns["Description"].Visible = false;
                            dgvTasks.Columns["Title"].HeaderText = "Title";
                            dgvTasks.Columns["Course"].HeaderText = "Course";
                            dgvTasks.Columns["Type"].HeaderText = "Type";
                            dgvTasks.Columns["DueDate"].HeaderText = "Due Date";
                            dgvTasks.Columns["Status"].HeaderText = "Status";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load tasks and exams: " + ex.Message);
            }
        }

        // Yeni Task veya Exam ekle
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (title == "")
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            if (cmbCourse.SelectedValue == null ||
                cmbCourse.SelectedValue is DataRowView)
            {
                MessageBox.Show("Please select a course.");
                return;
            }

            int courseID = Convert.ToInt32(cmbCourse.SelectedValue);
            string type = cmbTaskType.Text;
            string status = cmbStatus.Text;
            string dueDate = dtpDueDate.Value.ToString("yyyy-MM-dd");

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    if (type == "Exam")
                    {
                        string query = @"
                            INSERT INTO Exams
                            (CourseID, ExamName, ExamDate, ExamType, MaxScore)
                            VALUES
                            (@courseID, @examName, @examDate, @examType, @maxScore)";

                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@courseID", courseID);
                            command.Parameters.AddWithValue("@examName", title);
                            command.Parameters.AddWithValue("@examDate", dueDate);
                            command.Parameters.AddWithValue("@examType", "Final");
                            command.Parameters.AddWithValue("@maxScore", 100);

                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Exam added successfully!");
                    }
                    else
                    {
                        string query = @"
                            INSERT INTO Tasks
                            (CourseID, Title, Description, DueDate,
                             Priority, Status, CreatedAt)
                            VALUES
                            (@courseID, @title, @description, @dueDate,
                             @priority, @status, @createdAt)";

                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@courseID", courseID);
                            command.Parameters.AddWithValue("@title", title);
                            command.Parameters.AddWithValue("@description", description);
                            command.Parameters.AddWithValue("@dueDate", dueDate);
                            command.Parameters.AddWithValue("@priority", "Medium");
                            command.Parameters.AddWithValue("@status", status);
                            command.Parameters.AddWithValue(
                                "@createdAt",
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Task added successfully!");
                    }
                }

                txtTaskTitle.Clear();
                txtDescription.Clear();
                cmbCourse.SelectedIndex = -1;

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding task or exam: " + ex.Message);
            }
        }

        // Seçilen Task veya Exam kaydını güncelle
        private void btnUpdateTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            if (cmbCourse.SelectedValue == null ||
                cmbCourse.SelectedValue is DataRowView)
            {
                MessageBox.Show("Please select a course.");
                return;
            }

            string title = txtTaskTitle.Text.Trim();

            if (title == "")
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            int recordID = Convert.ToInt32(
                dgvTasks.CurrentRow.Cells["RecordID"].Value);

            string type = Convert.ToString(
                dgvTasks.CurrentRow.Cells["Type"].Value);

            int courseID = Convert.ToInt32(cmbCourse.SelectedValue);
            string dueDate = dtpDueDate.Value.ToString("yyyy-MM-dd");

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query;

                    if (type == "Exam")
                    {
                        query = @"
                            UPDATE Exams
                            SET CourseID = @courseID,
                                ExamName = @title,
                                ExamDate = @dueDate
                            WHERE ExamID = @recordID
                            AND CourseID IN
                            (
                                SELECT CourseID
                                FROM Courses
                                WHERE UserID = @userID
                            )";
                    }
                    else
                    {
                        query = @"
                            UPDATE Tasks
                            SET CourseID = @courseID,
                                Title = @title,
                                Description = @description,
                                DueDate = @dueDate,
                                Status = @status
                            WHERE TaskID = @recordID
                            AND CourseID IN
                            (
                                SELECT CourseID
                                FROM Courses
                                WHERE UserID = @userID
                            )";
                    }

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@courseID", courseID);
                        command.Parameters.AddWithValue("@title", title);
                        command.Parameters.AddWithValue("@dueDate", dueDate);
                        command.Parameters.AddWithValue("@recordID", recordID);
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        if (type != "Exam")
                        {
                            command.Parameters.AddWithValue(
                                "@description", txtDescription.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@status", cmbStatus.Text);
                        }

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                            MessageBox.Show("Record updated successfully!");
                        else
                            MessageBox.Show("Record could not be updated.");
                    }
                }

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message);
            }
        }

        // Tablo satırına tıklanınca bilgileri alanlara getir
        private void dgvTasks_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTasks.Rows[e.RowIndex];

            txtTaskTitle.Text = Convert.ToString(
                row.Cells["Title"].Value);

            dtpDueDate.Value = Convert.ToDateTime(
                row.Cells["DueDate"].Value);

            cmbCourse.SelectedValue = Convert.ToInt32(
                row.Cells["CourseID"].Value);

            string type = Convert.ToString(
                row.Cells["Type"].Value);

            cmbTaskType.Text = type;

            if (type == "Task")
            {
                cmbStatus.Text = Convert.ToString(
                    row.Cells["Status"].Value);

                txtDescription.Text = Convert.ToString(
                    row.Cells["Description"].Value);
            }
            else
            {
                txtDescription.Clear();
                cmbStatus.SelectedIndex = 0;
            }
        }

        // Seçilen Task veya Exam kaydını sil
        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow == null)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            int recordID = Convert.ToInt32(
                dgvTasks.CurrentRow.Cells["RecordID"].Value);

            string type = Convert.ToString(
                dgvTasks.CurrentRow.Cells["Type"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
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

                    string query;

                    if (type == "Exam")
                    {
                        query = @"
                            DELETE FROM Exams
                            WHERE ExamID = @recordID
                            AND CourseID IN
                            (
                                SELECT CourseID
                                FROM Courses
                                WHERE UserID = @userID
                            )";
                    }
                    else
                    {
                        query = @"
                            DELETE FROM Tasks
                            WHERE TaskID = @recordID
                            AND CourseID IN
                            (
                                SELECT CourseID
                                FROM Courses
                                WHERE UserID = @userID
                            )";
                    }

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@recordID", recordID);
                        command.Parameters.AddWithValue(
                            "@userID", Session.CurrentUserID);

                        int deleted = command.ExecuteNonQuery();

                        if (deleted > 0)
                            MessageBox.Show("Record deleted successfully!");
                        else
                            MessageBox.Show("Record could not be deleted.");
                    }
                }

                txtTaskTitle.Clear();
                txtDescription.Clear();
                cmbCourse.SelectedIndex = -1;

                LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }
        }

        private void lblPageTitle_Click(object sender, EventArgs e)
        {
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
