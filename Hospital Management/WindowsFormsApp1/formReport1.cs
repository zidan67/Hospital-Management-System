using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class formReport1 : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        public formReport1()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;

            // Attach shared TextBox events
            foreach (Control c in TlPnlAdd.Controls)
            {
                if (c is TextBox txt)
                {
                    txt.MouseClick += TxtBox_MouseClick;
                    txt.Leave += TxtBox_Leave;
                }
            }
        }
        private void PopulateGridView(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                dgvRoleList.DataSource = null;
                MessageBox.Show("Select a role first.");
                return;
            }

            string sql = "";
            switch (role.ToLower())
            {
                case "doctor":
                    sql = @"SELECT DoctorID, DoctorName,DPassword, DEmail, DPhone, DGender, BirthDate, Specialization, Degree FROM DoctorInfo";
                    break;
                case "nurse":
                    sql = @"SELECT NurseID, NurseName,NPassword, NEmail, NPhone, NGender, BirthDate, Ward, Shift FROM Nurse";
                    break;
                case "clerk":
                    sql = @"SELECT ClerkID, ClerkName,CPassword,CEmail, CPhone, CGender, BirthDate FROM Clerk";
                    break;
                case "admin":
                    sql = @"SELECT AdminID,APassword, AdminName, AEmail, APhone, AGender, BirthDate FROM Admin";
                    break;
                default:
                    dgvRoleList.DataSource = null;
                    MessageBox.Show("Invalid role selected.");
                    return;
            }

            DataTable dt = this.Da.ExecuteQueryTable(sql);

            if (dt == null || dt.Rows.Count == 0)
            {
                dgvRoleList.DataSource = null;
                MessageBox.Show("No data found for selected role.");
                return;
            }

            // Bind data
            dgvRoleList.AutoGenerateColumns = true;
            dgvRoleList.DataSource = dt;

            // Optional: Rename columns for better readability
            foreach (DataGridViewColumn col in dgvRoleList.Columns)
            {
                switch (col.HeaderText.ToLower())
                {
                    case "doctorid":
                    case "nurseid":
                    case "clerkid":
                    case "adminid":
                        col.HeaderText = "ID";
                        break;
                    case "doctorname":
                    case "nursename":
                    case "clerkname":
                    case "adminname":
                        col.HeaderText = "First Name";
                        break;
                    case "demail":
                    case "nemail":
                    case "cemail":
                    case "aemail":
                        col.HeaderText = "Email";
                        break;
                    case "dphone":
                    case "nphone":
                    case "cphone":
                    case "aphone":
                        col.HeaderText = "Phone";
                        break;
                    case "specialization":
                        col.HeaderText = "Specialization (Doctor)";
                        break;
                    case "degree":
                        col.HeaderText = "Degree";
                        break;
                    case "ward":
                        col.HeaderText = "Ward (Nurse)";
                        break;
                    case "shift":
                        col.HeaderText = "Shift (Nurse)";
                        break;
                    case "birthdate":
                        col.HeaderText = "Birth Date";
                        break;
                }
            }
        }

        //private void RenameGridColumns(string role)
        //{
        //    foreach (DataGridViewColumn col in dgvRoleList.Columns)
        //    {
        //        switch (col.HeaderText.ToLower())
        //        {
        //            case "doctorid":
        //            case "nurseid":
        //            case "clerkid":
        //            case "adminid":
        //                col.HeaderText = "ID";
        //                break;
        //            case "doctorname":
        //            case "nursename":
        //            case "clerkname":
        //            case "adminname":
        //                col.HeaderText = "First Name";
        //                break;
        //            case "demail":
        //            case "nemail":
        //            case "cemail":
        //            case "aemail":
        //                col.HeaderText = "Email";
        //                break;
        //            case "dphone":
        //            case "nphone":
        //            case "cphone":
        //            case "aphone":
        //                col.HeaderText = "Phone";
        //                break;
        //            case "specialization":
        //                col.HeaderText = "Specialization (Doctor)";
        //                break;
        //            case "ward":
        //                col.HeaderText = "Ward (Nurse)";
        //                break;
        //            case "shift":
        //                col.HeaderText = "Shift (Nurse)";
        //                break;
        //        }
        //    }
        //}



        // ---------------- Role selection ----------------
        private void GenerateRoleID(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                txtBoxId.Clear();
                txtBoxId.ReadOnly = true;
                return;
            }

            string prefix = "";
            string table = "";
            string column = "";

            switch (role.ToLower())
            {
                case "doctor":
                    prefix = "D";
                    table = "DoctorInfo";
                    column = "DoctorID";
                    break;
                case "nurse":
                    prefix = "N";
                    table = "Nurse";
                    column = "NurseID";
                    break;
                case "clerk":
                    prefix = "C";
                    table = "Clerk";
                    column = "ClerkID";
                    break;
                case "admin":
                    prefix = "A";
                    table = "Admin";
                    column = "AdminID";
                    break;
                default:
                    txtBoxId.Clear();
                    txtBoxId.ReadOnly = true;
                    return;
            }

            this.Sql = $@"
