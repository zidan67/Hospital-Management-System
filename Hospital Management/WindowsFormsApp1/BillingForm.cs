using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 

namespace WindowsFormsApp1
{
    public partial class BillingForm : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }
        private string PrePid { get; set; }
       
        public BillingForm( string pid = null)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PrePid = pid;
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            LoadEligiblePatients();
            this.txtBillID.Text = GenerateNextBillId();
            this.dtpBillDate.Value = DateTime.Now;

            this.txtSubTotal.Text = "0.00";
            this.txtTax.Text = "0.00";
            this.txtDiscount.Text = "0.00";
            this.txtTotalBill.Text = "0.00";
        }
        private void LoadEligiblePatients()
        {
            try
            {
                this.Sql = @"
                SELECT p.pid, p.pname
                FROM dbo.patient2 p
                LEFT JOIN dbo.bill b
                  ON b.patientid = p.pid
                 AND CAST(b.billdate AS date) = CAST(GETDATE() AS date)
                WHERE b.billid IS NULL
                ORDER BY p.pid;";

                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

                this.cmbPatient.DisplayMember = "pname";
                this.cmbPatient.ValueMember = "pid";
                this.cmbPatient.DataSource = dt;

                
                if (!string.IsNullOrEmpty(this.PrePid))
                {
                    bool found = false;
                    foreach (DataRow r in dt.Rows)
                        if (string.Equals(r["pid"].ToString(), this.PrePid, StringComparison.OrdinalIgnoreCase))
                        { found = true; break; }

                    if (!found)
                    {
                        
                        this.Sql = "SELECT pid, pname FROM dbo.patient2 WHERE pid = '" + this.PrePid + "';";
                        DataTable one = this.Da.ExecuteQueryTable(this.Sql);
                        if (one.Rows.Count == 1) dt.Rows.Add(one.Rows[0].ItemArray);
                        this.cmbPatient.DataSource = dt;
                    }

                    this.cmbPatient.SelectedValue = this.PrePid;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load patients: " + ex.Message);
            }
        }

        private string GenerateNextBillId()
        {
            
            try
            {
                this.Sql = @"SELECT ISNULL(MAX(CAST(SUBSTRING(billid, 2, 10) AS INT)), 0) AS mx FROM dbo.bill;";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);
                int n = (dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0]["mx"]) : 0;
                n++;
                return "B" + n.ToString("d3");
            }
            catch { return "B001"; }
        }
        private void RecalculateTotal()
        {
            decimal sub = 0m, tax = 0m, disc = 0m;
            decimal.TryParse(this.txtSubTotal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out sub);
            decimal.TryParse(this.txtTax.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out tax);
            decimal.TryParse(this.txtDiscount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out disc);

            decimal total = sub + tax - disc;
            this.txtTotalBill.Text = total.ToString("0.00", CultureInfo.InvariantCulture);
        }
        private void txtMoney_Changed(object sender, EventArgs e)
        {
            RecalculateTotal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cmbPatient.SelectedValue == null)
                {
                    MessageBox.Show("Select a patient first.");
                    return;
                }

                decimal tax = 0m, disc = 0m, total = 0m;
                decimal.TryParse(this.txtTax.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out tax);
                decimal.TryParse(this.txtDiscount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out disc);
                decimal.TryParse(this.txtTotalBill.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out total);

                string billDate = this.dtpBillDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                this.Sql = @"INSERT INTO dbo.bill (billid, patientid, totalbill, billdate, tax, discount)
                             VALUES ('" + this.txtBillID.Text + "', '" + this.cmbPatient.SelectedValue.ToString() + "', "
                                      + total.ToString(CultureInfo.InvariantCulture) + ", '" + billDate + "', "
                                      + tax.ToString(CultureInfo.InvariantCulture) + ", "
                                      + disc.ToString(CultureInfo.InvariantCulture) + ");";

                int count = this.Da.ExecuteUpdateQuery(this.Sql);
                if (count == 1)
                {
                    MessageBox.Show("Bill saved successfully.");
                    
                    this.txtBillID.Text = GenerateNextBillId();
                    this.txtSubTotal.Text = "0.00";
                    this.txtTax.Text = "0.00";
                    this.txtDiscount.Text = "0.00";
                    this.txtTotalBill.Text = "0.00";
                }
                else
                {
                    MessageBox.Show("Failed to save bill.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
