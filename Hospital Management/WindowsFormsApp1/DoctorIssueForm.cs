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
    

    public partial class DoctorIssueForm : Form
    {
        private DataAccess Da { get; set; }
        private string Sql { get; set; }
        private string PrePid { get; set; }

        public DoctorIssueForm(string pid = null)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PrePid = pid;
        }

        private void DoctorIssueForm_Load(object sender, EventArgs e)
        {
            this.txtIssueID.Text = GenerateNextIssueId();
            this.dtpIssueDate.Value = DateTime.Now;

            LoadEligiblePatients(); 
            LoadDoctors();
        }
        private string GenerateNextIssueId()
        {
            try
            {
                this.Sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(issueid,2,10) AS INT)),0) AS mx FROM dbo.doctor_issue;";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);
                int n = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["mx"]) + 1 : 1;
                return "I" + n.ToString("d3"); 
            }
            catch { return "I001"; }
        }


        private void LoadEligiblePatients()
        {
            try
            {
                this.Sql = @"
                    SELECT p.pid, p.pname
                    FROM dbo.patient2 p
                    WHERE NOT EXISTS (SELECT 1 FROM dbo.doctor_issue di WHERE di.patientid = p.pid)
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

        private void LoadDoctors()
        {
            try
            {
                this.Sql = "SELECT id FROM dbo.LogIn3 WHERE id LIKE 'D%';";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

                this.cmbDoctor.DisplayMember = "id";
                this.cmbDoctor.ValueMember = "id";
                this.cmbDoctor.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load doctors: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (this.cmbPatient.SelectedValue == null) { MessageBox.Show("Select a patient."); return; }
                if (this.cmbDoctor.SelectedValue == null) { MessageBox.Show("Select a doctor."); return; }

                string pid = this.cmbPatient.SelectedValue.ToString();
                string did = this.cmbDoctor.SelectedValue.ToString();
                string dtxt = this.dtpIssueDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                
                this.Sql = "SELECT COUNT(*) AS c FROM dbo.doctor_issue WHERE patientid = '" + pid + "';";
                int c = Convert.ToInt32(this.Da.ExecuteQueryTable(this.Sql).Rows[0]["c"]);
                if (c > 0) { MessageBox.Show("This patient is already issued to a doctor."); return; }

                
                this.Sql = @"INSERT INTO dbo.doctor_issue(issueid, patientid, doctorid, issuedate)
            VALUES ('" + this.txtIssueID.Text + "', '" + pid + "', '" + did + "', '" + dtxt + "');";
                int row = this.Da.ExecuteUpdateQuery(this.Sql);

                if (row == 1)
                {
                    MessageBox.Show("Issued successfully.");
                    this.txtIssueID.Text = GenerateNextIssueId();
                    LoadEligiblePatients(); 
                }
                else MessageBox.Show("Failed to issue.");
            }
            catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                
                MessageBox.Show("This patient is already issued to a doctor.");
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
