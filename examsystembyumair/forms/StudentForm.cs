// ============================================================
// FILE: Forms/StudentForm.cs
// PURPOSE: Full CRUD UI for Student management (UI Layer)
// ============================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using ExamResultSystem.Database;
using ExamResultSystem.Models;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// StudentForm — allows users to Add, Edit, Delete, and View students.
    /// Layout: Left panel = input fields | Right panel = DataGridView list.
    /// </summary>
    public class StudentForm : Form
    {
        // ── Repositories ──────────────────────────────────────────────────────
        private readonly StudentRepository _repo = new StudentRepository();

        // ── Controls ──────────────────────────────────────────────────────────
        private TextBox txtName, txtRoll, txtClass, txtSection, txtDOB, txtContact;
        private Button  btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgvStudents;

        // Holds the StudentID of the row currently selected in the grid
        private int _selectedID = 0;

        public StudentForm()
        {
            InitializeComponent();
            LoadStudents(); // Populate grid on open
        }

        // ── UI Layout ─────────────────────────────────────────────────────────

        private void InitializeComponent()
        {
            this.Text            = "Student Management";
            this.Size            = new Size(950, 580);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.WhiteSmoke;

            // ── LEFT PANEL: Input Form ──
            var pnlLeft = new Panel
            {
                Location  = new Point(10, 10),
                Size      = new Size(300, 530),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text     = "Student Details",
                Font     = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size     = new Size(260, 28)
            };
            pnlLeft.Controls.Add(lblTitle);

            // Create labelled text boxes
            int y = 50;
            txtName    = AddField(pnlLeft, "Full Name:",     ref y);
            txtRoll    = AddField(pnlLeft, "Roll Number:",   ref y);
            txtClass   = AddField(pnlLeft, "Class:",         ref y);
            txtSection = AddField(pnlLeft, "Section:",       ref y);
            txtDOB     = AddField(pnlLeft, "Date of Birth:", ref y);
            txtContact = AddField(pnlLeft, "Contact:",       ref y);

            // ── Buttons ──
            btnAdd    = CreateButton("Add",    Color.FromArgb(39, 174, 96),  new Point(10, y + 10));
            btnUpdate = CreateButton("Update", Color.FromArgb(41, 128, 185), new Point(110, y + 10));
            btnDelete = CreateButton("Delete", Color.FromArgb(192, 57, 43),  new Point(210, y + 10));
            btnClear  = CreateButton("Clear",  Color.Gray,                   new Point(10, y + 55));
            btnClear.Width = 270;

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();

            pnlLeft.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // ── RIGHT PANEL: DataGridView ──
            dgvStudents = new DataGridView
            {
                Location          = new Point(325, 10),
                Size              = new Size(600, 530),
                ReadOnly          = true,
                AllowUserToAddRows = false,
                SelectionMode     = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor   = Color.White,
                BorderStyle       = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvStudents.CellClick += DgvStudents_CellClick;

            this.Controls.Add(pnlLeft);
            this.Controls.Add(dgvStudents);
        }

        // ── Helper: Add a labelled text field to a panel ──────────────────────

        private TextBox AddField(Panel panel, string label, ref int y)
        {
            var lbl = new Label
            {
                Text     = label,
                Location = new Point(10, y),
                Size     = new Size(130, 20),
                Font     = new Font("Segoe UI", 9)
            };
            var txt = new TextBox
            {
                Location = new Point(10, y + 22),
                Size     = new Size(270, 25),
                Font     = new Font("Segoe UI", 9)
            };
            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            y += 58; // Move Y down for next field
            return txt;
        }

        private Button CreateButton(string text, Color color, Point location)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = location,
                Size      = new Size(88, 35),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ── Data Loading ──────────────────────────────────────────────────────

        private void LoadStudents()
        {
            // Fetch all students and bind to DataGridView
            dgvStudents.DataSource = _repo.GetAllStudents();
        }

        // ── Grid Click: Populate form fields from selected row ────────────────

        private void DgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row        = dgvStudents.Rows[e.RowIndex];
            _selectedID    = int.Parse(row.Cells["StudentID"].Value.ToString());
            txtName.Text   = row.Cells["Name"].Value.ToString();
            txtRoll.Text   = row.Cells["RollNumber"].Value.ToString();
            txtClass.Text  = row.Cells["Class"].Value.ToString();
            txtSection.Text = row.Cells["Section"].Value.ToString();
            txtDOB.Text    = row.Cells["DateOfBirth"].Value.ToString();
            txtContact.Text = row.Cells["Contact"].Value.ToString();
        }

        // ── Button Handlers ───────────────────────────────────────────────────

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Validate required fields before saving
            if (!Validate_Fields()) return;

            var student = BuildStudentFromForm();
            int rows    = _repo.AddStudent(student);

            if (rows > 0)
            {
                MessageBox.Show("Student added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
            else
            {
                MessageBox.Show("Failed to add student. Roll number may already exist.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Please select a student to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Validate_Fields()) return;

            var student       = BuildStudentFromForm();
            student.StudentID = _selectedID;

            _repo.UpdateStudent(student);
            MessageBox.Show("Student updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadStudents();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _repo.DeleteStudent(_selectedID);
                MessageBox.Show("Student deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>Builds a Student from the form text boxes.</summary>
        private Student BuildStudentFromForm()
        {
            return new Student(
                txtName.Text.Trim(),
                txtRoll.Text.Trim(),
                txtClass.Text.Trim(),
                txtSection.Text.Trim(),
                txtDOB.Text.Trim(),
                txtContact.Text.Trim()
            );
        }

        /// <summary>Checks that required fields are not empty.</summary>
        private bool Validate_Fields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtRoll.Text) ||
                string.IsNullOrWhiteSpace(txtClass.Text))
            {
                MessageBox.Show("Name, Roll Number, and Class are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        /// <summary>Clears all input fields and resets selected ID.</summary>
        private void ClearForm()
        {
            txtName.Text   = txtRoll.Text   = txtClass.Text   = "";
            txtSection.Text = txtDOB.Text   = txtContact.Text = "";
            _selectedID    = 0;
        }
    }
}
