using System;
using System.Linq;
using System.Windows.Forms;
using AttendanceApp.Models;
using AttendanceApp.Services;

namespace AttendanceApp
{
    public partial class MainForm : Form
    {
        private AttendanceService service;

        public MainForm()
        {
            InitializeComponent();
            service = new AttendanceService();
            service.DataChanged += OnDataChanged;
            service.AddTestData();
            LoadStudents();
        }

        private void LoadStudents()
        {
            var students = service.GetAllStudents();
            var data = students.Select(s => new
            {
                s.Id,
                s.LastName,
                s.FirstName,
                s.GroupName,
                AttendancePercent = $"{service.GetAttendancePercent(s.Id):F1}%"
            }).ToList();

            dgvStudents.DataSource = data;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void OnDataChanged(string message)
        {
            if (InvokeRequired)
                Invoke(new Action(() => OnDataChanged(message)));
            else
            {
                rtbLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}\n");
                rtbLog.ScrollToCaret();
                lblStatus.Text = message;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string filter = txtGroupFilter.Text;
            var students = service.GetStudentsByGroup(filter);
            var data = students.Select(s => new
            {
                s.Id,
                s.LastName,
                s.FirstName,
                s.GroupName,
                AttendancePercent = $"{service.GetAttendancePercent(s.Id):F1}%"
            }).ToList();
            dgvStudents.DataSource = data;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            var addForm = new AddStudentForm(service);
            addForm.ShowDialog();
            LoadStudents();
        }

        private void btnMarkAttendance_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            var markForm = new MarkAttendanceForm(service, studentId);
            markForm.ShowDialog();
            LoadStudents();
        }

        private void btnViewStats_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            var statsForm = new StudentStatsForm(service, studentId);
            statsForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            var student = service.GetStudentById(studentId);
            var result = MessageBox.Show($"Удалить {student?.FullName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                service.DeleteStudent(studentId);
                LoadStudents();
            }
        }
    }
}