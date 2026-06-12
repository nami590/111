using System;
using System.Windows.Forms;
using AttendanceApp.Services;

namespace AttendanceApp
{
    public partial class MarkAttendanceForm : Form
    {
        private AttendanceService service;
        private int studentId;

        public MarkAttendanceForm(AttendanceService service, int studentId)
        {
            InitializeComponent();
            this.service = service;
            this.studentId = studentId;
            dtpDate.Value = DateTime.Today;
            var student = service.GetStudentById(studentId);
            lblStudentName.Text = student?.FullName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            service.MarkAttendance(studentId, dtpDate.Value, chkPresent.Checked);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}