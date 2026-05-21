// ============================================================
// FILE: Models/Student.cs
// PURPOSE: Represents the Student entity (Model Layer)
// ============================================================

namespace ExamResultSystem.Models
{
    /// <summary>
    /// Student model class — holds all data fields for a student record.
    /// This is the Model layer; it has NO database or UI logic.
    /// </summary>
    public class Student
    {
        // Auto-incremented primary key from the database
        public int StudentID { get; set; }

        // Full name of the student
        public string Name { get; set; }

        // Unique roll number assigned to the student
        public string RollNumber { get; set; }

        // Class the student belongs to (e.g., "10", "9")
        public string Class { get; set; }

        // Section within the class (e.g., "A", "B")
        public string Section { get; set; }

        // Date of birth as a string stored in yyyy-MM-dd format
        public string DateOfBirth { get; set; }

        // Contact phone number of the student or guardian
        public string Contact { get; set; }

        // Parameterless constructor — required for data-binding and object creation
        public Student() { }

        // Convenience constructor for quick object creation
        public Student(string name, string rollNumber, string cls, string section,
                       string dob, string contact)
        {
            Name        = name;
            RollNumber  = rollNumber;
            Class       = cls;
            Section     = section;
            DateOfBirth = dob;
            Contact     = contact;
        }

        // Override ToString so DataGridView shows meaningful text
        public override string ToString()
        {
            return $"{RollNumber} - {Name} ({Class}-{Section})";
        }
    }
}
