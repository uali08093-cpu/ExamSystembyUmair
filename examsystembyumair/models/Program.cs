// ============================================================
// FILE: Program.cs
// PURPOSE: Application entry point — bootstraps WinForms app
// ============================================================

using System;
using System.Windows.Forms;
using ExamResultSystem.Forms;
using examsystembyumair.database;

namespace ExamResultSystem
{
    /// <summary>
    /// Program — static entry point for the WinForms application.
    /// Sets up visual styles and launches MainForm.
    /// </summary>
    static class Program
    {
        [STAThread]  // Required for WinForms — single-threaded apartment COM model
        static void Main()
        {
            // Enable modern Windows visual styles (themed buttons, etc.)
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Launch the main navigation window
            Application.Run(new loginform());
        }
    }
}
