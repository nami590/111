using System;
using System.Windows.Forms;
using AttendanceApp.Services;

namespace AttendanceApp
{
    public partial class AddStudentForm : Form
    {
        private AttendanceService service;

        public AddStudentForm(AttendanceService service)
        {
            InitializeComponent();
            this.service = service;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите фамилию и имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            service.AddStudent(txtFirstName.Text.Trim(), txtLastName.Text.Trim(), txtGroup.Text.Trim());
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