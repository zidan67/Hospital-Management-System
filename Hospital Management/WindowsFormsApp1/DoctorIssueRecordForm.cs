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
    public partial class DoctorIssueRecordForm : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        public DoctorIssueRecordForm()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dgvIssueList.ReadOnly = true;
            this.dgvIssueList.AllowUserToAddRows = false;
            this.dgvIssueList.AllowUserToDeleteRows = false;
            this.dgvIssueList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvIssueList.MultiSelect = false;
            this.dgvIssueList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIssueList.AutoGenerateColumns = true;
        }

        private void DoctorIssueRecordForm_Load(object sender, EventArgs e)
        {
            PopulateGridView();
        }
        private void PopulateGridView()
        {
            try
            {
                
                this.Sql = @"
                    SELECT 
                        di.issueid     AS [Issue ID],
                        di.patientid   AS [Patient ID],
                        p.pname        AS [Patient Name],
                        di.doctorid    AS [Doctor ID],
                        CONVERT(varchar(19), di.issuedate, 120) AS [Issue Date]
                    FROM dbo.doctor_issue di
                    JOIN dbo.patient2 p ON p.pid = di.patientid
                    ORDER BY di.issuedate DESC;";

                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);
                this.dgvIssueList.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load doctor issues: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
