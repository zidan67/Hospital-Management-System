using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class NurseIssueRecordForm : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        public NurseIssueRecordForm()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            // Simple grid setup inline
            this.dgvNurseIssueList.ReadOnly = true;
            this.dgvNurseIssueList.AllowUserToAddRows = false;
            this.dgvNurseIssueList.AllowUserToDeleteRows = false;
            this.dgvNurseIssueList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvNurseIssueList.MultiSelect = false;
            this.dgvNurseIssueList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNurseIssueList.AutoGenerateColumns = true;
        }

        private void NurseIssueRecordForm_Load(object sender, EventArgs e)
        {
            PopulateGridView();
        }
        private void PopulateGridView()
        {
            try
            {
                
                this.Sql = @"
                    SELECT 
                        ni.issueid   AS [Issue ID],
                        ni.patientid AS [Patient ID],
                        p.pname      AS [Patient Name],
                        ni.nurseid   AS [Nurse ID],
                        CONVERT(varchar(19), ni.issuedate, 120) AS [Issue Date]
                    FROM dbo.nurse_issue ni
                    JOIN dbo.patient2 p ON p.pid = ni.patientid
                    ORDER BY ni.issuedate DESC;";

                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);
                this.dgvNurseIssueList.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load nurse issues: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgvNurseIssueList_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgvNurseIssueList.CurrentRow == null) return;

            var row = this.dgvNurseIssueList.CurrentRow;
            string issueId = Convert.ToString(row.Cells["Issue ID"].Value);
            string patientId = Convert.ToString(row.Cells["Patient ID"].Value);
            string pname = Convert.ToString(row.Cells["Patient Name"].Value);
            string nurseId = Convert.ToString(row.Cells["Nurse ID"].Value);
            string issueDate = Convert.ToString(row.Cells["Issue Date"].Value);

            MessageBox.Show(
                $"Issue:   {issueId}\nPatient: {patientId} — {pname}\nNurse:   {nurseId}\nDate:    {issueDate}",
                "Nurse Issue Details");
        }
    }
}
