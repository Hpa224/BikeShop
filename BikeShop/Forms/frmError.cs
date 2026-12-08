using BikeShop.Helpers;
using BikeShop.Business.Services;
using System.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BikeShop.Forms
{
    public partial class frmError : Form
    {
        private readonly ErrorService errorService = new ErrorService();
        private bool ready;
        private bool useDateRange;
        private string searchTerm = string.Empty;
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );
        public frmError()
        {
            InitializeComponent();
            FormCaptionBackColor = Color.FromArgb(31, 78, 121);
            FormCaptionTextColor = Color.White;

            btnSearch.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnSearch.Width, btnSearch.Height, 15, 15)
            );

            btnSearch2.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnSearch2.Width, btnSearch2.Height, 15, 15)
            );

            btnDetails.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnDetails.Width, btnDetails.Height, 15, 15)
            );

            btnRefresh.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnRefresh.Width, btnRefresh.Height, 15, 15)
            );

            btnBack.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnBack.Width, btnBack.Height, 15, 15)
            );
        }

        private void frmError_Load(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            txtSearch.PlaceholderText = "Message or error ID...";
            cboSeverity.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSeverity.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;
            ready = true;
            LoadErrors();
        }

        private void LoadErrors()
        {
            if (!ready) return;
            try
            {
                var errors = errorService.GetErrors(searchTerm, cboSeverity.SelectedIndex,
                    useDateRange ? dtpStartDate.Value : null,
                    useDateRange ? dtpEndDate.Value : null);
                dgvErrorLogs.Rows.Clear();
                foreach (var error in errors)
                    dgvErrorLogs.Rows.Add(error.ErrorLogId, error.ErrorTime.ToString("MM/dd/yyyy HH:mm:ss"),
                        error.ErrorNumber, error.ErrorSeverity?.ToString() ?? "N/A", error.ErrorMessage);
                dgvErrorLogs.ClearSelection();
                dgvErrorLogs.CurrentCell = null;
            }
            catch (Exception ex)
            {
                dgvErrorLogs.Rows.Clear();
                ErrorLogger.Log(ex);
                MessageBox.Show(this, "Unable to load errors: " + ex.GetBaseException().Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) => LoadErrors();
        private void dgvErrorLogs_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvErrorLogs_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }

        private void btnSearch2_Click(object sender, EventArgs e)
        {
            if (!errorService.IsValidDateRange(dtpStartDate.Value, dtpEndDate.Value))
            {
                MessageBox.Show(this, "Start date and time cannot be after the end date and time.", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpStartDate.Focus();
                return;
            }
            useDateRange = true;
            LoadErrors();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            searchTerm = txtSearch.Text.Trim();
            LoadErrors();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvErrorLogs.SelectedRows.Count == 0 ||
                dgvErrorLogs.SelectedRows[0].Cells["ErrorLogID"].Value is not int id)
            {
                MessageBox.Show(this, "Please select an error record.", "No Error Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var error = errorService.GetError(id);
                if (error == null)
                {
                    MessageBox.Show(this, "This error record no longer exists.");
                    LoadErrors();
                    return;
                }
                using var form = new frmErrorDetails(error);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(this, "Unable to open error details: " + ex.GetBaseException().Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e) => Close();

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ready = false;
            useDateRange = false;
            searchTerm = string.Empty;
            txtSearch.Clear();
            cboSeverity.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;
            ready = true;
            LoadErrors();
        }
    }
}
