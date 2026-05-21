// ============================================================
// FILE: Models/Subject.cs
// PURPOSE: Represents the Subject entity (Model Layer)
// ============================================================

namespace ExamResultSystem.Models
{
    /// <summary>
    /// Subject model class — holds all data fields for a subject.
    /// Pure data container; no logic beyond basic properties.
    /// </summary>
    public class Subject
    {
        // Auto-incremented primary key from the database
        public int SubjectID { get; set; }

        // Full name of the subject (e.g., "Mathematics")
        public string SubjectName { get; set; }

        // Short code for the subject (e.g., "MATH101")
        public string SubjectCode { get; set; }

        // Maximum marks that can be obtained in this subject
        public int MaxMarks { get; set; }

        // Minimum passing marks (default 40% of MaxMarks)
        public int PassingMarks { get; set; }

        // Parameterless constructor
        public Subject() { }

        // Convenience constructor
        public Subject(string name, string code, int maxMarks, int passingMarks)
        {
            SubjectName  = name;
            SubjectCode  = code;
            MaxMarks     = maxMarks;
            PassingMarks = passingMarks;
        }

        // Override ToString for ComboBox / DataGridView display
        public override string ToString()
        {
            return $"{SubjectCode} - {SubjectName} (Max: {MaxMarks})";
        }
    }
}
