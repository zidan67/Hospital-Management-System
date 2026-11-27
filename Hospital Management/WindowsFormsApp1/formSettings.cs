using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public partial class formSettings : Form
    {
      
        private DataAccess Da { get; set; }
        private string Sql { get; set; }

        public formSettings()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void formSettings_Load(object sender, EventArgs e)
        {
            LoadSystemInfo();
        }

        private void LoadSystemInfo()
        {
            this.Sql = "SELECT * FROM SystemInfo WHERE SystemID = 1;";
            var ds = this.Da.ExecuteQuery(this.Sql);

            if (ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                txtHospitalName.Text = row["HospitalName"].ToString();
                txtAddress.Text = row["Address"].ToString();
                txtPhone.Text = row["Phone"].ToString();
                txtEmail.Text = row["Email"].ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtHospitalName.Text.Trim();
                string address = txtAddress.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Hospital Name is required.");
                    return;
                }

                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Invalid email address.");
                    return;
                }

                this.Sql = $@"UPDATE SystemInfo 
              SET HospitalName = '{name}',
                  Address = '{address}',
                  Phone = '{phone}',
                  Email = '{email}'
              WHERE SystemID = 1;";

                int count = this.Da.ExecuteUpdateQuery(this.Sql);

                if (count > 0)
                    MessageBox.Show("System information updated successfully!");
                else
                    MessageBox.Show("Update failed. Please try again.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating settings: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHospitalName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        }
    }


}
