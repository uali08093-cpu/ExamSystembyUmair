// ============================================================
// FILE: Forms/SubjectForm.cs
// PURPOSE: Full CRUD UI for Subject management (UI Layer)
// ============================================================

using System;
using System.Drawing;
using System.Windows.Forms;
using ExamResultSystem.Database;
using ExamResultSystem.Models;

namespace ExamResultSystem.Forms
{
    /// <summary>
    /// SubjectForm — Add, Edit, Delete, View subjects.
    /// </summary>
    public class SubjectForm : Form
    {
        private readonly SubjectRepository _repo = new SubjectRepository();

        private TextBox  txtName, txtCode;
        private NumericUpDown numMax, numPass;
        private Button   btnAdd, btnUpdate, btnDelete, btnClear;
        private DataGridView dgvSubjects;

        private int _selectedID = 0;

        public SubjectForm()
        {
            InitializeComponent();
            LoadSubjects();
        }

        private void InitializeComponent()
        {
            this.Text            = "Subject Management";
            this.Size            = new Size(850, 480);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.WhiteSmoke;

            // ── LEFT PANEL ──
            var pnl = new Panel
            {
                Location    = new Point(10, 10),
                Size        = new Size(280, 440),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text     = "Subject Details",
                Font     = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size     = new Size(250, 28)
            };
            pnl.Controls.Add(lblTitle);

            int y = 50;
            txtName = AddField(pnl, "Subject Name:", ref y);
            txtCode = AddField(pnl, "Subject Code:", ref y);

            // Max Marks — numeric spinner
            pnl.Controls.Add(new Label { Text = "Max Marks:", Location = new Point(10, y), Size = new Size(130, 20) });
            numMax = new NumericUpDown
            {
                Location = new Point(10, y + 22),
                Size     = new Size(250, 25),
                Minimum  = 1,
                Maximum  = 1000,
                Value    = 100
            };
            pnl.Controls.Add(numMax);
            y += 58;

            // Passing Marks — numeric spinner
            pnl.Controls.Add(new Label { Text = "Passing Marks:", Location = new Point(10, y), Size = new Size(130, 20) });
            numPass = new NumericUpDown
            {
                Location = new Point(10, y + 22),
                Size     = new Size(250, 25),
                Minimum  = 1,
                Maximum  = 1000,
                Value    = 40
            };
            pnl.Controls.Add(numPass);
            y += 68;

            btnAdd    = CreateButton("Add",    Color.FromArgb(39, 174, 96),  new Point(10,  y));
            btnUpdate = CreateButton("Update", Color.FromArgb(41, 128, 185), new Point(100, y));
            btnDelete = CreateButton("Delete", Color.FromArgb(192, 57, 43),  new Point(190, y));
            btnClear  = CreateButton("Clear",  Color.Gray,                   new Point(10,  y + 45));
            btnClear.Width = 255;

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();

            pnl.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // ── RIGHT PANEL: Grid ──
            dgvSubjects = new DataGridView
            {
                Location            = new Point(305, 10),
                Size                = new Size(520, 440),
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false
            };
            dgvSubjects.CellClick += DgvSubjects_CellClick;

            this.Controls.Add(pnl);
            this.Controls.Add(dgvSubjects);
        }

        private TextBox AddField(Panel panel, string label, ref int y)
        {
            panel.Controls.Add(new Label
            {
                Text     = label,
                Location = new Point(10, y),
                Size     = new Size(130, 20),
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

        private void LoadSubjects()
        {
            dgvSubjects.DataSource = _repo.GetAllSubjects();
        }

        private void DgvSubjects_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row         = dgvSubjects.Rows[e.RowIndex];
            _selectedID     = int.Parse(row.Cells["SubjectID"].Value.ToString());
            txtName.Text    = row.Cells["SubjectName"].Value.ToString();
            txtCode.Text    = row.Cells["SubjectCode"].Value.ToString();
            numMax.Value    = int.Parse(row.Cells["MaxMarks"].Value.ToString());
            numPass.Value   = int.Parse(row.Cells["PassingMarks"].Value.ToString());
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            var subject = BuildSubject();
            if (_repo.AddSubject(subject) > 0)
            {
                MessageBox.Show("Subject added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSubjects();
            }
            else
            {
                MessageBox.Show("Failed. Subject code may already exist.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Select a subject first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateFields()) return;

            var subject = BuildSubject();
            subject.SubjectID = _selectedID;
            _repo.UpdateSubject(subject);
            MessageBox.Show("Subject updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadSubjects();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedID == 0)
            {
                MessageBox.Show("Select a subject first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this subject?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repo.DeleteSubject(_selectedID);
                MessageBox.Show("Subject deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadSubjects();
            }
        }

        private Subject BuildSubject()
        {
            return new Subject(
                txtName.Text.Trim(),
                txtCode.Text.Trim(),
                (int)numMax.Value,
                (int)numPass.Value
            );
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Subject Name and Code are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (numPass.Value > numMax.Value)
            {
                MessageBox.Show("Passing marks cannot exceed Max marks.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Text = txtCode.Text = "";
            numMax.Value  = 100;
            numPass.Value = 40;
            _selectedID   = 0;
        }
    }
}
