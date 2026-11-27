using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ClerkFirstPage : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }
        public ClerkFirstPage()
        {
            InitializeComponent();
            Da = new DataAccess();
            PopulateGridView();
            GeneratePatientID();
        }

        private void PopulateGridView(string sql = "select * from patient2;")
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            this.dgvPatientList.AutoGenerateColumns = false;
            this.dgvPatientList.DataSource = this.Ds.Tables[0];
        }
        private void GeneratePatientID()
        {
            /* this.Sql = "select * from patient2 order by pid desc;";
             DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
             string id = Dt.Rows[0]["pid"].ToString();
             string[] str = id.Split('P');
             int n = Convert.ToInt32(str[1]);
             string newId = "P" + (++n).ToString("d4");
             this.txtPID.Text = newId;*/
            // Get last PID (numeric sort on the part after 'P')
            this.Sql = @"SELECT TOP 1 pid
             FROM patient2
             ORDER BY TRY_CONVERT(int, SUBSTRING(pid, 2, 10)) DESC;";

            DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

            string newId;
            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0]["pid"] == DBNull.Value)
            {
                newId = "P001";                   
            }
            else
            {
                string last = dt.Rows[0]["pid"].ToString().Trim(); 
                int n = 0;
                if (last.Length > 1 && int.TryParse(last.Substring(1), out n))
                    n++;
                else
                    n = 1;

                newId = "P" + n.ToString("D3");      
            }

            this.txtPID.Text = newId;
            this.txtPID.ReadOnly = true;

        }
        private void ClearAll()
        {
            this.txtPID.Clear();
            this.txtPID.ReadOnly = true;
            this.txtPName.Clear();
            this.txtPAge.Clear();
            this.txtPContract.Clear();
            this.cmbPGender.SelectedIndex = -1;
            this.cmbPType.SelectedIndex = -1;
            this.txtSearch.Clear();
            GeneratePatientID();
        }


        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Form1 l = new Form1();
            this.Hide();
            l.Show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Sql = "select * from patient2 where pid = '" + this.txtPID.Text + "'";
                this.Ds = this.Da.ExecuteQuery(this.Sql);
                if (this.Ds.Tables[0].Rows.Count == 1)
                {
                    /*this.Sql = @"update patient
                    set pname = '" + this.txtPName.Text + @"',
                    page = '" + this.txtPAge.Text + @"',
                    pcontract = '"+ this.txtPContract+@"'
                    pgender = '"+ this.cmbPGender +@"'
                    ptype ='"+this.cmbPType.Text+@"'
                     where pid = '" + this.txtPID.Text + "';";*/
                    this.Sql = @"update patient2
                  set pname    = '" + this.txtPName.Text + @"',
                    page     = '" + this.txtPAge.Text + @"',
                       pcontract= '" + this.txtPContract.Text + @"',
                           pgender  = '" + this.cmbPGender.Text + @"',
                         ptype    = '" + this.cmbPType.Text + @"'
                       where pid = '" + this.txtPID.Text + "';";
                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                    {
                        MessageBox.Show(this.txtPName.Text + " has been updated properly");
                    }
                    else
                    {
                        MessageBox.Show("Patient data updation failed");
                    }
                }
                else
                {
                    this.Sql = @"insert into patient2 (PID, PName, PAge, PContract, PGender, PType)
                 values ('" + this.txtPID.Text + "', '" + this.txtPName.Text + "', " + this.txtPAge.Text + ", '" + this.txtPContract.Text + "', '" + this.cmbPGender.Text + "', '" + this.cmbPType.Text + "');";


                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                    {
                        MessageBox.Show(this.txtPName.Text + " has been added properly");
                        //this.GeneratePatientID();
                    }
                    else
                    {
                        MessageBox.Show("Patient data insertion failed");
                    }
                }
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during saving the patient data\n\n" + exc.Message);
            }
        }

        private void btnDlt_Click(object sender, EventArgs e)
        {
            try
            {
                string id = this.dgvPatientList.CurrentRow.Cells["pid"].Value.ToString();
                string name = this.dgvPatientList.CurrentRow.Cells["pname"].Value.ToString();

                this.Sql = @"delete from patient2
                  where pid = '" + id + "';";
                int count = this.Da.ExecuteUpdateQuery(this.Sql);
                if (count == 1)
                {
                    MessageBox.Show(name + " has been deleted");
                }
                else
                {
                    MessageBox.Show("Patient data deletion failed");
                }
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during deletion\n" + exc.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "select * from patient2  where pname like '" + this.txtSearch.Text + "%';";
            this.PopulateGridView(this.Sql);
        }

        private void dgvPatientList_DoubleClick(object sender, EventArgs e)
        {
            if (dgvPatientList.CurrentRow != null)
            {
                try
                {
                    this.txtPID.ReadOnly = true;
                    this.txtPID.Text = dgvPatientList.CurrentRow.Cells["pid"].Value.ToString();
                    this.txtPName.Text = dgvPatientList.CurrentRow.Cells["pname"].Value?.ToString();
                    this.txtPAge.Text = dgvPatientList.CurrentRow.Cells["page"].Value?.ToString();
                    this.txtPContract.Text = dgvPatientList.CurrentRow.Cells["pcontract"].Value?.ToString();

                    this.cmbPType.Text = dgvPatientList.CurrentRow.Cells["ptype"].Value?.ToString();
                    this.cmbPGender.Text = dgvPatientList.CurrentRow.Cells["pgender"].Value?.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading student details: " + ex.Message);
                }
            }
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            this.txtSearch.Clear();
            PopulateGridView();
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            string pid = null;
            if (this.dgvPatientList.CurrentRow != null)
            {
                pid = this.dgvPatientList.CurrentRow.Cells["pid"].Value.ToString();
            }

           
            using (var f = new BillingForm(pid))
            {
                f.ShowDialog(this);
            }
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            ShowTodaySummary();
        }
        private void ShowTodaySummary()
        {
            try
            {
                var da = new DataAccess();
                string sql = @"
            SELECT 
                COUNT(*)                                         AS cnt,
                ISNULL(SUM(CAST(tax      AS decimal(18,2))),0)   AS totaltax,
                ISNULL(SUM(CAST(discount AS decimal(18,2))),0)   AS totaldisc,
                ISNULL(SUM(CAST(totalbill AS decimal(18,2))),0)  AS totalgross
            FROM dbo.bill
            WHERE CAST(billdate AS date) = CAST(GETDATE() AS date);";

                DataTable dt = da.ExecuteQueryTable(sql);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No data found for today.");
                    return;
                }

                int cnt = Convert.ToInt32(dt.Rows[0]["cnt"]);
                decimal totalTax = Convert.ToDecimal(dt.Rows[0]["totaltax"]);
                decimal totalDisc = Convert.ToDecimal(dt.Rows[0]["totaldisc"]);
                decimal gross = Convert.ToDecimal(dt.Rows[0]["totalgross"]);
                decimal net = gross;                 
                                                     

                string msg =
                    $"TODAY ({DateTime.Today:yyyy-MM-dd})\n" +
                    $"---------------------------------\n" +
                    $"Bills Issued : {cnt}\n" +
                    $"Tax Total    : {totalTax:0.##}\n" +
                    $"Discount Sum : {totalDisc:0.##}\n" +
                    $"Net Collected: {net:0.##}";

                MessageBox.Show(msg, "Daily Summary");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to compute summary: " + ex.Message);
            }
        }

        private void btnIssueDoctor_Click(object sender, EventArgs e)
        {
            string pid = null;
            if (this.dgvPatientList != null && this.dgvPatientList.CurrentRow != null)
            {
                pid = this.dgvPatientList.CurrentRow.Cells["pid"].Value?.ToString();
            }

            using (var f = new DoctorIssueForm(pid))
            {
                f.ShowDialog(this);
            }
        }

        private void btnIssueRecords_Click(object sender, EventArgs e)
        {
            using (var f = new DoctorIssueRecordForm())
            {
                f.ShowDialog(this);
            }
        }

        private void btnIssueNurse_Click(object sender, EventArgs e)
        {
            string pid = null;
            if (this.dgvPatientList != null && this.dgvPatientList.CurrentRow != null)
                pid = this.dgvPatientList.CurrentRow.Cells["pid"].Value?.ToString();

            using (var f = new NurseIsuueForm(pid))
            {
                f.ShowDialog(this);
            }
        }

        private void btnNurseIssueRecords_Click(object sender, EventArgs e)
        {

            using (var f = new NurseIssueRecordForm())
            {
                f.ShowDialog(this);
            }
        }
        bool billExpand = false;

        private void billTransition_Tick(object sender, EventArgs e)
        {
            if (billExpand == false)
            {

                billContainer.Height += 10;
                if (billContainer.Height >= 176)
                {
                    billTransition.Stop();
                    billExpand= true;
                }
            }
            else
            {
                billContainer.Height -= 10;
                if (billContainer.Height <= 50)
                {
                    billTransition.Stop();
                    billExpand = false;
                }
            }

        }

        private void btnBillContainer_Click(object sender, EventArgs e)
        {
            billTransition.Start();
        }
        bool doctorExpand = false;

        private void DoctorTransition_Tick(object sender, EventArgs e)
        {

            if (doctorExpand == false)
            {

                DoctorContainer.Height += 10;
                if (DoctorContainer.Height >= 203)
                {
                    DoctorTransition.Stop();
                    doctorExpand = true;
                }
            }
            else
            {
                DoctorContainer.Height -= 10;
                if (DoctorContainer.Height <= 61)
                {
                    DoctorTransition.Stop();
                    doctorExpand = false;
                }
            }

        }

        private void btnDoctorOP_Click(object sender, EventArgs e)
        {
            DoctorTransition.Start();
        }
        bool nurseExpand = false;
        private void NurseTransition_Tick(object sender, EventArgs e)
        {
            if (nurseExpand == false)
            {

                NurseContainer.Height += 10;
                if (NurseContainer.Height >= 192)
                {
                    NurseTransition.Stop();
                    nurseExpand = true;
                }
            }
            else
            {
                NurseContainer.Height -= 10;
                if (NurseContainer.Height <= 60)
                {
                    NurseTransition.Stop();
                    nurseExpand = false;
                }
            }

        }

        private void btnNurseContainer_Click(object sender, EventArgs e)
        {
            NurseTransition.Start();
        }

        bool sidebarExpand = false; 
        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand == false)
            {

                sidebar.Width += 10;
                if (sidebar.Width >= 220)
                {
                    sidebarTransition.Stop();
                    sidebarExpand = true;
                }
            }
            else
            {
                sidebar.Width -= 10;
                if (sidebar.Width <= 41)
                {
                    sidebarTransition.Stop();
                    sidebarExpand = false;
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }
    }
}
