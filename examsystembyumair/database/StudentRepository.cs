// ============================================================
// FILE: Database/StudentRepository.cs
// PURPOSE: All CRUD operations for the Students table (Database Layer)
// ============================================================

using System.Collections.Generic;
using System.Data.SQLite;
using ExamResultSystem.Models;

namespace ExamResultSystem.Database
{
    /// <summary>
    /// StudentRepository — data access object for Student records.
    /// Uses parameterized queries throughout to prevent SQL injection.
    /// </summary>
    public class StudentRepository
    {
        // ── CREATE ────────────────────────────────────────────────────────────

        /// <summary>Inserts a new Student into the database.</summary>
        /// <returns>Number of rows affected (1 on success).</returns>
        public int AddStudent(Student student)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO Students (Name, RollNumber, Class, Section, DateOfBirth, Contact)
                    VALUES (@Name, @Roll, @Class, @Section, @DOB, @Contact)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    // Always use parameters — never string-concatenate user input
                    cmd.Parameters.AddWithValue("@Name",    student.Name);
                    cmd.Parameters.AddWithValue("@Roll",    student.RollNumber);
                    cmd.Parameters.AddWithValue("@Class",   student.Class);
                    cmd.Parameters.AddWithValue("@Section", student.Section);
                    cmd.Parameters.AddWithValue("@DOB",     student.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Contact", student.Contact);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── READ ──────────────────────────────────────────────────────────────

        /// <summary>Returns all students ordered by Class then RollNumber.</summary>
        public List<Student> GetAllStudents()
        {
            var list = new List<Student>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Students ORDER BY Class, RollNumber";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>Returns all students in a specific class.</summary>
        public List<Student> GetStudentsByClass(string cls)
        {
            var list = new List<Student>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Students WHERE Class = @Class ORDER BY RollNumber";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Class", cls);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(MapStudent(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>Returns a single Student by ID, or null if not found.</summary>
        public Student GetStudentByID(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Students WHERE StudentID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapStudent(reader);
                    }
                }
            }
            return null;
        }

        // ── UPDATE ────────────────────────────────────────────────────────────

        /// <summary>Updates all fields of an existing student by StudentID.</summary>
        public int UpdateStudent(Student student)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    UPDATE Students
                    SET Name=@Name, RollNumber=@Roll, Class=@Class,
                        Section=@Section, DateOfBirth=@DOB, Contact=@Contact
                    WHERE StudentID=@ID";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name",    student.Name);
                    cmd.Parameters.AddWithValue("@Roll",    student.RollNumber);
                    cmd.Parameters.AddWithValue("@Class",   student.Class);
                    cmd.Parameters.AddWithValue("@Section", student.Section);
                    cmd.Parameters.AddWithValue("@DOB",     student.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Contact", student.Contact);
                    cmd.Parameters.AddWithValue("@ID",      student.StudentID);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── DELETE ────────────────────────────────────────────────────────────

        /// <summary>Deletes a student by StudentID.</summary>
        public int DeleteStudent(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM Students WHERE StudentID = @ID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // ── PRIVATE MAPPER ────────────────────────────────────────────────────

        /// <summary>Maps a data reader row to a Student object.</summary>
        private Student MapStudent(SQLiteDataReader r)
        {
            return new Student
            {
                StudentID   = int.Parse(r["StudentID"].ToString()),
                Name        = r["Name"].ToString(),
                RollNumber  = r["RollNumber"].ToString(),
                Class       = r["Class"].ToString(),
                Section     = r["Section"].ToString(),
                DateOfBirth = r["DateOfBirth"].ToString(),
                Contact     = r["Contact"].ToString()
            };
        }
    }
}
