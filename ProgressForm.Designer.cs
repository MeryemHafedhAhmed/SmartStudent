namespace SmartStudent
{
    partial class ProgressForm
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
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlCompletedTasks = new System.Windows.Forms.Panel();
            this.lblCompletedTasksValue = new System.Windows.Forms.Label();
            this.lblCompletedTasksTitle = new System.Windows.Forms.Label();
            this.pnlCompletedSessions = new System.Windows.Forms.Panel();
            this.lblCompletedSessionsValue = new System.Windows.Forms.Label();
            this.lblCompletedSessionsTitle = new System.Windows.Forms.Label();
            this.pnlStudyHours = new System.Windows.Forms.Panel();
            this.lblStudyHoursValue = new System.Windows.Forms.Label();
            this.lblStudyHoursTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblAverageValue = new System.Windows.Forms.Label();
            this.lblAverageTitle = new System.Windows.Forms.Label();
            this.lblCoursePerformance = new System.Windows.Forms.Label();
            this.dgvCoursePerformance = new System.Windows.Forms.DataGridView();
            this.colCourseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProgress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlCompletedTasks.SuspendLayout();
            this.pnlCompletedSessions.SuspendLayout();
            this.pnlStudyHours.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoursePerformance)).BeginInit();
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
            this.lblPageTitle.Size = new System.Drawing.Size(275, 59);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "My Progress";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(51, 90);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(460, 23);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Track your academic performance and study achievements.";
            // 
            // pnlCompletedTasks
            // 
            this.pnlCompletedTasks.BackColor = System.Drawing.Color.White;
            this.pnlCompletedTasks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCompletedTasks.Controls.Add(this.lblCompletedTasksValue);
            this.pnlCompletedTasks.Controls.Add(this.lblCompletedTasksTitle);
            this.pnlCompletedTasks.Location = new System.Drawing.Point(330, 160);
            this.pnlCompletedTasks.Name = "pnlCompletedTasks";
            this.pnlCompletedTasks.Size = new System.Drawing.Size(250, 140);
            this.pnlCompletedTasks.TabIndex = 4;
            // 
            // lblCompletedTasksValue
            // 
            this.lblCompletedTasksValue.AutoSize = true;
            this.lblCompletedTasksValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCompletedTasksValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblCompletedTasksValue.Location = new System.Drawing.Point(20, 65);
            this.lblCompletedTasksValue.Name = "lblCompletedTasksValue";
            this.lblCompletedTasksValue.Size = new System.Drawing.Size(50, 59);
            this.lblCompletedTasksValue.TabIndex = 1;
            this.lblCompletedTasksValue.Text = "0";
            // 
            // lblCompletedTasksTitle
            // 
            this.lblCompletedTasksTitle.AutoSize = true;
            this.lblCompletedTasksTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCompletedTasksTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblCompletedTasksTitle.Location = new System.Drawing.Point(20, 20);
            this.lblCompletedTasksTitle.Name = "lblCompletedTasksTitle";
            this.lblCompletedTasksTitle.Size = new System.Drawing.Size(170, 28);
            this.lblCompletedTasksTitle.TabIndex = 0;
            this.lblCompletedTasksTitle.Text = "Completed Tasks";
            // 
            // pnlCompletedSessions
            // 
            this.pnlCompletedSessions.BackColor = System.Drawing.Color.White;
            this.pnlCompletedSessions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCompletedSessions.Controls.Add(this.lblCompletedSessionsValue);
            this.pnlCompletedSessions.Controls.Add(this.lblCompletedSessionsTitle);
            this.pnlCompletedSessions.Location = new System.Drawing.Point(900, 160);
            this.pnlCompletedSessions.Name = "pnlCompletedSessions";
            this.pnlCompletedSessions.Size = new System.Drawing.Size(250, 140);
            this.pnlCompletedSessions.TabIndex = 5;
            // 
            // lblCompletedSessionsValue
            // 
            this.lblCompletedSessionsValue.AutoSize = true;
            this.lblCompletedSessionsValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCompletedSessionsValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblCompletedSessionsValue.Location = new System.Drawing.Point(20, 65);
            this.lblCompletedSessionsValue.Name = "lblCompletedSessionsValue";
            this.lblCompletedSessionsValue.Size = new System.Drawing.Size(50, 59);
            this.lblCompletedSessionsValue.TabIndex = 1;
            this.lblCompletedSessionsValue.Text = "0";
            // 
            // lblCompletedSessionsTitle
            // 
            this.lblCompletedSessionsTitle.AutoSize = true;
            this.lblCompletedSessionsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCompletedSessionsTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblCompletedSessionsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblCompletedSessionsTitle.Name = "lblCompletedSessionsTitle";
            this.lblCompletedSessionsTitle.Size = new System.Drawing.Size(199, 28);
            this.lblCompletedSessionsTitle.TabIndex = 0;
            this.lblCompletedSessionsTitle.Text = "Completed Sessions";
            // 
            // pnlStudyHours
            // 
            this.pnlStudyHours.BackColor = System.Drawing.Color.White;
            this.pnlStudyHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStudyHours.Controls.Add(this.lblStudyHoursValue);
            this.pnlStudyHours.Controls.Add(this.lblStudyHoursTitle);
            this.pnlStudyHours.Location = new System.Drawing.Point(615, 160);
            this.pnlStudyHours.Name = "pnlStudyHours";
            this.pnlStudyHours.Size = new System.Drawing.Size(250, 140);
            this.pnlStudyHours.TabIndex = 6;
            this.pnlStudyHours.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // lblStudyHoursValue
            // 
            this.lblStudyHoursValue.AutoSize = true;
            this.lblStudyHoursValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStudyHoursValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStudyHoursValue.Location = new System.Drawing.Point(20, 65);
            this.lblStudyHoursValue.Name = "lblStudyHoursValue";
            this.lblStudyHoursValue.Size = new System.Drawing.Size(88, 59);
            this.lblStudyHoursValue.TabIndex = 1;
            this.lblStudyHoursValue.Text = "0 h";
            // 
            // lblStudyHoursTitle
            // 
            this.lblStudyHoursTitle.AutoSize = true;
            this.lblStudyHoursTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStudyHoursTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStudyHoursTitle.Location = new System.Drawing.Point(20, 20);
            this.lblStudyHoursTitle.Name = "lblStudyHoursTitle";
            this.lblStudyHoursTitle.Size = new System.Drawing.Size(181, 28);
            this.lblStudyHoursTitle.TabIndex = 0;
            this.lblStudyHoursTitle.Text = "Total Study Hours";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblAverageValue);
            this.panel1.Controls.Add(this.lblAverageTitle);
            this.panel1.Location = new System.Drawing.Point(45, 160);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 140);
            this.panel1.TabIndex = 7;
            // 
            // lblAverageValue
            // 
            this.lblAverageValue.AutoSize = true;
            this.lblAverageValue.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageValue.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblAverageValue.Location = new System.Drawing.Point(43, 72);
            this.lblAverageValue.Name = "lblAverageValue";
            this.lblAverageValue.Size = new System.Drawing.Size(112, 59);
            this.lblAverageValue.TabIndex = 0;
            this.lblAverageValue.Text = "0.00";
            this.lblAverageValue.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblAverageTitle
            // 
            this.lblAverageTitle.AutoSize = true;
            this.lblAverageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAverageTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblAverageTitle.Location = new System.Drawing.Point(20, 20);
            this.lblAverageTitle.Name = "lblAverageTitle";
            this.lblAverageTitle.Size = new System.Drawing.Size(152, 28);
            this.lblAverageTitle.TabIndex = 0;
            this.lblAverageTitle.Text = "Average Grade";
            // 
            // lblCoursePerformance
            // 
            this.lblCoursePerformance.AutoSize = true;
            this.lblCoursePerformance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCoursePerformance.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblCoursePerformance.Location = new System.Drawing.Point(45, 370);
            this.lblCoursePerformance.Name = "lblCoursePerformance";
            this.lblCoursePerformance.Size = new System.Drawing.Size(301, 41);
            this.lblCoursePerformance.TabIndex = 8;
            this.lblCoursePerformance.Text = "Course Performance";
            // 
            // dgvCoursePerformance
            // 
            this.dgvCoursePerformance.AllowUserToAddRows = false;
            this.dgvCoursePerformance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCoursePerformance.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCoursePerformance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCoursePerformance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCoursePerformance.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCourseName,
            this.colAssignments,
            this.colGrade,
            this.colProgress});
            this.dgvCoursePerformance.EnableHeadersVisualStyles = false;
            this.dgvCoursePerformance.Location = new System.Drawing.Point(45, 410);
            this.dgvCoursePerformance.MultiSelect = false;
            this.dgvCoursePerformance.Name = "dgvCoursePerformance";
            this.dgvCoursePerformance.ReadOnly = true;
            this.dgvCoursePerformance.RowHeadersVisible = false;
            this.dgvCoursePerformance.RowHeadersWidth = 51;
            this.dgvCoursePerformance.RowTemplate.Height = 24;
            this.dgvCoursePerformance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCoursePerformance.Size = new System.Drawing.Size(1100, 230);
            this.dgvCoursePerformance.TabIndex = 9;
            // 
            // colCourseName
            // 
            this.colCourseName.HeaderText = "Course";
            this.colCourseName.MinimumWidth = 6;
            this.colCourseName.Name = "colCourseName";
            this.colCourseName.ReadOnly = true;
            // 
            // colAssignments
            // 
            this.colAssignments.HeaderText = "Completed Tasks";
            this.colAssignments.MinimumWidth = 6;
            this.colAssignments.Name = "colAssignments";
            this.colAssignments.ReadOnly = true;
            // 
            // colGrade
            // 
            this.colGrade.HeaderText = "Average Grade";
            this.colGrade.MinimumWidth = 6;
            this.colGrade.Name = "colGrade";
            this.colGrade.ReadOnly = true;
            // 
            // colProgress
            // 
            this.colProgress.HeaderText = "Progress (%)";
            this.colProgress.MinimumWidth = 6;
            this.colProgress.Name = "colProgress";
            this.colProgress.ReadOnly = true;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(994, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(176, 29);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back to Dashboard →";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // ProgressForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvCoursePerformance);
            this.Controls.Add(this.lblCoursePerformance);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlStudyHours);
            this.Controls.Add(this.pnlCompletedSessions);
            this.Controls.Add(this.pnlCompletedTasks);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProgressForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Student - Progress";
            this.pnlCompletedTasks.ResumeLayout(false);
            this.pnlCompletedTasks.PerformLayout();
            this.pnlCompletedSessions.ResumeLayout(false);
            this.pnlCompletedSessions.PerformLayout();
            this.pnlStudyHours.ResumeLayout(false);
            this.pnlStudyHours.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoursePerformance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlCompletedSessions;
        private System.Windows.Forms.Panel pnlStudyHours;
        private System.Windows.Forms.Panel pnlCompletedTasks;
        private System.Windows.Forms.Label lblAverageValue;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblAverageTitle;
        private System.Windows.Forms.Label lblCompletedTasksValue;
        private System.Windows.Forms.Label lblCompletedTasksTitle;
        private System.Windows.Forms.Label lblStudyHoursValue;
        private System.Windows.Forms.Label lblStudyHoursTitle;
        private System.Windows.Forms.Label lblCompletedSessionsValue;
        private System.Windows.Forms.Label lblCompletedSessionsTitle;
        private System.Windows.Forms.Label lblCoursePerformance;
        private System.Windows.Forms.DataGridView dgvCoursePerformance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourseName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssignments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProgress;
        private System.Windows.Forms.Button btnBack;
    }
}