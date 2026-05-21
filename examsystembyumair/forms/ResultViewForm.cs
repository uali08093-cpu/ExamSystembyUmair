// ============================================================
// FILE: Forms/ResultViewForm.cs
// PURPOSE: View results by Exam or by Student; shows grade/status/stats (UI Layer)
// ============================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ExamResultSystem.Database;
using ExamResultSystem.Models;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// ResultViewForm — Two view modes:
    ///   1. By Exam  — shows all students' marks for a selected exam
    ///   2. By Student — shows all exam results for a selected student
    /// Also displays summary statistics (Highest, Lowest, Average).
    /// </summary>
    public class ResultViewForm : Form
    {
        // ── Repositories ──────────────────────────────────────────────────────
        private readonly ResultRepository  _resultRepo  = new ResultRepository();
        private readonly ExamRepository    _examRepo    = new ExamRepository();
        private readonly StudentRepository _studentRepo = new StudentRepository();

        // ── Controls ──────────────────────────────────────────────────────────
        private TabControl tabControl;
        private TabPage    tabByExam, tabByStudent;

        // By-Exam tab
        private ComboBox     cboExamFilter;
        private DataGridView dgvByExam;
        private Label        lblExamStats;

        // By-Student tab
        private ComboBox     cboStudentFilter;
        private DataGridView dgvByStudent;
        private Label        lblStudentStats;

        public ResultViewForm()
        {
            InitializeComponent();
            LoadFilterData();
        }

        // ── UI Layout ─────────────────────────────────────────────────────────

        private void InitializeComponent()
        {
            this.Text            = "View Results";
            this.Size            = new Size(900, 600);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.WhiteSmoke;

            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size     = new Size(860, 550)
            };

            // ── Tab 1: By Exam ──
            tabByExam = new TabPage("📝  Results by Exam");
            BuildByExamTab();

            // ── Tab 2: By Student ──
            tabByStudent = new TabPage("👤  Results by Student");
            BuildByStudentTab();

            tabControl.TabPages.Add(tabByExam);
            tabControl.TabPages.Add(tabByStudent);

            this.Controls.Add(tabControl);
        }

        private void BuildByExamTab()
        {
            // Exam filter combo
            tabByExam.Controls.Add(new Label
            {
                Text     = "Select Exam:",
                Location = new Point(10, 15),
                Size     = new Size(100, 20),
                Font     = new Font("Segoe UI", 9)
            });

            cboExamFilter = new ComboBox
            {
                Location      = new Point(120, 12),
                Size          = new Size(450, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9)
            };
            cboExamFilter.SelectedIndexChanged += (s, e) => LoadByExam();
            tabByExam.Controls.Add(cboExamFilter);

            // Grid
            dgvByExam = CreateGrid(new Point(10, 50), new Size(830, 410));
            tabByExam.Controls.Add(dgvByExam);

            // Stats label
            lblExamStats = new Label
            {
                Location  = new Point(10, 470),
                Size      = new Size(830, 22),
                Font      = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(41, 128, 185)
            };
            tabByExam.Controls.Add(lblExamStats);
        }

        private void BuildByStudentTab()
        {
            tabByStudent.Controls.Add(new Label
            {
                Text     = "Select Student:",
                Location = new Point(10, 15),
                Size     = new Size(110, 20),
                Font     = new Font("Segoe UI", 9)
            });

            cboStudentFilter = new ComboBox
            {
                Location      = new Point(130, 12),
                Size          = new Size(450, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9)
            };
            cboStudentFilter.SelectedIndexChanged += (s, e) => LoadByStudent();
            tabByStudent.Controls.Add(cboStudentFilter);

            dgvByStudent = CreateGrid(new Point(10, 50), new Size(830, 410));
            tabByStudent.Controls.Add(dgvByStudent);

            lblStudentStats = new Label
            {
                Location  = new Point(10, 470),
                Size      = new Size(830, 22),
                Font      = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(41, 128, 185)
            };
            tabByStudent.Controls.Add(lblStudentStats);
        }

        // ── Helper: Create a styled read-only DataGridView ────────────────────

        private DataGridView CreateGrid(Point loc, Size sz)
        {
            var dgv = new DataGridView
            {
                Location            = loc,
                Size                = sz,
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false
            };

            // Color-code rows by Status (Pass=green, Fail=red)
            dgv.RowPrePaint += (s, e) =>
            {
                var row = dgv.Rows[e.RowIndex];
                if (row.Cells.Count > 0)
                {
                    var statusCell = row.Cells["Status"];
                    if (statusCell != null)
                    {
                        string status = statusCell.Value?.ToString();
                        row.DefaultCellStyle.BackColor =
                            status == "Pass" ? Color.FromArgb(212, 252, 212) :
                            status == "Fail" ? Color.FromArgb(252, 212, 212) :
                            Color.White;
                    }
                }
            };

            return dgv;
        }

        // ── Load filter combos ─────────────────────────────────────────────────

        private void LoadFilterData()
        {
            // Populate By-Exam combo
            cboExamFilter.Items.Clear();
            foreach (var ex in _examRepo.GetAllExams())
                cboExamFilter.Items.Add(ex);

            // Populate By-Student combo
            cboStudentFilter.Items.Clear();
            foreach (var st in _studentRepo.GetAllStudents())
                cboStudentFilter.Items.Add(st);
        }

        // ── Load By Exam ──────────────────────────────────────────────────────

        private void LoadByExam()
        {
            if (cboExamFilter.SelectedItem == null) return;

            var exam    = (Exam)cboExamFilter.SelectedItem;
            var results = _resultRepo.GetResultsByExam(exam.ExamID);

            // Build display table
            var table = new System.Data.DataTable();
            table.Columns.Add("Roll No");
            table.Columns.Add("Student Name");
            table.Columns.Add("Subject");
            table.Columns.Add("Max Marks");
            table.Columns.Add("Obtained");
            table.Columns.Add("Percentage");
            table.Columns.Add("Grade");
            table.Columns.Add("Status");   // <-- used for row coloring

            foreach (var r in results)
            {
                table.Rows.Add(
                    r.RollNumber,
                    r.StudentName,
                    r.SubjectName,
                    r.MaxMarks,
                    r.ObtainedMarks,
                    r.Percentage.ToString("F1") + "%",
                    r.Grade,
                    r.Status
                );
            }

            dgvByExam.DataSource = table;

            // Summary stats
            if (results.Count > 0)
            {
                double avg  = results.Average(r => r.Percentage);
                double high = results.Max(r => r.ObtainedMarks);
                double low  = results.Min(r => r.ObtainedMarks);
                int    pass = results.Count(r => r.Status == "Pass");

                lblExamStats.Text =
                    $"Total Records: {results.Count}  |  " +
                    $"Avg %: {avg:F1}%  |  " +
                    $"Highest: {high}  |  " +
                    $"Lowest: {low}  |  " +
                    $"Passed: {pass}  |  Failed: {results.Count - pass}";
            }
            else
            {
                lblExamStats.Text = "No results found for this exam.";
            }
        }

        // ── Load By Student ───────────────────────────────────────────────────

        private void LoadByStudent()
        {
            if (cboStudentFilter.SelectedItem == null) return;

            var student = (Student)cboStudentFilter.SelectedItem;
            var results = _resultRepo.GetResultsByStudent(student.StudentID);

            var table = new System.Data.DataTable();
            table.Columns.Add("Exam");
            table.Columns.Add("Subject");
            table.Columns.Add("Max Marks");
            table.Columns.Add("Obtained");
            table.Columns.Add("Percentage");
            table.Columns.Add("Grade");
            table.Columns.Add("Status");

            foreach (var r in results)
            {
                table.Rows.Add(
                    r.ExamName,
                    r.SubjectName,
                    r.MaxMarks,
                    r.ObtainedMarks,
                    r.Percentage.ToString("F1") + "%",
                    r.Grade,
                    r.Status
                );
            }

            dgvByStudent.DataSource = table;

            if (results.Count > 0)
            {
                double avg  = results.Average(r => r.Percentage);
                double high = results.Max(r => r.ObtainedMarks);
                double low  = results.Min(r => r.ObtainedMarks);
                int    pass = results.Count(r => r.Status == "Pass");

                lblStudentStats.Text =
                    $"Total Records: {results.Count}  |  " +
                    $"Overall Avg %: {avg:F1}%  |  " +
                    $"Highest: {high}  |  " +
                    $"Lowest: {low}  |  " +
                    $"Passed: {pass}  |  Failed: {results.Count - pass}";
            }
            else
            {
                lblStudentStats.Text = $"No results found for {student.Name}.";
            }
        }
    }
}
