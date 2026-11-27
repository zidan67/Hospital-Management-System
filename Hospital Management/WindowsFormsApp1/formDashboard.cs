using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace WindowsFormsApp1
{
    public partial class formDashboard : Form
    {
        private DataAccess Da { get; set; }
        private string Sql { get; set; }

        public formDashboard()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void formDashboard_Load(object sender, EventArgs e)
        {
            LoadHospitalName();
            LoadStatistics();
            LoadRecentStaff();
            StartClock();
        }

        // 🏥 Load Hospital Name
        private void LoadHospitalName()
        {
            try
            {
                this.Sql = "SELECT HospitalName FROM SystemInfo WHERE SystemID = 1;";
                var ds = this.Da.ExecuteQuery(this.Sql);

                if (ds.Tables[0].Rows.Count > 0)
                    lblHospitalName.Text = ds.Tables[0].Rows[0]["HospitalName"].ToString();
                else
                    lblHospitalName.Text = "Hospital Management System";
            }
            catch
            {
                lblHospitalName.Text = "Hospital Management System";
            }
        }

        // 📊 Load Dashboard Stats
        private void LoadStatistics()
        {
            try
            {
                DataSet ds;

                // Total Doctors
                this.Sql = "SELECT COUNT(*) AS TotalDoctors FROM DoctorInfo;";
                ds = this.Da.ExecuteQuery(this.Sql);
                lblDoctors.Text = "Doctors: " + ds.Tables[0].Rows[0]["TotalDoctors"].ToString();

                // Total Nurses
                this.Sql = "SELECT COUNT(*) AS TotalNurses FROM Nurse;";
                ds = this.Da.ExecuteQuery(this.Sql);
                lblNurses.Text = "Nurses: " + ds.Tables[0].Rows[0]["TotalNurses"].ToString();

                // Total Clerks
                this.Sql = "SELECT COUNT(*) AS TotalClerks FROM Clerk;";
                ds = this.Da.ExecuteQuery(this.Sql);
                string clerksCount = ds.Tables[0].Rows[0]["TotalClerks"].ToString();

                // Total Admins
                this.Sql = "SELECT COUNT(*) AS TotalAdmins FROM Admin;";
                ds = this.Da.ExecuteQuery(this.Sql);
                string adminsCount = ds.Tables[0].Rows[0]["TotalAdmins"].ToString();

                lblTotalStaff.Text = $"Clerks: {clerksCount} | Admins: {adminsCount}";

                // Total Patients
                this.Sql = "SELECT COUNT(*) AS TotalPatients FROM patient2;";
                ds = this.Da.ExecuteQuery(this.Sql);
                lblPatients.Text = "Patients: " + ds.Tables[0].Rows[0]["TotalPatients"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message);
            }
        }

        // 👩‍⚕️ Load recent staff (from all roles)
        private void LoadRecentStaff()
        {
            try
            {
                this.Sql = @"
                    SELECT TOP 5 StaffID, StaffName, Role, Phone 
                    FROM StaffInfo 
                    ORDER BY StaffID DESC;";

                var ds = this.Da.ExecuteQuery(this.Sql);
                dgvRecent.DataSource = ds.Tables[0];

                dgvRecent.ReadOnly = true;
                dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent staff: " + ex.Message);
            }
        }

        // ⏰ Real-time clock
        private void StartClock()
        {
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                lblDateTime.Text = "⏰ " + DateTime.Now.ToString("dddd, dd MMM yyyy  hh:mm:ss tt");
            };
            timer.Start();
        }

        // 📄 Export Dashboard Report
       
           private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Hospital_Dashboard_Report.doc"
                );

                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine("🏥 HOSPITAL DASHBOARD REPORT");
                    sw.WriteLine("====================================");
                    sw.WriteLine("Hospital Name: " + lblHospitalName.Text);
                    sw.WriteLine(lblTotalStaff.Text);
                    sw.WriteLine(lblDoctors.Text);
                    sw.WriteLine(lblNurses.Text);
                    sw.WriteLine(lblPatients.Text);
                    sw.WriteLine("Generated On: " + DateTime.Now.ToString("f"));
                    sw.WriteLine("\nRecent Staff List:");
                    sw.WriteLine("------------------------------------");

                    foreach (DataGridViewRow row in dgvRecent.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sw.WriteLine(
                                $"{row.Cells[0].Value} | {row.Cells[1].Value} | {row.Cells[2].Value} | {row.Cells[3].Value}"
                            );
                        }
                    }
                }

                MessageBox.Show("✅ Report exported successfully!\nSaved on Desktop as 'Hospital_Dashboard_Report.doc'");
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Export failed: " + ex.Message);
            }
        }


    }
}