SELECT TOP 1 {column} 
FROM {table} 
ORDER BY TRY_CONVERT(int, SUBSTRING({column}, 2, 10)) DESC;";

            DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

            string newId;
            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0][column] == DBNull.Value)
                newId = prefix + "001";
            else
            {
                string last = dt.Rows[0][column].ToString().Trim();
                int n = 0;
                if (last.Length > 1 && int.TryParse(last.Substring(1), out n))
                    n++;
                else
                    n = 1;
                newId = prefix + n.ToString("D3");
            }

            txtBoxId.Text = newId;
            txtBoxId.ReadOnly = true;
        }



        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";

            // Generate ID automatically for selected role
            GenerateRoleID(role);

            // 🔹 Existing visibility adjustments
            lblSpecialization.Visible = true;
            txtSpecialization.Visible = true;
            lblShift.Visible = false;
            textBoxShift.Visible = false;
            lblPassword.Visible = true;
            txtPassword.Visible = true;
            lblConfirmPassword.Visible = true;
            txtConfirmPassword.Visible = true;

            switch (role.ToLower())
            {
                case "doctor":
                    lblSpecialization.Text = "Specialization";
                    lblShift.Visible = false;
                    textBoxShift.Visible = false;
                    break;
                case "nurse":
                    lblSpecialization.Text = "Ward / Shift";
                    lblShift.Visible = true;
                    textBoxShift.Visible = true;
                    break;
                case "clerk":
                case "admin":
                    lblSpecialization.Visible = false;
                    txtSpecialization.Visible = false;
                    lblShift.Visible = false;
                    textBoxShift.Visible = false;
                    break;
            }

            AdjustTableLayoutVisibility();
        }


        private void AdjustTableLayoutVisibility()
        {
            foreach (RowStyle style in TlPnlAdd.RowStyles)
                style.SizeType = SizeType.AutoSize;

            TlPnlAdd.PerformLayout();
        }

        // ---------------- Shared TextBox events ----------------
        private void TxtBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (sender is TextBox txt)
                txt.BackColor = Color.FromArgb(160, 160, 160);
        }

        private void TxtBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
                txt.BackColor = Color.White;
        }

        // ---------------- Panel animation ----------------
        private void Timer_Tick(object sender, EventArgs e)
        {
            int step = 30;
            if (PnlAdd.Width == 300)
            {
                TlPnlAdd.Visible = false;
                for (int i = 0; i < 10; i++)
                    PnlAdd.Width -= step;
            }
            else
            {
                for (int i = 0; i < 10; i++)
                    PnlAdd.Width += step;
                TlPnlAdd.Visible = true;
            }
            Timer.Stop();
        }

        private void btnPicDelete_Click(object sender, EventArgs e)
        {
            picUser.Image = picUser.ErrorImage;
        }

        private void btnPicOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
                picUser.ImageLocation = ofd.FileName;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Timer.Start();
            TLPnlTop.Enabled = true;
        }

        private void formWorkforce_Load(object sender, EventArgs e)
        {
            PnlAdd.Width = 0;
            txtBoxId.Clear();   // empty at first
            txtBoxId.ReadOnly = true;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            Timer.Start();
            TLPnlTop.Enabled = false;
        }

        // ---------------- Add/Register ----------------
        private void BtnAd_Click(object sender, EventArgs e)
        {
            string gender = radioMale.Checked ? "Male" : radioFemale.Checked ? "Female" : "";
            string role = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";

            // ---------------- Validation ----------------
            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBoxId.Text) ||
                string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(@"Data Source=192.168.0.153,1433;Initial Catalog=Db1;Persist Security Info=True;User ID=sa;Password=VeryStr0ngP@ssw0rd"))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;

                        switch (role.ToLower())
                        {
                            case "doctor":
                                cmd.CommandText = @"
INSERT INTO DoctorInfo 
(DoctorID, DoctorName, DEmail, DPhone, DGender, BirthDate, DPassword, DAdress, Specialization, Degree)
VALUES (@id, @fname, @email, @phone, @gender, @birth, @password, @address, @special, @degree)";
                                cmd.Parameters.AddWithValue("@id", txtBoxId.Text);
                                cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                                cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                                cmd.Parameters.AddWithValue("@phone", textBoxPhone.Text);
                                cmd.Parameters.AddWithValue("@gender", gender);
                                cmd.Parameters.AddWithValue("@birth", dateTimePickerBirthDate.Value);
                                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                                cmd.Parameters.AddWithValue("@address", textBoxAddress.Text);
                                cmd.Parameters.AddWithValue("@special", txtSpecialization.Text);
                                cmd.Parameters.AddWithValue("@degree", textBoxDegree.Text);
                                break;

                            case "nurse":
                                cmd.CommandText = @"
INSERT INTO Nurse 
(NurseID, NurseName, NEmail, NPhone, NGender, BirthDate, NPassword, NAdress, Ward, Shift)
VALUES (@id, @fname, @email, @phone, @gender, @birth, @password, @address, @ward, @shift)";
                                cmd.Parameters.AddWithValue("@id", txtBoxId.Text);
                                cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                                cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                                cmd.Parameters.AddWithValue("@phone", textBoxPhone.Text);
                                cmd.Parameters.AddWithValue("@gender", gender);
                                cmd.Parameters.AddWithValue("@birth", dateTimePickerBirthDate.Value);
                                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                                cmd.Parameters.AddWithValue("@address", textBoxAddress.Text);
                                cmd.Parameters.AddWithValue("@ward", txtSpecialization.Text);
                                cmd.Parameters.AddWithValue("@shift", textBoxShift.Text);
                                break;

                            case "clerk":
                                cmd.CommandText = @"
INSERT INTO Clerk 
(ClerkID, ClerkName, CEmail, CPhone, CGender, BirthDate, CPassword, CAdress)
VALUES (@id, @fname, @email, @phone, @gender, @birth, @password, @address)";
                                cmd.Parameters.AddWithValue("@id", txtBoxId.Text);
                                cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                                cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                                cmd.Parameters.AddWithValue("@phone", textBoxPhone.Text);
                                cmd.Parameters.AddWithValue("@gender", gender);
                                cmd.Parameters.AddWithValue("@birth", dateTimePickerBirthDate.Value);
                                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                                cmd.Parameters.AddWithValue("@address", textBoxAddress.Text);
                                break;

                            case "admin":
                                cmd.CommandText = @"
INSERT INTO Admin 
(AdminID, AdminName, AEmail, APhone, AGender, BirthDate, APassword, AAdress)
VALUES (@id, @fname, @email, @phone, @gender, @birth, @password, @address)";
                                cmd.Parameters.AddWithValue("@id", txtBoxId.Text);
                                cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                                cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                                cmd.Parameters.AddWithValue("@phone", textBoxPhone.Text);
                                cmd.Parameters.AddWithValue("@gender", gender);
                                cmd.Parameters.AddWithValue("@birth", dateTimePickerBirthDate.Value);
                                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                                cmd.Parameters.AddWithValue("@address", textBoxAddress.Text);
                                break;

                            default:
                                MessageBox.Show("Invalid role selected.");
                                return;
                        }

                        int count = cmd.ExecuteNonQuery();
                        if (count == 1)
                        {
                            MessageBox.Show($"{role} registered successfully!");
                            ClearAll();
                        }
                        else
                        {
                            MessageBox.Show("Registration failed!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        // ---------------- Clear all fields ----------------
        private void ClearAll()
        {
            foreach (Control c in TlPnlAdd.Controls)
            {
                if (c is TextBox txt)
                    txt.Clear();
            }

            // Keep the selected role, regenerate ID
            string currentRole = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";
            GenerateRoleID(currentRole);

            radioMale.Checked = false;
            radioFemale.Checked = false;
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {

            string role = cmbRole.SelectedItem?.ToString()?.Trim();
            PopulateGridView(role);
            txtSearch.Clear();
        }

        private void dgvRoleList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                LoadRowToForm();
        }

        private void LoadRowToForm()
        {
            if (dgvRoleList.CurrentRow == null)
            {
                MessageBox.Show("Please select a row to edit.");
                return;
            }

            string role = cmbRole.SelectedItem?.ToString()?.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(role)) return;

            DataGridViewRow row = dgvRoleList.CurrentRow;

            switch (role)
            {
                case "doctor":
                    txtBoxId.Text = row.Cells["DoctorID"].Value.ToString();
                    textBoxFirstName.Text = row.Cells["DoctorName"].Value.ToString();
                    textBoxEmail.Text = row.Cells["DEmail"].Value.ToString();
                    textBoxPhone.Text = row.Cells["DPhone"].Value.ToString();
                    txtSpecialization.Text = row.Cells["Specialization"].Value.ToString();
                    textBoxDegree.Text = row.Cells["Degree"].Value.ToString();
                    txtPassword.Text = row.Cells["DPassword"].Value.ToString();
                    break;

                case "nurse":
                    txtBoxId.Text = row.Cells["NurseID"].Value.ToString();
                    textBoxFirstName.Text = row.Cells["NurseName"].Value.ToString();
                    textBoxEmail.Text = row.Cells["NEmail"].Value.ToString();
                    textBoxPhone.Text = row.Cells["NPhone"].Value.ToString();
                    txtSpecialization.Text = row.Cells["Ward"].Value.ToString();
                    textBoxShift.Text = row.Cells["Shift"].Value.ToString();
                    txtPassword.Text = row.Cells["NPassword"].Value.ToString();
                    break;

                case "clerk":
                    txtBoxId.Text = row.Cells["ClerkID"].Value.ToString();
                    textBoxFirstName.Text = row.Cells["ClerkName"].Value.ToString();
                    textBoxEmail.Text = row.Cells["CEmail"].Value.ToString();
                    textBoxPhone.Text = row.Cells["CPhone"].Value.ToString();
                    txtPassword.Text = row.Cells["CPassword"].Value.ToString();
                    break;

                case "admin":
                    txtBoxId.Text = row.Cells["AdminID"].Value.ToString();
                    textBoxFirstName.Text = row.Cells["AdminName"].Value.ToString();
                    textBoxEmail.Text = row.Cells["AEmail"].Value.ToString();
                    textBoxPhone.Text = row.Cells["APhone"].Value.ToString();
                    txtPassword.Text = row.Cells["APassword"].Value.ToString();
                    break;
            }

            // Make ID readonly (don’t allow changing)
            txtBoxId.ReadOnly = true;

            // Make panel visible for editing
            Timer.Start();
            TLPnlTop.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                string role = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show("Please select a role first.");
                    return;
                }

                if (dgvRoleList.CurrentRow == null)
                {
                    MessageBox.Show("Please select a row to edit.");
                    return;
                }

                string gender = radioMale.Checked ? "Male" : radioFemale.Checked ? "Female" : "";

                string sql = "";
                switch (role.ToLower())
                {
                    case "doctor":
                        sql = @"UPDATE DoctorInfo 
                        SET DoctorName=@fname, DEmail=@email, DPhone=@phone, 
                            DGender=@gender, BirthDate=@birth, DPassword=@password, 
                            DAdress=@address, Specialization=@special, Degree=@degree 
                        WHERE DoctorID=@id";
                        break;

                    case "nurse":
                        sql = @"UPDATE Nurse 
                        SET NurseName=@fname, NEmail=@email, NPhone=@phone, 
                            NGender=@gender, BirthDate=@birth, NPassword=@password, 
                            NAdress=@address, Ward=@ward, Shift=@shift 
                        WHERE NurseID=@id";
                        break;

                    case "clerk":
                        sql = @"UPDATE Clerk 
                        SET ClerkName=@fname, CEmail=@email, CPhone=@phone, 
                            CGender=@gender, BirthDate=@birth, CPassword=@password, 
                            CAdress=@address 
                        WHERE ClerkID=@id";
                        break;

                    case "admin":
                        sql = @"UPDATE Admin 
                        SET AdminName=@fname, AEmail=@email, APhone=@phone, 
                            AGender=@gender, BirthDate=@birth, APassword=@password, 
                            AAdress=@address 
                        WHERE AdminID=@id";
                        break;

                    default:
                        MessageBox.Show("Invalid role selected.");
                        return;
                }

                using (var conn = new SqlConnection(@"Data Source=192.168.0.153,1433;Initial Catalog=Db1;Persist Security Info=True;User ID=sa;Password=VeryStr0ngP@ssw0rd"))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        // Common fields
                        cmd.Parameters.AddWithValue("@id", txtBoxId.Text);
                        cmd.Parameters.AddWithValue("@fname", textBoxFirstName.Text);
                        cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
                        cmd.Parameters.AddWithValue("@phone", textBoxPhone.Text);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@birth", dateTimePickerBirthDate.Value);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@address", textBoxAddress.Text);

                        // Role-specific fields
                        if (role.ToLower() == "doctor")
                        {
                            cmd.Parameters.AddWithValue("@special", txtSpecialization.Text);
                            cmd.Parameters.AddWithValue("@degree", textBoxDegree.Text);
                        }
                        else if (role.ToLower() == "nurse")
                        {
                            cmd.Parameters.AddWithValue("@ward", txtSpecialization.Text);
                            cmd.Parameters.AddWithValue("@shift", textBoxShift.Text);
                        }

                        int count = cmd.ExecuteNonQuery();
                        if (count == 1)
                        {
                            MessageBox.Show($"{role} record updated successfully ✅");
                            PopulateGridView(role);
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Please check your inputs.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string role = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show("Please select a role first.");
                    return;
                }

                if (dgvRoleList.CurrentRow == null)
                {
                    MessageBox.Show("Please select a row to delete.");
                    return;
                }

                string id = txtBoxId.Text.Trim();
                if (string.IsNullOrWhiteSpace(id))
                {
                    MessageBox.Show("No record selected to delete.");
                    return;
                }

                // Confirm delete
                DialogResult dr = MessageBox.Show($"Are you sure you want to delete {role} ID: {id}?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);
                if (dr != DialogResult.Yes)
                    return;

                string sql = "";
                switch (role.ToLower())
                {
                    case "doctor":
                        sql = "DELETE FROM DoctorInfo WHERE DoctorID = @id";
                        break;
                    case "nurse":
                        sql = "DELETE FROM Nurse WHERE NurseID = @id";
                        break;
                    case "clerk":
                        sql = "DELETE FROM Clerk WHERE ClerkID = @id";
                        break;
                    case "admin":
                        sql = "DELETE FROM Admin WHERE AdminID = @id";
                        break;
                    default:
                        MessageBox.Show("Invalid role selected.");
                        return;
                }

                using (var conn = new SqlConnection(@"Data Source=192.168.0.153,1433;Initial Catalog=Db1;Persist Security Info=True;User ID=sa;Password=VeryStr0ngP@ssw0rd"))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        int count = cmd.ExecuteNonQuery();

                        if (count == 1)
                        {
                            MessageBox.Show($"{role} record deleted successfully 🗑️");
                            PopulateGridView(role);
                            ClearAll();
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Record not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
        private void picSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string role = cmbRole.SelectedItem?.ToString()?.Trim() ?? "";
                string keyword = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show("Please select a role first.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(keyword))
                {
                    MessageBox.Show("Please enter an ID or Name to search.");
                    return;
                }

                string sql = "";
                switch (role.ToLower())
                {
                    case "doctor":
                        sql = @"SELECT * FROM DoctorInfo 
                        WHERE DoctorID LIKE @keyword OR DoctorName LIKE @keyword";
                        break;
                    case "nurse":
                        sql = @"SELECT * FROM Nurse 
                        WHERE NurseID LIKE @keyword OR NurseName LIKE @keyword";
                        break;
                    case "clerk":
                        sql = @"SELECT * FROM Clerk 
                        WHERE ClerkID LIKE @keyword OR ClerkName LIKE @keyword";
                        break;
                    case "admin":
                        sql = @"SELECT * FROM Admin 
                        WHERE AdminID LIKE @keyword OR AdminName LIKE @keyword";
                        break;
                    default:
                        MessageBox.Show("Invalid role selected.");
                        return;
                }

                using (var conn = new SqlConnection(@"Data Source=192.168.0.153,1433;Initial Catalog=Db1;Persist Security Info=True;User ID=sa;Password=VeryStr0ngP@ssw0rd"))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dgvRoleList.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("No records found!");
                            dgvRoleList.DataSource = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }

}