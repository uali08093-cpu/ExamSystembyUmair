// ============================================================
// FILE: Models/Result.cs
// PURPOSE: Represents the Result entity (Model Layer)
// ============================================================

namespace ExamResultSystem.Models
{
    /// <summary>
    /// Result model — links Student + Subject + Exam with obtained marks.
    /// Also exposes computed properties (Percentage, Grade, Status).
    /// </summary>
    public class Result
    {
        // Auto-incremented primary key
        public int ResultID { get; set; }

        // Foreign key — which student
        public int StudentID { get; set; }

        // Foreign key — which exam
        public int ExamID { get; set; }

        // Foreign key — which subject
        public int SubjectID { get; set; }

        // Marks the student obtained in this subject
        public double ObtainedMarks { get; set; }

        // Max marks (denormalized copy for easy percentage calc)
        public int MaxMarks { get; set; }

        // Minimum passing marks for this subject
        public int PassingMarks { get; set; }

        // --- Navigation properties (filled by JOIN queries) ---
        public string StudentName   { get; set; }
        public string RollNumber    { get; set; }
        public string SubjectName   { get; set; }
        public string ExamName      { get; set; }

        // --- Computed Properties ---

        /// <summary>Percentage = (ObtainedMarks / MaxMarks) * 100</summary>
        public double Percentage =>
            MaxMarks > 0 ? (ObtainedMarks / MaxMarks) * 100.0 : 0;

        /// <summary>
        /// Grade based on percentage:
        ///   A+ ≥ 90 | A ≥ 80 | B ≥ 70 | C ≥ 60 | D ≥ 50 | F < 50
        /// </summary>
        public string Grade
        {
            get
            {
                double p = Percentage;
                if (p >= 90) return "A+";
                if (p >= 80) return "A";
                if (p >= 70) return "B";
                if (p >= 60) return "C";
                if (p >= 50) return "D";
                return "F";
            }
        }

        /// <summary>Pass if ObtainedMarks >= PassingMarks, else Fail.</summary>
        public string Status =>
            ObtainedMarks >= PassingMarks ? "Pass" : "Fail";

        // Parameterless constructor
        public Result() { }
    }
}
