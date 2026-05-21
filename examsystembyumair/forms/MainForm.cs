// ============================================================
// FILE: Forms/MainForm.cs
// PURPOSE: Application main window — navigation hub (UI Layer)
// ============================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using ExamResultSystem.Database;
using examsystembyumair.database;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// MainForm — the landing screen.
    /// Contains navigation buttons to open every sub-module.
    /// </summary>
    public class MainForm : Form
    {
        // ── Constructor ───────────────────────────────────────────────────────
        
        public MainForm()
        {
            InitializeComponent();

            // Initialize the database (creates file + tables on first run)
            DatabaseHelper.InitializeDatabase();
        }

        // ── UI Initialization ─────────────────────────────────────────────────

        private void InitializeComponent()
        {
            this.Text            = "Exam Result System";
            this.Size            = new Size(680, 520);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 245, 245);

            // ── Title Label ──
            var lblTitle = new Label
            {
                Text      = "📋  Exam Result System",
                Font      = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 97, 140),
                Size      = new Size(640, 50),
                Location  = new Point(20, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSubtitle = new Label
            {
                Text      = "Manage students, subjects, exams and results from one place",
                Font      = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Size      = new Size(640, 25),
                Location  = new Point(20, 75),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ── Navigation Buttons ──
            // Each button opens a dedicated form window

            var btnStudents = CreateNavButton(
                "👤  Manage Students",
                "Add, edit, delete student records",
                new Point(60, 130));
            btnStudents.Click += (s, e) => new StudentForm().ShowDialog();

            var btnSubjects = CreateNavButton(
                "📚  Manage Subjects",
                "Add, edit, delete subjects",
                new Point(370, 130));
            btnSubjects.Click += (s, e) => new SubjectForm().ShowDialog();

            var btnExams = CreateNavButton(
                "📝  Manage Exams",
                "Create and manage exam events",
                new Point(60, 260));
            btnExams.Click += (s, e) => new ExamForm().ShowDialog();

            var btnResultEntry = CreateNavButton(
                "✏️  Enter Results",
                "Record marks per student per subject",
                new Point(370, 260));
            btnResultEntry.Click += (s, e) => new ResultEntryForm().ShowDialog();

            var btnViewResults = CreateNavButton(
                "📊  View Results",
                "See grade sheets and statistics",
                new Point(215, 390));
            btnViewResults.Click += (s, e) => new ResultViewForm().ShowDialog();

            // ── Logout Button ──
            var btnLogout = new Button
            {
                Text = "🚪 Logout",
                Size = new Size(120, 40),
                Location = new Point(520, 430),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnLogout.FlatAppearance.BorderSize = 0;

            // Hover effect
            btnLogout.MouseEnter += (s, e) =>
                btnLogout.BackColor = Color.FromArgb(148, 49, 38);

            btnLogout.MouseLeave += (s, e) =>
                btnLogout.BackColor = Color.FromArgb(192, 57, 43);

            // Logout functionality
            btnLogout.Click += BtnLogout_Click;


            // Add all controls to the form
            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle,
                btnStudents, btnSubjects,
                btnExams, btnResultEntry,
                btnViewResults,
                btnLogout
            });
        }

        // ── Helper: Create a styled navigation button ─────────────────────────

        private Button CreateNavButton(string title, string subtitle, Point location)
        {
            // Each "button" is actually a Panel containing two labels for richer styling
            var btn = new Button
            {
                Text      = title + Environment.NewLine + subtitle,
                Size      = new Size(240, 100),
                Location  = location,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(33, 97, 140),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;

            // Hover effect
            btn.MouseEnter += (s, e) =>
                btn.BackColor = Color.FromArgb(20, 70, 110);
            btn.MouseLeave += (s, e) =>
                btn.BackColor = Color.FromArgb(33, 97, 140);

            return btn;
        }
        // ── Logout Logic ─────────────────────────────────────────────

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open Login Form
                loginform m = new loginform();
                m.Show();

                // Hide or close current form
                this.Hide();
            }
        }
    }
}
