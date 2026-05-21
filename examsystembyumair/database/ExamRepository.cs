// ============================================================
// FILE: Database/ExamRepository.cs
// PURPOSE: All CRUD operations for the Exams table (Database Layer)
// ============================================================

using System.Collections.Generic;
using System.Data.SQLite;
using ExamResultSystem.Models;

namespace ExamResultSystem.Database
{
    /// <summary>
    /// ExamRepository — data access object for Exam records.
    /// </summary>
    public class ExamRepository
    {
        // ── CREATE ────────────────────────────────────────────────────────────

        /// <summary>Inserts a new Exam into the database.</summary>
        public int AddExam(Exam exam)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO Exams (ExamName, ExamDate, Class, Session)
                    VALUES (@Name, @Date, @Class, @Session)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name",    exam.ExamName);
                    cmd.Parameters.AddWithValue("@Date",    exam.ExamDate);
                    cmd.Parameters.AddWithValue("@Class",   exam.Class);
                    cmd.Parameters.AddWithValue("@Session", exam.Session);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── READ ──────────────────────────────────────────────────────────────

        /// <summary>Returns all exams ordered by ExamDate descending (newest first).</summary>
        public List<Exam> GetAllExams()
        {
            var list = new List<Exam>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Exams ORDER BY ExamDate DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapExam(reader));
                }
            }
            return list;
        }

        /// <summary>Returns exams filtered by class.</summary>
        public List<Exam> GetExamsByClass(string cls)
        {
            var list = new List<Exam>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Exams WHERE Class=@Class ORDER BY ExamDate DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Class", cls);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapExam(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>Returns a single Exam by ID, or null if not found.</summary>
        public Exam GetExamByID(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Exams WHERE ExamID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapExam(reader);
                    }
                }
            }
            return null;
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        public int UpdateExam(Exam exam)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    UPDATE Exams
                    SET ExamName=@Name, ExamDate=@Date, Class=@Class, Session=@Session
                    WHERE ExamID=@ID";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name",    exam.ExamName);
                    cmd.Parameters.AddWithValue("@Date",    exam.ExamDate);
                    cmd.Parameters.AddWithValue("@Class",   exam.Class);
                    cmd.Parameters.AddWithValue("@Session", exam.Session);
                    cmd.Parameters.AddWithValue("@ID",      exam.ExamID);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        public int DeleteExam(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM Exams WHERE ExamID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── PRIVATE MAPPER ────────────────────────────────────────────────────

        private Exam MapExam(SQLiteDataReader r)
        {
            return new Exam
            {
                ExamID   = int.Parse(r["ExamID"].ToString()),
                ExamName = r["ExamName"].ToString(),
                ExamDate = r["ExamDate"].ToString(),
                Class    = r["Class"].ToString(),
                Session  = r["Session"].ToString()
            };
        }
    }
}
