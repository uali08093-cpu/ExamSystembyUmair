// ============================================================
// FILE: Models/Exam.cs
// PURPOSE: Represents the Exam entity (Model Layer)
// ============================================================

namespace ExamResultSystem.Models
{
    /// <summary>
    /// Exam model class — describes a specific exam event.
    /// One exam belongs to one class and one academic session.
    /// </summary>
    public class Exam
    {
        // Auto-incremented primary key
        public int ExamID { get; set; }

        // Descriptive name of the exam (e.g., "Mid-Term 2024")
        public string ExamName { get; set; }

        // Date the exam was held (stored as yyyy-MM-dd string)
        public string ExamDate { get; set; }

        // The class this exam is for (e.g., "10")
        public string Class { get; set; }

        // Academic session/year (e.g., "2024-2025")
        public string Session { get; set; }

        // Parameterless constructor
        public Exam() { }

        // Convenience constructor
        public Exam(string name, string date, string cls, string session)
        {
            ExamName = name;
            ExamDate = date;
            Class    = cls;
            Session  = session;
        }

        // Override ToString for ComboBox display
        public override string ToString()
        {
            return $"{ExamName} | Class {Class} | {Session}";
        }
    }
}
