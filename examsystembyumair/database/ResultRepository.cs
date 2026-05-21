// ============================================================
// FILE: Database/ResultRepository.cs
// PURPOSE: CRUD + reporting queries for the Results table (Database Layer)
// ============================================================

using System.Collections.Generic;
using System.Data.SQLite;
using ExamResultSystem.Models;

namespace ExamResultSystem.Database
{
    /// <summary>
    /// ResultRepository — handles result entry and retrieval.
    /// Uses JOINs to return enriched Result objects with student/subject names.
    /// </summary>
    public class ResultRepository
    {
        // ── CREATE / UPSERT ───────────────────────────────────────────────────

        /// <summary>
        /// Inserts a result, or updates marks if the same (Student, Exam, Subject)
        /// combination already exists (INSERT OR REPLACE).
        /// </summary>
        public int SaveResult(Result result)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                // INSERT OR REPLACE relies on the UNIQUE constraint in the schema
                string sql = @"
                    INSERT OR REPLACE INTO Results
                        (StudentID, ExamID, SubjectID, ObtainedMarks)
                    VALUES (@StudentID, @ExamID, @SubjectID, @Marks)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", result.StudentID);
                    cmd.Parameters.AddWithValue("@ExamID",    result.ExamID);
                    cmd.Parameters.AddWithValue("@SubjectID", result.SubjectID);
                    cmd.Parameters.AddWithValue("@Marks",     result.ObtainedMarks);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── READ ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Returns all results for a given exam, enriched with student and subject info.
        /// Used for the class-level result view.
        /// </summary>
        public List<Result> GetResultsByExam(int examID)
        {
            var list = new List<Result>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT
                        r.ResultID, r.StudentID, r.ExamID, r.SubjectID, r.ObtainedMarks,
                        s.Name AS StudentName, s.RollNumber,
                        sub.SubjectName, sub.MaxMarks, sub.PassingMarks,
                        e.ExamName
                    FROM Results r
                    JOIN Students s   ON s.StudentID   = r.StudentID
                    JOIN Subjects sub ON sub.SubjectID  = r.SubjectID
                    JOIN Exams    e   ON e.ExamID       = r.ExamID
                    WHERE r.ExamID = @ExamID
                    ORDER BY s.RollNumber, sub.SubjectName";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ExamID", examID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapResult(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Returns all results for a specific student across all exams.
        /// Useful for a student's full result history.
        /// </summary>
        public List<Result> GetResultsByStudent(int studentID)
        {
            var list = new List<Result>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT
                        r.ResultID, r.StudentID, r.ExamID, r.SubjectID, r.ObtainedMarks,
                        s.Name AS StudentName, s.RollNumber,
                        sub.SubjectName, sub.MaxMarks, sub.PassingMarks,
                        e.ExamName
                    FROM Results r
                    JOIN Students s   ON s.StudentID   = r.StudentID
                    JOIN Subjects sub ON sub.SubjectID  = r.SubjectID
                    JOIN Exams    e   ON e.ExamID       = r.ExamID
                    WHERE r.StudentID = @StudentID
                    ORDER BY e.ExamDate, sub.SubjectName";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapResult(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Returns existing marks for (StudentID, ExamID, SubjectID) or -1 if not found.
        /// Used to pre-fill marks when editing results.
        /// </summary>
        public double GetMarks(int studentID, int examID, int subjectID)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT ObtainedMarks FROM Results
                    WHERE StudentID=@SID AND ExamID=@EID AND SubjectID=@SubID";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SID",   studentID);
                    cmd.Parameters.AddWithValue("@EID",   examID);
                    cmd.Parameters.AddWithValue("@SubID", subjectID);

                    var val = cmd.ExecuteScalar();
                    return val != null ? double.Parse(val.ToString()) : -1;
                }
            }
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        /// <summary>Deletes all results associated with a specific exam.</summary>
        public int DeleteResultsByExam(int examID)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM Results WHERE ExamID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", examID);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── PRIVATE MAPPER ────────────────────────────────────────────────────

        private Result MapResult(SQLiteDataReader r)
        {
            return new Result
            {
                ResultID      = int.Parse(r["ResultID"].ToString()),
                StudentID     = int.Parse(r["StudentID"].ToString()),
                ExamID        = int.Parse(r["ExamID"].ToString()),
                SubjectID     = int.Parse(r["SubjectID"].ToString()),
                ObtainedMarks = double.Parse(r["ObtainedMarks"].ToString()),
                MaxMarks      = int.Parse(r["MaxMarks"].ToString()),
                PassingMarks  = int.Parse(r["PassingMarks"].ToString()),
                StudentName   = r["StudentName"].ToString(),
                RollNumber    = r["RollNumber"].ToString(),
                SubjectName   = r["SubjectName"].ToString(),
                ExamName      = r["ExamName"].ToString()
            };
        }
    }
}
