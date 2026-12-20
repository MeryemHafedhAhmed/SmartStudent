BEGIN TRANSACTION;
CREATE TABLE IF NOT EXISTS "Courses" (
	"CourseID"	INTEGER,
	"UserID"	INTEGER NOT NULL,
	"CourseName"	TEXT NOT NULL,
	"Instructor"	TEXT,
	"Credits"	INTEGER,
	"CreatedAt"	TEXT NOT NULL DEFAULT (date('now')),
	PRIMARY KEY("CourseID" AUTOINCREMENT),
	FOREIGN KEY("UserID") REFERENCES "Users"("UserID") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Exams" (
	"ExamID"	INTEGER,
	"CourseID"	INTEGER NOT NULL,
	"ExamName"	TEXT NOT NULL,
	"ExamDate"	TEXT CHECK("ExamDate" IS NULL OR "ExamDate" GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
	"ExamType"	TEXT NOT NULL CHECK("ExamType" IN ('Midterm', 'Final', 'Quiz')),
	"MaxScore"	REAL NOT NULL DEFAULT 100,
	PRIMARY KEY("ExamID" AUTOINCREMENT),
	FOREIGN KEY("CourseID") REFERENCES "Courses"("CourseID") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Grades" (
	"GradeID"	INTEGER,
	"ExamID"	INTEGER NOT NULL,
	"Score"	REAL NOT NULL CHECK("Score" >= 0 AND "Score" <= 100),
	"CreatedAt"	TEXT NOT NULL DEFAULT (date('now')),
	PRIMARY KEY("GradeID" AUTOINCREMENT),
	FOREIGN KEY("ExamID") REFERENCES "Exams"("ExamID") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "StudySessions" (
	"SessionID"	INTEGER,
	"CourseID"	INTEGER NOT NULL,
	"StudyDate"	TEXT NOT NULL CHECK("StudyDate" GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
	"DurationMinutes"	INTEGER NOT NULL CHECK("DurationMinutes" > 0),
	"Notes"	TEXT,
	PRIMARY KEY("SessionID" AUTOINCREMENT),
	FOREIGN KEY("CourseID") REFERENCES "Courses"("CourseID") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Tasks" (
	"TaskID"	INTEGER,
	"CourseID"	INTEGER NOT NULL,
	"Title"	TEXT NOT NULL,
	"Description"	TEXT,
	"DueDate"	TEXT CHECK("DueDate" IS NULL OR "DueDate" GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
	"Priority"	TEXT NOT NULL CHECK("Priority" IN ('Low', 'Medium', 'High')),
	"Status"	TEXT NOT NULL DEFAULT 'Pending' CHECK("Status" IN ('Pending', 'In Progress', 'Completed')),
	"CreatedAt"	TEXT NOT NULL DEFAULT (date('now')),
	PRIMARY KEY("TaskID" AUTOINCREMENT),
	FOREIGN KEY("CourseID") REFERENCES "Courses"("CourseID") ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS "Users" (
	"UserID"	INTEGER,
	"FullName"	TEXT NOT NULL,
	"Email"	TEXT NOT NULL UNIQUE,
	"Username"	TEXT NOT NULL UNIQUE,
	"PasswordHash"	TEXT NOT NULL,
	"CreatedAt"	TEXT NOT NULL DEFAULT (date('now')),
	PRIMARY KEY("UserID" AUTOINCREMENT)
);
CREATE INDEX IF NOT EXISTS "idx_courses_user" ON "Courses" (
	"UserID"
);
CREATE INDEX IF NOT EXISTS "idx_exams_course" ON "Exams" (
	"CourseID"
);
CREATE INDEX IF NOT EXISTS "idx_grades_exam" ON "Grades" (
	"ExamID"
);
CREATE INDEX IF NOT EXISTS "idx_sessions_course" ON "StudySessions" (
	"CourseID"
);
CREATE INDEX IF NOT EXISTS "idx_tasks_course" ON "Tasks" (
	"CourseID"
);
COMMIT;
