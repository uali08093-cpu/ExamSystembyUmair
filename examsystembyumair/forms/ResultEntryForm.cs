// ============================================================
// FILE: Forms/ResultEntryForm.cs
// PURPOSE: Mark entry UI — select exam + student, enter marks per subject (UI Layer)
// ============================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ExamResultSystem.Database;
using ExamResultSystem.Models;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// ResultEntryForm — Step 1: Choose Exam. Step 2: Choose Student.
    /// Step 3: A row per Subject appears — user enters marks. Click Save.
    /// </summary>
    public class ResultEntryForm : Form
    {
        // ── Repositories ──────────────────────────────────────────────────────
        private readonly ExamRepository    _examRepo    = new ExamRepository();
        private readonly StudentRepository _studentRepo = new StudentRepository();
        private readonly SubjectRepository _subjectRepo = new SubjectRepository();
        private readonly ResultRepository  _resultRepo  = new ResultRepository();

        // ── Controls ──────────────────────────────────────────────────────────
        private ComboBox cboExam, cboStudent;
        private DataGridView dgvMarks;
        private Button btnSave, btnLoad;
        private Label lblStatus;

        public ResultEntryForm()
        {
            InitializeComponent();
            LoadExams();
        }

        // ── UI Layout ─────────────────────────────────────────────────────────

        private void InitializeComponent()
        {
            this.Text            = "Result Entry";
            this.Size            = new Size(700, 550);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.WhiteSmoke;

            // ── Top Selection Panel ──
            var pnlTop = new Panel
            {
                Location    = new Point(10, 10),
                Size        = new Size(660, 110),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Exam selector
            pnlTop.Controls.Add(new Label
            {
                Text     = "Select Exam:",
                Location = new Point(10, 15),
                Size     = new Size(100, 20),
                Font     = new Font("Segoe UI", 9)
            });
            cboExam = new ComboBox
            {
                Location      = new Point(120, 12),
                Size          = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9)
            };
            cboExam.SelectedIndexChanged += CboExam_Changed;
            pnlTop.Controls.Add(cboExam);

            // Student selector
            pnlTop.Controls.Add(new Label
            {
                Text     = "Select Student:",
                Location = new Point(10, 55),
                Size     = new Size(110, 20),
                Font     = new Font("Segoe UI", 9)
            });
            cboStudent = new ComboBox
            {
                Location      = new Point(120, 52),
                Size          = new Size(400, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9)
            };
            pnlTop.Controls.Add(cboStudent);

            // Load button
            btnLoad = new Button
            {
                Text      = "Load Marks",
                Location  = new Point(535, 52),
                Size      = new Size(110, 28),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += BtnLoad_Click;
            pnlTop.Controls.Add(btnLoad);

            // ── Marks DataGridView ──
            // Editable grid — Subject name | Max Marks | Obtained Marks (editable)
            dgvMarks = new DataGridView
            {
                Location            = new Point(10, 135),
                Size                = new Size(660, 320),
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false,
                AllowUserToAddRows  = false,
                AllowUserToDeleteRows = false
            };

            // Define columns
            dgvMarks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "SubjectID",
                HeaderText = "SubjectID",
                Visible    = false   // Hidden — used internally
            });
            dgvMarks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "SubjectName",
                HeaderText = "Subject",
                ReadOnly   = true
            });
            dgvMarks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "MaxMarks",
                HeaderText = "Max Marks",
                ReadOnly   = true
            });
            dgvMarks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "PassingMarks",
                HeaderText = "Passing Marks",
                ReadOnly   = true
            });
            dgvMarks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "ObtainedMarks",
                HeaderText = "Obtained Marks ✏️",
                ReadOnly   = false    // User edits this column
            });

            // ── Status Label ──
            lblStatus = new Label
            {
                Text      = "Select an exam and student, then click Load Marks.",
                Location  = new Point(10, 465),
                Size      = new Size(450, 22),
                Font      = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            // ── Save Button ──
            btnSave = new Button
            {
                Text      = "💾  Save All Marks",
                Location  = new Point(520, 460),
                Size      = new Size(150, 35),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlTop, dgvMarks, lblStatus, btnSave
            });
        }

        // ── Data Loading ──────────────────────────────────────────────────────

        private void LoadExams()
        {
            cboExam.Items.Clear();
            foreach (var e in _examRepo.GetAllExams())
                cboExam.Items.Add(e);
        }

        private void CboExam_Changed(object sender, EventArgs e)
        {
            // When exam changes, load students for that class
            cboStudent.Items.Clear();
            dgvMarks.Rows.Clear();

            if (cboExam.SelectedItem is Exam exam)
            {
                var students = _studentRepo.GetStudentsByClass(exam.Class);
                foreach (var s in students)
                    cboStudent.Items.Add(s);

                lblStatus.Text = $"Exam: {exam.ExamName} | Class {exam.Class} | {students.Count} student(s) loaded.";
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            // Validate selections
            if (cboExam.SelectedItem == null || cboStudent.SelectedItem == null)
            {
                MessageBox.Show("Please select both an Exam and a Student.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exam    = (Exam)cboExam.SelectedItem;
            var student = (Student)cboStudent.SelectedItem;
            var subjects = _subjectRepo.GetAllSubjects();

            dgvMarks.Rows.Clear();

            // Add one row per subject; pre-fill existing marks if any
            foreach (var sub in subjects)
            {
                double existing = _resultRepo.GetMarks(student.StudentID, exam.ExamID, sub.SubjectID);
                string marks    = existing >= 0 ? existing.ToString() : "0";

                dgvMarks.Rows.Add(
                    sub.SubjectID.ToString(),
                    sub.SubjectName,
                    sub.MaxMarks.ToString(),
                    sub.PassingMarks.ToString(),
                    marks
                );
            }

            lblStatus.Text = $"Loaded {subjects.Count} subject(s) for {student.Name}. Edit Obtained Marks column, then Save.";
        }

        // ── Save Handler ──────────────────────────────────────────────────────

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cboExam.SelectedItem == null || cboStudent.SelectedItem == null)
            {
                MessageBox.Show("Please load marks before saving.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exam    = (Exam)cboExam.SelectedItem;
            var student = (Student)cboStudent.SelectedItem;

            int saved = 0;
            foreach (DataGridViewRow row in dgvMarks.Rows)
            {
                if (row.IsNewRow) continue;

                // Parse SubjectID and ObtainedMarks from the row
                if (!int.TryParse(row.Cells["SubjectID"].Value?.ToString(), out int subjectID))
                    continue;

                if (!double.TryParse(row.Cells["ObtainedMarks"].Value?.ToString(), out double marks))
                {
                    MessageBox.Show($"Invalid marks on row {row.Index + 1}. Please enter a number.",
                        "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Clamp marks between 0 and MaxMarks
                int maxMarks = int.Parse(row.Cells["MaxMarks"].Value.ToString());
                if (marks < 0 || marks > maxMarks)
                {
                    MessageBox.Show(
                        $"Marks for row {row.Index + 1} must be between 0 and {maxMarks}.",
                        "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = new Result
                {
                    StudentID     = student.StudentID,
                    ExamID        = exam.ExamID,
                    SubjectID     = subjectID,
                    ObtainedMarks = marks
                };

                _resultRepo.SaveResult(result);
                saved++;
            }

            MessageBox.Show($"✅ {saved} result(s) saved for {student.Name}.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblStatus.Text = $"Saved {saved} results for {student.Name} at {DateTime.Now:HH:mm:ss}.";
        }
    }
}
