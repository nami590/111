using System;
using System.Linq;
using System.Windows.Forms;
using AttendanceApp.Services;

namespace AttendanceApp
{
    public partial class StudentStatsForm : Form
    {
        private AttendanceService service;
        private int studentId;

        public StudentStatsForm(AttendanceService service, int studentId)
        {
            InitializeComponent();
            this.service = service;
            this.studentId = studentId;
            LoadStats();
        }

        private void LoadStats()
        {
            var student = service.GetStudentById(studentId);
            var stats = service.GetStudentStats(studentId);

            lblStudentName.Text = $"{student?.FullName} (группа {student?.GroupName})";
            lblTotalDays.Text = $"Всего учебных дней: {stats.total}";
            lblPresentDays.Text = $"Присутствовал: {stats.present}";
            lblAbsentDays.Text = $"Отсутствовал: {stats.total - stats.present}";
            lblPercent.Text = $"Процент посещаемости: {stats.percent:F1}%";

            var records = service.GetAttendanceByStudent(studentId);
            var data = records.OrderByDescending(r => r.Date).Select(r => new
            {
                Дата = r.Date.ToString("dd.MM.yyyy"),
                Статус = r.IsPresent ? "✅ Присутствовал" : "❌ Отсутствовал"
            }).ToList();
            dgvAttendance.DataSource = data;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}