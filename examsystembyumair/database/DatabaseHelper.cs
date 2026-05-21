// ============================================================
// FILE: Database/DatabaseHelper.cs
// PURPOSE: Manages SQLite connection and table creation (Database Layer)
// ============================================================

using System;
using System.Data.SQLite;
using System.IO;

namespace ExamResultSystem.Database
{
    /// <summary>
    /// DatabaseHelper — singleton-style helper for SQLite.
    /// Responsibilities:
    ///   1. Locate / create the .db file
    ///   2. Provide a shared connection string
    ///   3. Create all tables on first run (schema migration)
    /// </summary>
    public static class DatabaseHelper
    {
        // Database file stored alongside the executable
        private static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ExamResultSystem.db");

        // Connection string used by all Repository classes
        public static string ConnectionString =>
            $"Data Source={DbPath};Version=3;";

        /// <summary>
        /// Call once at application startup.
        /// Creates the DB file (if missing) and runs CREATE TABLE IF NOT EXISTS.
        /// </summary>
        public static void InitializeDatabase()
        {
            // SQLiteConnection.CreateFile creates an empty file if it doesn't exist
            if (!File.Exists(DbPath))
                SQLiteConnection.CreateFile(DbPath);

            using (SQLiteConnection conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                CreateTables(conn);
            }
        }

        /// <summary>
        /// Creates all four tables using IF NOT EXISTS — safe to call repeatedly.
        /// </summary>
        private static void CreateTables(SQLiteConnection conn)
        {
            string sql = @"
                -- Students table
                CREATE TABLE IF NOT EXISTS Students (
                    StudentID   INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name        TEXT    NOT NULL,
                    RollNumber  TEXT    NOT NULL UNIQUE,
                    Class       TEXT    NOT NULL,
                    Section     TEXT    NOT NULL,
                    DateOfBirth TEXT,
                    Contact     TEXT
                );

                -- Subjects table
                CREATE TABLE IF NOT EXISTS Subjects (
                    SubjectID    INTEGER PRIMARY KEY AUTOINCREMENT,
                    SubjectName  TEXT    NOT NULL,
                    SubjectCode  TEXT    NOT NULL UNIQUE,
                    MaxMarks     INTEGER NOT NULL DEFAULT 100,
                    PassingMarks INTEGER NOT NULL DEFAULT 40
                );

                -- Exams table
                CREATE TABLE IF NOT EXISTS Exams (
                    ExamID   INTEGER PRIMARY KEY AUTOINCREMENT,
                    ExamName TEXT    NOT NULL,
                    ExamDate TEXT    NOT NULL,
                    Class    TEXT    NOT NULL,
                    Session  TEXT    NOT NULL
                );

                -- Results table — composite unique prevents duplicate entries
                CREATE TABLE IF NOT EXISTS Results (
                    ResultID      INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentID     INTEGER NOT NULL,
                    ExamID        INTEGER NOT NULL,
                    SubjectID     INTEGER NOT NULL,
                    ObtainedMarks REAL    NOT NULL DEFAULT 0,
                    FOREIGN KEY (StudentID)  REFERENCES Students(StudentID),
                    FOREIGN KEY (ExamID)     REFERENCES Exams(ExamID),
                    FOREIGN KEY (SubjectID)  REFERENCES Subjects(SubjectID),
                    UNIQUE (StudentID, ExamID, SubjectID)
                );
            ";

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Helper: open and return a new SQLiteConnection (caller must dispose).
        /// </summary>
        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
