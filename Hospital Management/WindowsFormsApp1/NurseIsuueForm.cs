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
    public partial class NurseIsuueForm : Form
    {
        private DataAccess Da { get; set; }
        private string Sql { get; set; }
        private string PrePid { get; set; }

        public NurseIsuueForm(string pid = null)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PrePid = pid;
        }

        private void NurseIsuueForm_Load(object sender, EventArgs e)
        {
            this.txtIssueID.Text = GenerateNextIssueId();
            this.dtpIssueDate.Value = DateTime.Now;

            LoadEligiblePatients(); 
            LoadNurses();           
        }
        private string GenerateNextIssueId()
        {
            try
            {
                
                this.Sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(issueid,3,10) AS INT)),0) AS mx FROM dbo.nurse_issue WHERE issueid LIKE 'NI%';";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);
                int n = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["mx"]) + 1 : 1;
                return "NI" + n.ToString("d3");
            }
            catch { return "NI001"; }
        }

        private void LoadEligiblePatients()
        {
            try
            {
                
                this.Sql = @"
                    SELECT p.pid, p.pname
                    FROM dbo.patient2 p
                    WHERE NOT EXISTS (SELECT 1 FROM dbo.nurse_issue ni WHERE ni.patientid = p.pid)
                    ORDER BY p.pid;";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

                this.cmbPatient.DisplayMember = "pname";
                this.cmbPatient.ValueMember = "pid";
                this.cmbPatient.DataSource = dt;

                if (!string.IsNullOrEmpty(this.PrePid))
                    this.cmbPatient.SelectedValue = this.PrePid; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load patients: " + ex.Message);
            }
        }
        private void LoadNurses()
        {
            try
            {
                
                this.Sql = "SELECT id FROM dbo.LogIn3 WHERE id LIKE 'N%';";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

                this.cmbNurse.DisplayMember = "id";
                this.cmbNurse.ValueMember = "id";
                this.cmbNurse.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load nurses: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (this.cmbPatient.SelectedValue == null) { MessageBox.Show("Select a patient."); return; }
                if (this.cmbNurse.SelectedValue == null) { MessageBox.Show("Select a nurse."); return; }

                string pid = this.cmbPatient.SelectedValue.ToString();
                string nid = this.cmbNurse.SelectedValue.ToString();
                string when = this.dtpIssueDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                
                this.Sql = "SELECT COUNT(*) AS c FROM dbo.nurse_issue WHERE patientid = '" + pid + "';";
                int c = Convert.ToInt32(this.Da.ExecuteQueryTable(this.Sql).Rows[0]["c"]);
                if (c > 0) { MessageBox.Show("This patient is already issued to a nurse."); return; }

                
                this.Sql = @"INSERT INTO dbo.nurse_issue(issueid, patientid, nurseid, issuedate)
                             VALUES ('" + this.txtIssueID.Text + "', '" + pid + "', '" + nid + "', '" + when + "');";
                int row = this.Da.ExecuteUpdateQuery(this.Sql);

                if (row == 1)
                {
                    MessageBox.Show("Issued successfully.");
                    this.txtIssueID.Text = GenerateNextIssueId();
                    LoadEligiblePatients();
                }
                else
                {
                    MessageBox.Show("Failed to issue.");
                }
            }
            catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                
                MessageBox.Show("This patient is already issued to a nurse.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
