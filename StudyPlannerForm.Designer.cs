namespace SmartStudent
{
    partial class StudyPlannerForm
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
            this.pnlStudySession = new System.Windows.Forms.Panel();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.dtpStudyDate = new System.Windows.Forms.DateTimePicker();
            this.lblStudyDate = new System.Windows.Forms.Label();
            this.cmbSubject = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblSessionTitle = new System.Windows.Forms.Label();
            this.lblAllSessions = new System.Windows.Forms.Label();
            this.dgvStudySessions = new System.Windows.Forms.DataGridView();
            this.colSessionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUpdateSession = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlStudySession.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudySessions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPageTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblPageTitle.Location = new System.Drawing.Point(35, 30);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(306, 59);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Study Planner";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(45, 85);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(444, 25);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "\tPlan your study sessions and manage your study time.";
            // 
            // pnlStudySession
            // 
            this.pnlStudySession.BackColor = System.Drawing.Color.White;
            this.pnlStudySession.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStudySession.Controls.Add(this.btnAddSession);
            this.pnlStudySession.Controls.Add(this.txtNotes);
            this.pnlStudySession.Controls.Add(this.lblNotes);
            this.pnlStudySession.Controls.Add(this.dtpEndTime);
            this.pnlStudySession.Controls.Add(this.lblEndTime);
            this.pnlStudySession.Controls.Add(this.dtpStartTime);
            this.pnlStudySession.Controls.Add(this.lblStartTime);
            this.pnlStudySession.Controls.Add(this.dtpStudyDate);
            this.pnlStudySession.Controls.Add(this.lblStudyDate);
            this.pnlStudySession.Controls.Add(this.cmbSubject);
            this.pnlStudySession.Controls.Add(this.lblSubject);
            this.pnlStudySession.Controls.Add(this.lblSessionTitle);
            this.pnlStudySession.Location = new System.Drawing.Point(45, 140);
            this.pnlStudySession.Name = "pnlStudySession";
            this.pnlStudySession.Size = new System.Drawing.Size(520, 410);
            this.pnlStudySession.TabIndex = 2;
            // 
            // btnAddSession
            // 
            this.btnAddSession.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnAddSession.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAddSession.ForeColor = System.Drawing.Color.White;
            this.btnAddSession.Location = new System.Drawing.Point(20, 313);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(180, 40);
            this.btnAddSession.TabIndex = 11;
            this.btnAddSession.Text = "Add Session";
            this.btnAddSession.UseVisualStyleBackColor = false;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(20, 215);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(460, 60);
            this.txtNotes.TabIndex = 10;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNotes.Location = new System.Drawing.Point(20, 190);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(56, 23);
            this.lblNotes.TabIndex = 9;
            this.lblNotes.Text = "Notes";
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEndTime.Location = new System.Drawing.Point(220, 150);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.ShowUpDown = true;
            this.dtpEndTime.Size = new System.Drawing.Size(180, 22);
            this.dtpEndTime.TabIndex = 8;
            // 
            // lblEndTime
            // 
            this.lblEndTime.AutoSize = true;
            this.lblEndTime.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEndTime.Location = new System.Drawing.Point(220, 125);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(85, 23);
            this.lblEndTime.TabIndex = 7;
            this.lblEndTime.Text = "End Time";
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStartTime.Location = new System.Drawing.Point(20, 150);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.ShowUpDown = true;
            this.dtpStartTime.Size = new System.Drawing.Size(180, 22);
            this.dtpStartTime.TabIndex = 6;
            // 
            // lblStartTime
            // 
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStartTime.Location = new System.Drawing.Point(20, 125);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(95, 23);
            this.lblStartTime.TabIndex = 5;
            this.lblStartTime.Text = "Start Time";
            // 
            // dtpStudyDate
            // 
            this.dtpStudyDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStudyDate.Location = new System.Drawing.Point(270, 85);
            this.dtpStudyDate.Name = "dtpStudyDate";
            this.dtpStudyDate.Size = new System.Drawing.Size(210, 22);
            this.dtpStudyDate.TabIndex = 4;
            // 
            // lblStudyDate
            // 
            this.lblStudyDate.AutoSize = true;
            this.lblStudyDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStudyDate.Location = new System.Drawing.Point(270, 60);
            this.lblStudyDate.Name = "lblStudyDate";
            this.lblStudyDate.Size = new System.Drawing.Size(48, 23);
            this.lblStudyDate.TabIndex = 3;
            this.lblStudyDate.Text = "Date";
            // 
            // cmbSubject
            // 
            this.cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.FormattingEnabled = true;
            this.cmbSubject.Location = new System.Drawing.Point(20, 85);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Size = new System.Drawing.Size(220, 24);
            this.cmbSubject.TabIndex = 2;
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSubject.Location = new System.Drawing.Point(20, 60);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(70, 23);
            this.lblSubject.TabIndex = 1;
            this.lblSubject.Text = "Subject";
            // 
            // lblSessionTitle
            // 
            this.lblSessionTitle.AutoSize = true;
            this.lblSessionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSessionTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSessionTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblSessionTitle.Location = new System.Drawing.Point(20, 15);
            this.lblSessionTitle.Name = "lblSessionTitle";
            this.lblSessionTitle.Size = new System.Drawing.Size(259, 38);
            this.lblSessionTitle.TabIndex = 0;
            this.lblSessionTitle.Text = "Add Study Session";
            // 
            // lblAllSessions
            // 
            this.lblAllSessions.AutoSize = true;
            this.lblAllSessions.BackColor = System.Drawing.Color.Transparent;
            this.lblAllSessions.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAllSessions.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblAllSessions.Location = new System.Drawing.Point(620, 150);
            this.lblAllSessions.Name = "lblAllSessions";
            this.lblAllSessions.Size = new System.Drawing.Size(271, 41);
            this.lblAllSessions.TabIndex = 3;
            this.lblAllSessions.Text = "All Study Sessions";
            // 
            // dgvStudySessions
            // 
            this.dgvStudySessions.AllowUserToAddRows = false;
            this.dgvStudySessions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudySessions.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStudySessions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStudySessions.ColumnHeadersHeight = 51;
            this.dgvStudySessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStudySessions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSessionID,
            this.colSubject,
            this.colDate,
            this.colStartTime,
            this.colEndTime,
            this.colDuration});
            this.dgvStudySessions.EnableHeadersVisualStyles = false;
            this.dgvStudySessions.Location = new System.Drawing.Point(620, 194);
            this.dgvStudySessions.MultiSelect = false;
            this.dgvStudySessions.Name = "dgvStudySessions";
            this.dgvStudySessions.ReadOnly = true;
            this.dgvStudySessions.RowHeadersVisible = false;
            this.dgvStudySessions.RowHeadersWidth = 51;
            this.dgvStudySessions.RowTemplate.Height = 24;
            this.dgvStudySessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudySessions.Size = new System.Drawing.Size(550, 320);
            this.dgvStudySessions.TabIndex = 4;
            // 
            // colSessionID
            // 
            this.colSessionID.HeaderText = "Session ID";
            this.colSessionID.MinimumWidth = 6;
            this.colSessionID.Name = "colSessionID";
            this.colSessionID.ReadOnly = true;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "Subject";
            this.colSubject.MinimumWidth = 6;
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Date";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colStartTime
            // 
            this.colStartTime.HeaderText = "Start Time";
            this.colStartTime.MinimumWidth = 6;
            this.colStartTime.Name = "colStartTime";
            this.colStartTime.ReadOnly = true;
            // 
            // colEndTime
            // 
            this.colEndTime.HeaderText = "End Time";
            this.colEndTime.MinimumWidth = 6;
            this.colEndTime.Name = "colEndTime";
            this.colEndTime.ReadOnly = true;
            // 
            // colDuration
            // 
            this.colDuration.HeaderText = "Duration";
            this.colDuration.MinimumWidth = 6;
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
            // 
            // btnUpdateSession
            // 
            this.btnUpdateSession.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUpdateSession.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUpdateSession.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSession.Location = new System.Drawing.Point(721, 546);
            this.btnUpdateSession.Name = "btnUpdateSession";
            this.btnUpdateSession.Size = new System.Drawing.Size(160, 40);
            this.btnUpdateSession.TabIndex = 5;
            this.btnUpdateSession.Text = "Update Session";
            this.btnUpdateSession.UseVisualStyleBackColor = false;
            // 
            // btnDeleteSession
            // 
            this.btnDeleteSession.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnDeleteSession.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDeleteSession.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSession.Location = new System.Drawing.Point(981, 546);
            this.btnDeleteSession.Name = "btnDeleteSession";
            this.btnDeleteSession.Size = new System.Drawing.Size(160, 40);
            this.btnDeleteSession.TabIndex = 6;
            this.btnDeleteSession.Text = "Delete Session";
            this.btnDeleteSession.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(994, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(176, 29);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Back to Dashboard →";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // StudyPlannerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnDeleteSession);
            this.Controls.Add(this.btnUpdateSession);
            this.Controls.Add(this.dgvStudySessions);
            this.Controls.Add(this.lblAllSessions);
            this.Controls.Add(this.pnlStudySession);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblPageTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StudyPlannerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Student - Study Planner";
            this.pnlStudySession.ResumeLayout(false);
            this.pnlStudySession.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudySessions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlStudySession;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblSessionTitle;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.DateTimePicker dtpStudyDate;
        private System.Windows.Forms.Label lblStudyDate;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Label lblAllSessions;
        private System.Windows.Forms.DataGridView dgvStudySessions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSessionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.Button btnUpdateSession;
        private System.Windows.Forms.Button btnDeleteSession;
        private System.Windows.Forms.Button btnBack;
    }
}