// ============================================================
// FILE: Database/SubjectRepository.cs
// PURPOSE: All CRUD operations for the Subjects table (Database Layer)
// ============================================================

using System.Collections.Generic;
using System.Data.SQLite;
using ExamResultSystem.Models;

namespace ExamResultSystem.Database
{
    /// <summary>
    /// SubjectRepository — data access object for Subject records.
    /// </summary>
    public class SubjectRepository
    {
        // ── CREATE ────────────────────────────────────────────────────────────

        /// <summary>Inserts a new Subject into the database.</summary>
        public int AddSubject(Subject subject)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO Subjects (SubjectName, SubjectCode, MaxMarks, PassingMarks)
                    VALUES (@Name, @Code, @Max, @Pass)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", subject.SubjectName);
                    cmd.Parameters.AddWithValue("@Code", subject.SubjectCode);
                    cmd.Parameters.AddWithValue("@Max",  subject.MaxMarks);
                    cmd.Parameters.AddWithValue("@Pass", subject.PassingMarks);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── READ ──────────────────────────────────────────────────────────────

        /// <summary>Returns all subjects ordered by SubjectName.</summary>
        public List<Subject> GetAllSubjects()
        {
            var list = new List<Subject>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Subjects ORDER BY SubjectName";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(MapSubject(reader));
                }
            }
            return list;
        }

        /// <summary>Returns a single Subject by ID, or null if not found.</summary>
        public Subject GetSubjectByID(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Subjects WHERE SubjectID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapSubject(reader);
                    }
                }
            }
            return null;
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        /// <summary>Updates an existing subject record.</summary>
        public int UpdateSubject(Subject subject)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    UPDATE Subjects
                    SET SubjectName=@Name, SubjectCode=@Code,
                        MaxMarks=@Max, PassingMarks=@Pass
                    WHERE SubjectID=@ID";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", subject.SubjectName);
                    cmd.Parameters.AddWithValue("@Code", subject.SubjectCode);
                    cmd.Parameters.AddWithValue("@Max",  subject.MaxMarks);
                    cmd.Parameters.AddWithValue("@Pass", subject.PassingMarks);
                    cmd.Parameters.AddWithValue("@ID",   subject.SubjectID);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        /// <summary>Deletes a subject by SubjectID.</summary>
        public int DeleteSubject(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM Subjects WHERE SubjectID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── PRIVATE MAPPER ────────────────────────────────────────────────────

        private Subject MapSubject(SQLiteDataReader r)
        {
            return new Subject
            {
                SubjectID    = int.Parse(r["SubjectID"].ToString()),
                SubjectName  = r["SubjectName"].ToString(),
                SubjectCode  = r["SubjectCode"].ToString(),
                MaxMarks     = int.Parse(r["MaxMarks"].ToString()),
                PassingMarks = int.Parse(r["PassingMarks"].ToString())
            };
        }
    }
}
