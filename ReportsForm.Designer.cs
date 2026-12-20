namespace SmartStudent
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlTotalCourses = new System.Windows.Forms.Panel();
            this.lblTotalCoursesValue = new System.Windows.Forms.Label();
            this.lblTotalCoursesTitle = new System.Windows.Forms.Label();
            this.pnlTotalTasks = new System.Windows.Forms.Panel();
            this.lblTotalTasksValue = new System.Windows.Forms.Label();
            this.lblTotalTasksTitle = new System.Windows.Forms.Label();
            this.pnlStudyHours = new System.Windows.Forms.Panel();
            this.lblStudyHoursValue = new System.Windows.Forms.Label();
            this.lblStudyHoursTitle = new System.Windows.Forms.Label();
            this.pnlAverageGrade = new System.Windows.Forms.Panel();
            this.lblAverageGradeValue = new System.Windows.Forms.Label();
            this.lblAverageGradeTitle = new System.Windows.Forms.Label();
            this.lblReportDetails = new System.Windows.Forms.Label();
            this.dgvReportDetails = new System.Windows.Forms.DataGridView();
            this.colReportCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportGrade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportTasks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnGrade = new System.Windows.Forms.Button();
            this.lblSavedReports = new System.Windows.Forms.Label();
            this.dgvSavedReports = new System.Windows.Forms.DataGridView();
            this.btnOpenReport = new System.Windows.Forms.Button();
            this.btnDeleteReport = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlTotalCourses.SuspendLayout();
            this.pnlTotalTasks.SuspendLayout();
            this.pnlStudyHours.SuspendLayout();
            this.pnlAverageGrade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSavedReports)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblPageTitle.Location = new System.Drawing.Point(45, 30);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(426, 59);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Reports & Analytics";
            this.lblPageTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(48, 85);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(391, 25);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "View your academic reports and study statistics.";
            // 
            // pnlTotalCourses
            // 
            this.pnlTotalCourses.BackColor = System.Drawing.Color.White;
            this.pnlTotalCourses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalCourses.Controls.Add(this.lblTotalCoursesValue);
            this.pnlTotalCourses.Controls.Add(this.lblTotalCoursesTitle);
            this.pnlTotalCourses.Location = new System.Drawing.Point(31, 113);
            this.pnlTotalCourses.Name = "pnlTotalCourses";
            this.pnlTotalCourses.Size = new System.Drawing.Size(250, 108);
            this.pnlTotalCourses.TabIndex = 2;
            // 
            // lblTotalCoursesValue
            // 
            this.lblTotalCoursesValue.AutoSize = true;
            this.lblTotalCoursesValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalCoursesValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTotalCoursesValue.Location = new System.Drawing.Point(23, 48);
            this.lblTotalCoursesValue.Name = "lblTotalCoursesValue";
            this.lblTotalCoursesValue.Size = new System.Drawing.Size(50, 59);
            this.lblTotalCoursesValue.TabIndex = 1;
            this.lblTotalCoursesValue.Text = "0";
            // 
            // lblTotalCoursesTitle
            // 
            this.lblTotalCoursesTitle.AutoSize = true;
            this.lblTotalCoursesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalCoursesTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTotalCoursesTitle.Location = new System.Drawing.Point(18, 20);
            this.lblTotalCoursesTitle.Name = "lblTotalCoursesTitle";
            this.lblTotalCoursesTitle.Size = new System.Drawing.Size(138, 28);
            this.lblTotalCoursesTitle.TabIndex = 0;
            this.lblTotalCoursesTitle.Text = "Total Courses";
            // 
            // pnlTotalTasks
            // 
            this.pnlTotalTasks.BackColor = System.Drawing.Color.White;
            this.pnlTotalTasks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalTasks.Controls.Add(this.lblTotalTasksValue);
            this.pnlTotalTasks.Controls.Add(this.lblTotalTasksTitle);
            this.pnlTotalTasks.Location = new System.Drawing.Point(319, 113);
            this.pnlTotalTasks.Name = "pnlTotalTasks";
            this.pnlTotalTasks.Size = new System.Drawing.Size(250, 108);
            this.pnlTotalTasks.TabIndex = 3;
            // 
            // lblTotalTasksValue
            // 
            this.lblTotalTasksValue.AutoSize = true;
            this.lblTotalTasksValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalTasksValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTotalTasksValue.Location = new System.Drawing.Point(24, 48);
            this.lblTotalTasksValue.Name = "lblTotalTasksValue";
            this.lblTotalTasksValue.Size = new System.Drawing.Size(50, 59);
            this.lblTotalTasksValue.TabIndex = 1;
            this.lblTotalTasksValue.Text = "0";
            // 
            // lblTotalTasksTitle
            // 
            this.lblTotalTasksTitle.AutoSize = true;
            this.lblTotalTasksTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalTasksTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTotalTasksTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTotalTasksTitle.Name = "lblTotalTasksTitle";
            this.lblTotalTasksTitle.Size = new System.Drawing.Size(115, 28);
            this.lblTotalTasksTitle.TabIndex = 0;
            this.lblTotalTasksTitle.Text = "Total Tasks";
            // 
            // pnlStudyHours
            // 
            this.pnlStudyHours.BackColor = System.Drawing.Color.White;
            this.pnlStudyHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStudyHours.Controls.Add(this.lblStudyHoursValue);
            this.pnlStudyHours.Controls.Add(this.lblStudyHoursTitle);
            this.pnlStudyHours.Location = new System.Drawing.Point(606, 113);
            this.pnlStudyHours.Name = "pnlStudyHours";
            this.pnlStudyHours.Size = new System.Drawing.Size(250, 108);
            this.pnlStudyHours.TabIndex = 4;
            // 
            // lblStudyHoursValue
            // 
            this.lblStudyHoursValue.AutoSize = true;
            this.lblStudyHoursValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStudyHoursValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStudyHoursValue.Location = new System.Drawing.Point(15, 48);
            this.lblStudyHoursValue.Name = "lblStudyHoursValue";
            this.lblStudyHoursValue.Size = new System.Drawing.Size(88, 59);
            this.lblStudyHoursValue.TabIndex = 6;
            this.lblStudyHoursValue.Text = "0 h";
            this.lblStudyHoursValue.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblStudyHoursTitle
            // 
            this.lblStudyHoursTitle.AutoSize = true;
            this.lblStudyHoursTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStudyHoursTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStudyHoursTitle.Location = new System.Drawing.Point(20, 20);
            this.lblStudyHoursTitle.Name = "lblStudyHoursTitle";
            this.lblStudyHoursTitle.Size = new System.Drawing.Size(181, 28);
            this.lblStudyHoursTitle.TabIndex = 6;
            this.lblStudyHoursTitle.Text = "Total Study Hours";
            // 
            // pnlAverageGrade
            // 
            this.pnlAverageGrade.BackColor = System.Drawing.Color.White;
            this.pnlAverageGrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAverageGrade.Controls.Add(this.lblAverageGradeValue);
            this.pnlAverageGrade.Controls.Add(this.lblAverageGradeTitle);
            this.pnlAverageGrade.Location = new System.Drawing.Point(891, 113);
            this.pnlAverageGrade.Name = "pnlAverageGrade";
            this.pnlAverageGrade.Size = new System.Drawing.Size(250, 108);
            this.pnlAverageGrade.TabIndex = 5;
            // 
            // lblAverageGradeValue
            // 
            this.lblAverageGradeValue.AutoSize = true;
            this.lblAverageGradeValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageGradeValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblAverageGradeValue.Location = new System.Drawing.Point(15, 48);
            this.lblAverageGradeValue.Name = "lblAverageGradeValue";
            this.lblAverageGradeValue.Size = new System.Drawing.Size(112, 59);
            this.lblAverageGradeValue.TabIndex = 1;
            this.lblAverageGradeValue.Text = "0.00";
            // 
            // lblAverageGradeTitle
            // 
            this.lblAverageGradeTitle.AutoSize = true;
            this.lblAverageGradeTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageGradeTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblAverageGradeTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAverageGradeTitle.Name = "lblAverageGradeTitle";
            this.lblAverageGradeTitle.Size = new System.Drawing.Size(152, 28);
            this.lblAverageGradeTitle.TabIndex = 0;
            this.lblAverageGradeTitle.Text = "Average Grade";
            // 
            // lblReportDetails
            // 
            this.lblReportDetails.AutoSize = true;
            this.lblReportDetails.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblReportDetails.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblReportDetails.Location = new System.Drawing.Point(24, 235);
            this.lblReportDetails.Name = "lblReportDetails";
            this.lblReportDetails.Size = new System.Drawing.Size(324, 41);
            this.lblReportDetails.TabIndex = 6;
            this.lblReportDetails.Text = "Course Report Details";
            this.lblReportDetails.Click += new System.EventHandler(this.lblReportDetails_Click);
            // 
            // dgvReportDetails
            // 
            this.dgvReportDetails.AllowUserToAddRows = false;
            this.dgvReportDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReportDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReportDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReportCourse,
            this.colReportGrade,
            this.colReportTasks,
            this.colReportHours});
            this.dgvReportDetails.EnableHeadersVisualStyles = false;
            this.dgvReportDetails.Location = new System.Drawing.Point(31, 279);
            this.dgvReportDetails.MultiSelect = false;
            this.dgvReportDetails.Name = "dgvReportDetails";
            this.dgvReportDetails.ReadOnly = true;
            this.dgvReportDetails.RowHeadersVisible = false;
            this.dgvReportDetails.RowHeadersWidth = 51;
            this.dgvReportDetails.RowTemplate.Height = 24;
            this.dgvReportDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportDetails.Size = new System.Drawing.Size(1089, 124);
            this.dgvReportDetails.TabIndex = 7;
            this.dgvReportDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReportDetails_CellContentClick);
            // 
            // colReportCourse
            // 
            this.colReportCourse.HeaderText = "Course";
            this.colReportCourse.MinimumWidth = 6;
            this.colReportCourse.Name = "colReportCourse";
            this.colReportCourse.ReadOnly = true;
            // 
            // colReportGrade
            // 
            this.colReportGrade.HeaderText = "Average Grade";
            this.colReportGrade.MinimumWidth = 6;
            this.colReportGrade.Name = "colReportGrade";
            this.colReportGrade.ReadOnly = true;
            // 
            // colReportTasks
            // 
            this.colReportTasks.HeaderText = "Completed Tasks";
            this.colReportTasks.MinimumWidth = 6;
            this.colReportTasks.Name = "colReportTasks";
            this.colReportTasks.ReadOnly = true;
            // 
            // colReportHours
            // 
            this.colReportHours.HeaderText = "Study Hours";
            this.colReportHours.MinimumWidth = 6;
            this.colReportHours.Name = "colReportHours";
            this.colReportHours.ReadOnly = true;
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnExportPDF.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExportPDF.ForeColor = System.Drawing.Color.White;
            this.btnExportPDF.Location = new System.Drawing.Point(774, 601);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(170, 40);
            this.btnExportPDF.TabIndex = 8;
            this.btnExportPDF.Text = "Export PDF";
            this.btnExportPDF.UseVisualStyleBackColor = false;
            this.btnExportPDF.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(950, 600);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(170, 40);
            this.btnExportExcel.TabIndex = 9;
            this.btnExportExcel.Text = "Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnGrade
            // 
            this.btnGrade.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnGrade.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGrade.ForeColor = System.Drawing.Color.White;
            this.btnGrade.Location = new System.Drawing.Point(618, 601);
            this.btnGrade.Name = "btnGrade";
            this.btnGrade.Size = new System.Drawing.Size(150, 40);
            this.btnGrade.TabIndex = 10;
            this.btnGrade.Text = "Add Grade";
            this.btnGrade.UseVisualStyleBackColor = false;
            this.btnGrade.Click += new System.EventHandler(this.btnGrade_Click);
            // 
            // lblSavedReports
            // 
            this.lblSavedReports.AutoSize = true;
            this.lblSavedReports.BackColor = System.Drawing.Color.Transparent;
            this.lblSavedReports.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSavedReports.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblSavedReports.Location = new System.Drawing.Point(24, 406);
            this.lblSavedReports.Name = "lblSavedReports";
            this.lblSavedReports.Size = new System.Drawing.Size(220, 41);
            this.lblSavedReports.TabIndex = 11;
            this.lblSavedReports.Text = "Saved Reports";
            this.lblSavedReports.Click += new System.EventHandler(this.lblSavedReports_Click);
            // 
            // dgvSavedReports
            // 
            this.dgvSavedReports.AllowUserToAddRows = false;
            this.dgvSavedReports.AllowUserToDeleteRows = false;
            this.dgvSavedReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSavedReports.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSavedReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSavedReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSavedReports.Location = new System.Drawing.Point(31, 450);
            this.dgvSavedReports.MultiSelect = false;
            this.dgvSavedReports.Name = "dgvSavedReports";
            this.dgvSavedReports.ReadOnly = true;
            this.dgvSavedReports.RowHeadersWidth = 51;
            this.dgvSavedReports.RowTemplate.Height = 24;
            this.dgvSavedReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSavedReports.Size = new System.Drawing.Size(1089, 123);
            this.dgvSavedReports.TabIndex = 12;
            // 
            // btnOpenReport
            // 
            this.btnOpenReport.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnOpenReport.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOpenReport.ForeColor = System.Drawing.Color.White;
            this.btnOpenReport.Location = new System.Drawing.Point(305, 601);
            this.btnOpenReport.Name = "btnOpenReport";
            this.btnOpenReport.Size = new System.Drawing.Size(150, 40);
            this.btnOpenReport.TabIndex = 13;
            this.btnOpenReport.Text = "Open Report";
            this.btnOpenReport.UseVisualStyleBackColor = false;
            this.btnOpenReport.Click += new System.EventHandler(this.btnOpenReport_Click);
            // 
            // btnDeleteReport
            // 
            this.btnDeleteReport.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnDeleteReport.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDeleteReport.ForeColor = System.Drawing.Color.White;
            this.btnDeleteReport.Location = new System.Drawing.Point(462, 601);
            this.btnDeleteReport.Name = "btnDeleteReport";
            this.btnDeleteReport.Size = new System.Drawing.Size(150, 40);
            this.btnDeleteReport.TabIndex = 14;
            this.btnDeleteReport.Text = "Delete Report";
            this.btnDeleteReport.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(994, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(176, 29);
            this.btnBack.TabIndex = 15;
            this.btnBack.Text = "Back to Dashboard →";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnDeleteReport);
            this.Controls.Add(this.btnOpenReport);
            this.Controls.Add(this.dgvSavedReports);
            this.Controls.Add(this.lblSavedReports);
            this.Controls.Add(this.btnGrade);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnExportPDF);
            this.Controls.Add(this.dgvReportDetails);
            this.Controls.Add(this.lblReportDetails);
            this.Controls.Add(this.pnlAverageGrade);
            this.Controls.Add(this.pnlStudyHours);
            this.Controls.Add(this.pnlTotalTasks);
            this.Controls.Add(this.pnlTotalCourses);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Student - Reports";
            this.pnlTotalCourses.ResumeLayout(false);
            this.pnlTotalCourses.PerformLayout();
            this.pnlTotalTasks.ResumeLayout(false);
            this.pnlTotalTasks.PerformLayout();
            this.pnlStudyHours.ResumeLayout(false);
            this.pnlStudyHours.PerformLayout();
            this.pnlAverageGrade.ResumeLayout(false);
            this.pnlAverageGrade.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSavedReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlTotalCourses;
        private System.Windows.Forms.Panel pnlTotalTasks;
        private System.Windows.Forms.Panel pnlStudyHours;
        private System.Windows.Forms.Panel pnlAverageGrade;
        private System.Windows.Forms.Label lblTotalCoursesValue;
        private System.Windows.Forms.Label lblTotalCoursesTitle;
        private System.Windows.Forms.Label lblTotalTasksValue;
        private System.Windows.Forms.Label lblTotalTasksTitle;
        private System.Windows.Forms.Label lblStudyHoursTitle;
        private System.Windows.Forms.Label lblStudyHoursValue;
        private System.Windows.Forms.Label lblAverageGradeTitle;
        private System.Windows.Forms.Label lblAverageGradeValue;
        private System.Windows.Forms.Label lblReportDetails;
        private System.Windows.Forms.DataGridView dgvReportDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportGrade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportTasks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportHours;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnGrade;
        private System.Windows.Forms.Label lblSavedReports;
        private System.Windows.Forms.DataGridView dgvSavedReports;
        private System.Windows.Forms.Button btnOpenReport;
        private System.Windows.Forms.Button btnDeleteReport;
        private System.Windows.Forms.Button btnBack;
    }
}