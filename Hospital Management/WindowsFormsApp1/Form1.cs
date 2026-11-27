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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            DataAccess da = new DataAccess();
            DataSet ds = null;

            // 🔹 1️⃣ Determine table & columns by ID prefix
            char prefix = char.ToUpperInvariant(username[0]);
            string sql = "";
            string role = "";

            switch (prefix)
            {
                case 'D':
                    sql = $"SELECT DoctorID FROM DoctorInfo WHERE DoctorID='{username}' AND DPassword='{password}'";
                    role = "Doctor";
                    break;
                case 'N':
                    sql = $"SELECT NurseID FROM Nurse WHERE NurseID='{username}' AND NPassword='{password}'";
                    role = "Nurse";
                    break;
                case 'A':
                    sql = $"SELECT id FROM LogIn3 WHERE id='{username}' AND password='{password}'";
                    role = "Admin";
                    break;
                case 'C':
                    sql = $"SELECT ClerkID FROM Clerk WHERE ClerkID='{username}' AND CPassword='{password}'";
                    role = "Clerk";
                    break;
                default:
                    MessageBox.Show("Invalid ID format. (Use D001, N001, A001, C001)");
                    return;
            }

            // 🔹 2️⃣ Run query
            ds = da.ExecuteQuery(sql);

            // 🔹 3️⃣ Validate login
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count == 1)
            {
                MessageBox.Show($"{role} Login successful!");

                // Open correct dashboard
                switch (role)
                {
                    case "Doctor":
                        new DoctorFirstPage().Show();
                        break;
                    case "Nurse":
                        new NurseFirstPage().Show();
                        break;
                    case "Admin":
                        new Dashboard().Show();
                        break;
                    case "Clerk":
                        new ClerkFirstPage().Show();
                        break;
                }
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }


    }
        
}
