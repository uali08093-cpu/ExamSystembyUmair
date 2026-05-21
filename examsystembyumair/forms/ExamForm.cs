// ============================================================
// FILE: Forms/ExamForm.cs
// PURPOSE: Full CRUD UI for Exam management (UI Layer)
// ============================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using ExamResultSystem.Database;
using ExamResultSystem.Models;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// ExamForm — Create, edit, delete, and list exam events.
    /// </summary>
    public class ExamForm : Form
    {
        private readonly ExamRepository _repo = new ExamRepository();

        private TextBox      txtName, txtDate, txtClass, txtSession;
        private Button       btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgvExams;

        private int _selectedID = 0;

        public ExamForm()
        {
            InitializeComponent();
            LoadExams();
        }

        private void InitializeComponent()
        {
            this.Text            = "Exam Management";
            this.Size            = new Size(860, 470);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.WhiteSmoke;

            // ── LEFT PANEL ──
            var pnl = new Panel
            {
                Location    = new Point(10, 10),
                Size        = new Size(280, 430),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text     = "Exam Details",
                Font     = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size     = new Size(250, 28)
            };
            pnl.Controls.Add(lblTitle);

            int y = 50;
            txtName    = AddField(pnl, "Exam Name:",  ref y);
            txtDate    = AddField(pnl, "Exam Date (yyyy-MM-dd):", ref y);
            txtClass   = AddField(pnl, "Class:",      ref y);
            txtSession = AddField(pnl, "Session (e.g. 2024-2025):", ref y);

            btnAdd    = CreateButton("Add",    Color.FromArgb(39, 174, 96),  new Point(10,  y + 10));
            btnUpdate = CreateButton("Update", Color.FromArgb(41, 128, 185), new Point(100, y + 10));
            btnDelete = CreateButton("Delete", Color.FromArgb(192, 57, 43),  new Point(190, y + 10));
            btnClear  = CreateButton("Clear",  Color.Gray,                   new Point(10,  y + 55));
            btnClear.Width = 255;

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();

            pnl.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // ── RIGHT PANEL: Grid ──
            dgvExams = new DataGridView
            {
                Location            = new Point(305, 10),
                Size                = new Size(535, 430),
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false
            };
            dgvExams.CellClick += DgvExams_CellClick;

            this.Controls.Add(pnl);
            this.Controls.Add(dgvExams);
        }

        private TextBox AddField(Panel panel, string label, ref int y)
        {
            panel.Controls.Add(new Label
            {
                Text     = label,
                Location = new Point(10, y),
                Size     = new Size(200, 20),
                Font     = new Font("Segoe UI", 9)
            });
            var txt = new TextBox
            {
                Location = new Point(10, y + 22),
                Size     = new Size(250, 25),
                Font     = new Font("Segoe UI", 9)
            };
            panel.Controls.Add(txt);
            y += 58;
            return txt;
        }

        private Button CreateButton(string text, Color color, Point loc)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = loc,
                Size      = new Size(82, 33),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadExams()
        {
            dgvExams.DataSource = _repo.GetAllExams();
        }

        private void DgvExams_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row         = dgvExams.Rows[e.RowIndex];
            _selectedID     = int.Parse(row.Cells["ExamID"].Value.ToString());
            txtName.Text    = row.Cells["ExamName"].Value.ToString();
            txtDate.Text    = row.Cells["ExamDate"].Value.ToString();
            txtClass.Text   = row.Cells["Class"].Value.ToString();
            txtSession.Text = row.Cells["Session"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            if (_repo.AddExam(BuildExam()) > 0)
            {
                MessageBox.Show("Exam added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadExams();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Select an exam first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateFields()) return;

            var exam    = BuildExam();
            exam.ExamID = _selectedID;
            _repo.UpdateExam(exam);
            MessageBox.Show("Exam updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadExams();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Select an exam first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this exam and all its results?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Delete associated results first (FK integrity)
                new ResultRepository().DeleteResultsByExam(_selectedID);
                _repo.DeleteExam(_selectedID);
                MessageBox.Show("Exam deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadExams();
            }
        }

        private Exam BuildExam()
        {
            return new Exam(
                txtName.Text.Trim(),
                txtDate.Text.Trim(),
                txtClass.Text.Trim(),
                txtSession.Text.Trim()
            );
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtDate.Text) ||
                string.IsNullOrWhiteSpace(txtClass.Text))
            {
                MessageBox.Show("Exam Name, Date, and Class are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Text = txtDate.Text = txtClass.Text = txtSession.Text = "";
            _selectedID  = 0;
        }
    }
}
