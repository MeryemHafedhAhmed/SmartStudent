
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using ClosedXML.Excel;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace SmartStudent
{
    public partial class ReportsForm : Form
    {
        // Raporların saklanacağı klasör
        private string ReportsFolder
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "SmartStudent",
                    "Reports");
            }
        }

        public ReportsForm()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;

            this.Load += ReportsForm_Load;

            // Delete butonu
            btnDeleteReport.Click += btnDeleteReport_Click;

            // Tabloya çift tıklama
            dgvSavedReports.CellDoubleClick +=
                dgvSavedReports_CellDoubleClick;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReports();
            LoadSavedReports();
        }

        // Rapor klasörünü oluştur
        private void EnsureReportsFolder()
        {
            if (!Directory.Exists(ReportsFolder))
            {
                Directory.CreateDirectory(ReportsFolder);
            }
        }

        // Bütün akademik raporları yenile
        private void LoadReports()
        {
            try
            {
                LoadTotalCourses();
                LoadTotalTasks();
                LoadStudyHours();
                LoadAverageGrade();
                LoadCourseDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading reports: " + ex.Message);
            }
        }

        // Toplam ders sayısı
        private void LoadTotalCourses()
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

                    lblTotalCoursesValue.Text =
                        Convert.ToInt32(
                            command.ExecuteScalar()).ToString();
                }
            }
        }

        // Toplam görev sayısı
        private void LoadTotalTasks()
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
                    WHERE Courses.UserID = @userID";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    lblTotalTasksValue.Text =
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

                    lblStudyHoursValue.Text =
                        (minutes / 60.0).ToString("0.0") + " h";
                }
            }
        }

        // Genel sınav notu ortalaması
        private void LoadAverageGrade()
        {
            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT AVG(Grades.Score)
                    FROM Grades
                    INNER JOIN Exams
                        ON Grades.ExamID = Exams.ExamID
                    INNER JOIN Courses
                        ON Exams.CourseID = Courses.CourseID
                    WHERE Courses.UserID = @userID";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@userID", Session.CurrentUserID);

                    object result = command.ExecuteScalar();

                    double average = 0;

                    if (result != null && result != DBNull.Value)
                    {
                        average = Convert.ToDouble(result);
                    }

                    lblAverageGradeValue.Text =
                        average.ToString("0.00");
                }
            }
        }

        // Ders bazında raporlar
        private void LoadCourseDetails()
        {
            dgvReportDetails.Rows.Clear();

            using (SQLiteConnection connection =
                Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        Courses.CourseName,

                        (
                            SELECT AVG(Grades.Score)
                            FROM Exams
                            INNER JOIN Grades
                                ON Exams.ExamID = Grades.ExamID
                            WHERE Exams.CourseID = Courses.CourseID
                        ) AS AverageGrade,

                        (
                            SELECT COUNT(*)
                            FROM Tasks
                            WHERE Tasks.CourseID = Courses.CourseID
                            AND Tasks.Status = 'Completed'
                        ) AS CompletedTasks,

                        (
                            SELECT COALESCE(
                                SUM(StudySessions.DurationMinutes), 0)
                            FROM StudySessions
                            WHERE StudySessions.CourseID =
                                Courses.CourseID
                        ) AS StudyMinutes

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
                            string averageGrade = "N/A";

                            if (reader["AverageGrade"] != DBNull.Value)
                            {
                                averageGrade =
                                    Convert.ToDouble(
                                        reader["AverageGrade"])
                                    .ToString("0.00");
                            }

                            int completedTasks =
                                Convert.ToInt32(
                                    reader["CompletedTasks"]);

                            double studyHours =
                                Convert.ToDouble(
                                    reader["StudyMinutes"]) / 60.0;

                            dgvReportDetails.Rows.Add(
                                reader["CourseName"].ToString(),
                                averageGrade,
                                completedTasks,
                                studyHours.ToString("0.0") + " h"
                            );
                        }
                    }
                }
            }
        }

        // Add Grade butonu
        private void btnGrade_Click(object sender, EventArgs e)
        {
            using (Form gradeForm = new Form())
            {
                gradeForm.Text = "Add Exam Grade";
                gradeForm.Size = new Size(420, 320);
                gradeForm.StartPosition =
                    FormStartPosition.CenterParent;
                gradeForm.FormBorderStyle =
                    FormBorderStyle.FixedDialog;
                gradeForm.MaximizeBox = false;
                gradeForm.MinimizeBox = false;
                gradeForm.BackColor = Color.LavenderBlush;

                Label lblCourse = new Label();
                lblCourse.Text = "Select Course";
                lblCourse.Location = new Point(25, 20);
                lblCourse.AutoSize = true;

                ComboBox cmbGradeCourse = new ComboBox();
                cmbGradeCourse.Location = new Point(25, 45);
                cmbGradeCourse.Size = new Size(350, 30);
                cmbGradeCourse.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                Label lblExam = new Label();
                lblExam.Text = "Select Exam";
                lblExam.Location = new Point(25, 85);
                lblExam.AutoSize = true;

                ComboBox cmbGradeExam = new ComboBox();
                cmbGradeExam.Location = new Point(25, 110);
                cmbGradeExam.Size = new Size(350, 30);
                cmbGradeExam.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                Label lblScore = new Label();
                lblScore.Text = "Your Score (0 - 100)";
                lblScore.Location = new Point(25, 150);
                lblScore.AutoSize = true;

                NumericUpDown numScore = new NumericUpDown();
                numScore.Location = new Point(25, 175);
                numScore.Size = new Size(350, 30);
                numScore.Minimum = 0;
                numScore.Maximum = 100;
                numScore.DecimalPlaces = 2;

                Button btnSave = new Button();
                btnSave.Text = "Save Grade";
                btnSave.Location = new Point(25, 225);
                btnSave.Size = new Size(350, 40);
                btnSave.BackColor = Color.DarkSlateBlue;
                btnSave.ForeColor = Color.White;
                btnSave.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                // Dersleri yükle
                using (SQLiteConnection connection =
                    Database.GetConnection())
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
                            DataTable courses = new DataTable();
                            adapter.Fill(courses);

                            cmbGradeCourse.DisplayMember =
                                "CourseName";
                            cmbGradeCourse.ValueMember = "CourseID";
                            cmbGradeCourse.DataSource = courses;
                            cmbGradeCourse.SelectedIndex = -1;
                        }
                    }
                }

                // Ders seçildiğinde sınavları getir
                cmbGradeCourse.SelectedIndexChanged += (s, args) =>
                {
                    if (cmbGradeCourse.SelectedValue == null ||
                        cmbGradeCourse.SelectedValue is DataRowView)
                        return;

                    int courseID =
                        Convert.ToInt32(
                            cmbGradeCourse.SelectedValue);

                    using (SQLiteConnection connection =
                        Database.GetConnection())
                    {
                        connection.Open();

                        string query = @"
                            SELECT ExamID, ExamName
                            FROM Exams
                            WHERE CourseID = @courseID
                            ORDER BY ExamDate";

                        using (SQLiteCommand command =
                            new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue(
                                "@courseID", courseID);

                            using (SQLiteDataAdapter adapter =
                                new SQLiteDataAdapter(command))
                            {
                                DataTable exams = new DataTable();
                                adapter.Fill(exams);

                                cmbGradeExam.DataSource = null;
                                cmbGradeExam.DisplayMember =
                                    "ExamName";
                                cmbGradeExam.ValueMember = "ExamID";
                                cmbGradeExam.DataSource = exams;
                                cmbGradeExam.SelectedIndex = -1;
                            }
                        }
                    }
                };

                // Notu kaydet
                btnSave.Click += (s, args) =>
                {
                    if (cmbGradeCourse.SelectedValue == null ||
                        cmbGradeCourse.SelectedValue is DataRowView)
                    {
                        MessageBox.Show(
                            "Please select a course.");
                        return;
                    }

                    if (cmbGradeExam.SelectedValue == null ||
                        cmbGradeExam.SelectedValue is DataRowView)
                    {
                        MessageBox.Show(
                            "Please select an exam.");
                        return;
                    }

                    int examID =
                        Convert.ToInt32(
                            cmbGradeExam.SelectedValue);

                    double score =
                        Convert.ToDouble(numScore.Value);

                    try
                    {
                        using (SQLiteConnection connection =
                            Database.GetConnection())
                        {
                            connection.Open();

                            string query = @"
                                INSERT INTO Grades
                                (ExamID, Score, CreatedAt)
                                SELECT
                                    Exams.ExamID,
                                    @score,
                                    @createdAt
                                FROM Exams
                                INNER JOIN Courses
                                    ON Exams.CourseID =
                                        Courses.CourseID
                                WHERE Exams.ExamID = @examID
                                AND Courses.UserID = @userID";

                            using (SQLiteCommand command =
                                new SQLiteCommand(query, connection))
                            {
                                command.Parameters.AddWithValue(
                                    "@score", score);

                                command.Parameters.AddWithValue(
                                    "@createdAt",
                                    DateTime.Now.ToString(
                                        "yyyy-MM-dd HH:mm:ss"));

                                command.Parameters.AddWithValue(
                                    "@examID", examID);

                                command.Parameters.AddWithValue(
                                    "@userID", Session.CurrentUserID);

                                int result =
                                    command.ExecuteNonQuery();

                                if (result == 0)
                                {
                                    MessageBox.Show(
                                        "Grade could not be saved.");
                                    return;
                                }
                            }
                        }

                        MessageBox.Show(
                            "Grade saved successfully!");

                        gradeForm.DialogResult = DialogResult.OK;
                        gradeForm.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error saving grade: " + ex.Message);
                    }
                };

                gradeForm.Controls.Add(lblCourse);
                gradeForm.Controls.Add(cmbGradeCourse);
                gradeForm.Controls.Add(lblExam);
                gradeForm.Controls.Add(cmbGradeExam);
                gradeForm.Controls.Add(lblScore);
                gradeForm.Controls.Add(numScore);
                gradeForm.Controls.Add(btnSave);

                if (gradeForm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReports();
                }
            }
        }

        // PDF dışa aktarma
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureReportsFolder();

                using (SaveFileDialog saveDialog =
                    new SaveFileDialog())
                {
                    saveDialog.Filter =
                        "PDF Files (*.pdf)|*.pdf";

                    saveDialog.FileName =
     "SmartStudent_Report_" +
     DateTime.Now.ToString("yyyyMMdd_HHmmss") +
     ".pdf";

                    saveDialog.Title = "Save PDF Report";

                    saveDialog.InitialDirectory = ReportsFolder;

                    if (saveDialog.ShowDialog() != DialogResult.OK)
                        return;

                    PdfDocument document = new PdfDocument();
                    document.Info.Title =
                        "SmartStudent Academic Report";

                    PdfPage page = document.AddPage();
                    page.Size = PdfSharp.PageSize.A4;

                    XGraphics graphics =
                        XGraphics.FromPdfPage(page);

                    XFont titleFont =
                        new XFont("Arial", 20, XFontStyleEx.Bold);

                    XFont headingFont =
                        new XFont("Arial", 12, XFontStyleEx.Bold);

                    XFont normalFont =
                        new XFont("Arial", 10, XFontStyleEx.Regular);

                    double y = 45;

                    graphics.DrawString(
                        "SmartStudent - Reports & Analytics",
                        titleFont,
                        XBrushes.DarkSlateBlue,
                        new XPoint(40, y));

                    y += 35;

                    graphics.DrawString(
                        "Total Courses: " +
                        lblTotalCoursesValue.Text,
                        normalFont,
                        XBrushes.Black,
                        new XPoint(40, y));

                    y += 20;

                    graphics.DrawString(
                        "Total Tasks: " +
                        lblTotalTasksValue.Text,
                        normalFont,
                        XBrushes.Black,
                        new XPoint(40, y));

                    y += 20;

                    graphics.DrawString(
                        "Total Study Hours: " +
                        lblStudyHoursValue.Text,
                        normalFont,
                        XBrushes.Black,
                        new XPoint(40, y));

                    y += 20;

                    graphics.DrawString(
                        "Average Grade: " +
                        lblAverageGradeValue.Text,
                        normalFont,
                        XBrushes.Black,
                        new XPoint(40, y));

                    y += 40;

                    graphics.DrawString(
                        "Course Report Details",
                        headingFont,
                        XBrushes.DarkSlateBlue,
                        new XPoint(40, y));

                    y += 25;

                    string[] headers =
                    {
                        "Course",
                        "Average Grade",
                        "Completed Tasks",
                        "Study Hours"
                    };

                    double[] widths = { 130, 110, 120, 100 };

                    double x = 40;

                    for (int i = 0; i < headers.Length; i++)
                    {
                        graphics.DrawString(
                            headers[i],
                            headingFont,
                            XBrushes.Black,
                            new XRect(x, y, widths[i], 25),
                            XStringFormats.TopLeft);

                        x += widths[i];
                    }

                    y += 25;

                    foreach (DataGridViewRow row
                        in dgvReportDetails.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        x = 40;

                        for (int i = 0; i < 4; i++)
                        {
                            string value =
                                row.Cells[i].Value == null
                                ? ""
                                : row.Cells[i].Value.ToString();

                            graphics.DrawString(
                                value,
                                normalFont,
                                XBrushes.Black,
                                new XRect(x, y, widths[i], 30),
                                XStringFormats.TopLeft);

                            x += widths[i];
                        }

                        y += 25;

                        if (y > 780)
                        {
                            page = document.AddPage();
                            page.Size = PdfSharp.PageSize.A4;

                            graphics =
                                XGraphics.FromPdfPage(page);

                            y = 45;
                        }
                    }

                    document.Save(saveDialog.FileName);
                    document.Close();

                    LoadSavedReports();

                    MessageBox.Show(
                        "PDF exported successfully!\n\nSaved to:\n" +
                        saveDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF export error: " + ex.Message);
            }
        }

        // Excel dışa aktarma
        private void btnExportExcel_Click(
            object sender, EventArgs e)
        {
            try
            {
                EnsureReportsFolder();

                using (SaveFileDialog saveDialog =
                    new SaveFileDialog())
                {
                    saveDialog.Filter =
                        "Excel Files (*.xlsx)|*.xlsx";

                    saveDialog.FileName =
     "SmartStudent_Report_" +
     DateTime.Now.ToString("yyyyMMdd_HHmmss") +
     ".xlsx";

                    saveDialog.Title = "Save Excel Report";

                    saveDialog.InitialDirectory = ReportsFolder;

                    if (saveDialog.ShowDialog() != DialogResult.OK)
                        return;

                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        var worksheet =
                            workbook.Worksheets.Add("Student Report");

                        worksheet.Cell("A1").Value =
                            "SmartStudent - Reports & Analytics";

                        worksheet.Cell("A1").Style.Font.Bold = true;
                        worksheet.Cell("A1").Style.Font.FontSize = 18;

                        worksheet.Cell("A3").Value = "Total Courses";
                        worksheet.Cell("B3").Value =
                            lblTotalCoursesValue.Text;

                        worksheet.Cell("A4").Value = "Total Tasks";
                        worksheet.Cell("B4").Value =
                            lblTotalTasksValue.Text;

                        worksheet.Cell("A5").Value =
                            "Total Study Hours";

                        worksheet.Cell("B5").Value =
                            lblStudyHoursValue.Text;

                        worksheet.Cell("A6").Value =
                            "Average Grade";

                        worksheet.Cell("B6").Value =
                            lblAverageGradeValue.Text;

                        worksheet.Cell("A8").Value = "Course";
                        worksheet.Cell("B8").Value = "Average Grade";
                        worksheet.Cell("C8").Value =
                            "Completed Tasks";

                        worksheet.Cell("D8").Value = "Study Hours";

                        worksheet.Range("A8:D8").Style.Font.Bold = true;

                        worksheet.Range("A8:D8").Style.Fill
                            .BackgroundColor = XLColor.LightBlue;

                        int excelRow = 9;

                        foreach (DataGridViewRow row
                            in dgvReportDetails.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            for (int i = 0; i < 4; i++)
                            {
                                worksheet.Cell(
                                    excelRow, i + 1).Value =
                                    row.Cells[i].Value == null
                                    ? ""
                                    : row.Cells[i].Value.ToString();
                            }

                            excelRow++;
                        }

                        worksheet.Columns().AdjustToContents();

                        workbook.SaveAs(saveDialog.FileName);
                    }

                    LoadSavedReports();

                    MessageBox.Show(
                        "Excel exported successfully!\n\nSaved to:\n" +
                        saveDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Excel export error: " + ex.Message);
            }
        }

        // Kaydedilmiş PDF ve Excel raporlarını listele
        private void LoadSavedReports()
        {
            try
            {
                EnsureReportsFolder();

                DataTable table = new DataTable();

                table.Columns.Add("File Name");
                table.Columns.Add("File Type");
                table.Columns.Add("Date Modified");
                table.Columns.Add("FullPath");

                string[] files =
                    Directory.GetFiles(ReportsFolder);

                foreach (string file in files)
                {
                    string extension =
                        Path.GetExtension(file).ToLower();

                    if (extension != ".pdf" &&
                        extension != ".xlsx")
                    {
                        continue;
                    }

                    FileInfo info = new FileInfo(file);

                    string fileType =
                        extension == ".pdf" ? "PDF" : "Excel";

                    table.Rows.Add(
                        info.Name,
                        fileType,
                        info.LastWriteTime.ToString(
                            "dd.MM.yyyy HH:mm"),
                        info.FullName
                    );
                }

                dgvSavedReports.DataSource = table;

                // Dosya yolunu kullanıcıya gösterme
                if (dgvSavedReports.Columns["FullPath"] != null)
                {
                    dgvSavedReports.Columns["FullPath"]
                        .Visible = false;
                }

                dgvSavedReports.ReadOnly = true;
                dgvSavedReports.AllowUserToAddRows = false;
                dgvSavedReports.AllowUserToDeleteRows = false;
                dgvSavedReports.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvSavedReports.MultiSelect = false;
                dgvSavedReports.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading saved reports: " + ex.Message);
            }
        }

        // Seçilen raporun yolunu al
        private string GetSelectedReportPath()
        {
            if (dgvSavedReports.SelectedRows.Count == 0)
                return null;

            DataGridViewRow selectedRow =
                dgvSavedReports.SelectedRows[0];

            if (selectedRow.Cells["FullPath"].Value == null)
                return null;

            return selectedRow.Cells["FullPath"]
                .Value.ToString();
        }

        // Open Report butonu
        private void btnOpenReport_Click(
            object sender, EventArgs e)
        {
            OpenSelectedReport();
        }

        // Tabloya çift tıklayınca aç
        private void dgvSavedReports_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedReport();
            }
        }

        // Seçilen raporu Windows ile aç
        private void OpenSelectedReport()
        {
            try
            {
                string filePath = GetSelectedReportPath();

                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show(
                        "Please select a report first.");
                    return;
                }

                if (!File.Exists(filePath))
                {
                    MessageBox.Show(
                        "The selected report file was not found.");

                    LoadSavedReports();
                    return;
                }

                Process.Start(
                    new ProcessStartInfo(filePath)
                    {
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open report: " + ex.Message);
            }
        }

        // Delete Report butonu
        private void btnDeleteReport_Click(
            object sender, EventArgs e)
        {
            try
            {
                string filePath = GetSelectedReportPath();

                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show(
                        "Please select a report to delete.");
                    return;
                }

                if (!File.Exists(filePath))
                {
                    MessageBox.Show(
                        "The selected file does not exist.");

                    LoadSavedReports();
                    return;
                }

                string fileName = Path.GetFileName(filePath);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this report?\n\n" +
                    fileName,
                    "Delete Report",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    File.Delete(filePath);

                    LoadSavedReports();

                    MessageBox.Show(
                        "Report deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting report: " + ex.Message);
            }
        }

        // Designer olayları
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void lblReportDetails_Click(
            object sender, EventArgs e)
        {
        }

        private void dgvReportDetails_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblSavedReports_Click(
            object sender, EventArgs e)
        {
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
