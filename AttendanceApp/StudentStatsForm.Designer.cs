namespace AttendanceApp
{
    partial class StudentStatsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblTotalDays = new System.Windows.Forms.Label();
            this.dgvAttendance = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblPresentDays = new System.Windows.Forms.Label();
            this.lblAbsentDays = new System.Windows.Forms.Label();
            this.lblPercent = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(58, 62);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(51, 20);
            this.lblStudentName.TabIndex = 0;
            this.lblStudentName.Text = "label1";
            // 
            // lblTotalDays
            // 
            this.lblTotalDays.AutoSize = true;
            this.lblTotalDays.Location = new System.Drawing.Point(58, 123);
            this.lblTotalDays.Name = "lblTotalDays";
            this.lblTotalDays.Size = new System.Drawing.Size(51, 20);
            this.lblTotalDays.TabIndex = 1;
            this.lblTotalDays.Text = "label1";
            // 
            // dgvAttendance
            // 
            this.dgvAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttendance.Location = new System.Drawing.Point(62, 196);
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.RowHeadersWidth = 62;
            this.dgvAttendance.RowTemplate.Height = 28;
            this.dgvAttendance.Size = new System.Drawing.Size(297, 204);
            this.dgvAttendance.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(490, 383);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(140, 44);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblPresentDays
            // 
            this.lblPresentDays.AutoSize = true;
            this.lblPresentDays.Location = new System.Drawing.Point(296, 62);
            this.lblPresentDays.Name = "lblPresentDays";
            this.lblPresentDays.Size = new System.Drawing.Size(51, 20);
            this.lblPresentDays.TabIndex = 4;
            this.lblPresentDays.Text = "label1";
            // 
            // lblAbsentDays
            // 
            this.lblAbsentDays.AutoSize = true;
            this.lblAbsentDays.Location = new System.Drawing.Point(352, 123);
            this.lblAbsentDays.Name = "lblAbsentDays";
            this.lblAbsentDays.Size = new System.Drawing.Size(51, 20);
            this.lblAbsentDays.TabIndex = 5;
            this.lblAbsentDays.Text = "label1";
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(513, 62);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(51, 20);
            this.lblPercent.TabIndex = 6;
            this.lblPercent.Text = "label1";
            // 
            // StudentStatsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPercent);
            this.Controls.Add(this.lblAbsentDays);
            this.Controls.Add(this.lblPresentDays);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvAttendance);
            this.Controls.Add(this.lblTotalDays);
            this.Controls.Add(this.lblStudentName);
            this.Name = "StudentStatsForm";
            this.Text = "StudentStatsForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblTotalDays;
        private System.Windows.Forms.DataGridView dgvAttendance;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblPresentDays;
        private System.Windows.Forms.Label lblAbsentDays;
        private System.Windows.Forms.Label lblPercent;
    }
}