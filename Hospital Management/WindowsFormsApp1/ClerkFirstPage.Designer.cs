namespace WindowsFormsApp1
{
    partial class ClerkFirstPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClerkFirstPage));
            this.lblPId = new System.Windows.Forms.Label();
            this.txtPID = new System.Windows.Forms.TextBox();
            this.lblPName = new System.Windows.Forms.Label();
            this.lblPAge = new System.Windows.Forms.Label();
            this.lblPGender = new System.Windows.Forms.Label();
            this.lblPContract = new System.Windows.Forms.Label();
            this.txtPName = new System.Windows.Forms.TextBox();
            this.txtPAge = new System.Windows.Forms.TextBox();
            this.txtPContract = new System.Windows.Forms.TextBox();
            this.cmbPGender = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbPType = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnDlt = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvPatientList = new System.Windows.Forms.DataGridView();
            this.pid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pcontract = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ptype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnShowDetails = new System.Windows.Forms.Button();
            this.btnBill = new System.Windows.Forms.Button();
            this.btnRecord = new System.Windows.Forms.Button();
            this.btnIssueDoctor = new System.Windows.Forms.Button();
            this.btnIssueRecords = new System.Windows.Forms.Button();
            this.btnIssueNurse = new System.Windows.Forms.Button();
            this.btnNurseIssueRecords = new System.Windows.Forms.Button();
            this.top_panel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.billContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBillContainer = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DoctorContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnDoctorOP = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.NurseContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnNurseContainer = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.billTransition = new System.Windows.Forms.Timer(this.components);
            this.DoctorTransition = new System.Windows.Forms.Timer(this.components);
            this.NurseTransition = new System.Windows.Forms.Timer(this.components);
            this.sidebarTransition = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientList)).BeginInit();
            this.top_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.sidebar.SuspendLayout();
            this.billContainer.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.DoctorContainer.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.NurseContainer.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel9.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPId
            // 
            this.lblPId.AutoSize = true;
            this.lblPId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPId.Location = new System.Drawing.Point(135, 71);
            this.lblPId.Name = "lblPId";
            this.lblPId.Size = new System.Drawing.Size(105, 20);
            this.lblPId.TabIndex = 0;
            this.lblPId.Text = "Patient ID :";
            // 
            // txtPID
            // 
            this.txtPID.Location = new System.Drawing.Point(308, 69);
            this.txtPID.Name = "txtPID";
            this.txtPID.Size = new System.Drawing.Size(160, 22);
            this.txtPID.TabIndex = 1;
            // 
            // lblPName
            // 
            this.lblPName.AutoSize = true;
            this.lblPName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPName.Location = new System.Drawing.Point(135, 117);
            this.lblPName.Name = "lblPName";
            this.lblPName.Size = new System.Drawing.Size(134, 20);
            this.lblPName.TabIndex = 2;
            this.lblPName.Text = "Patient Name :";
            // 
            // lblPAge
            // 
            this.lblPAge.AutoSize = true;
            this.lblPAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPAge.Location = new System.Drawing.Point(135, 163);
            this.lblPAge.Name = "lblPAge";
            this.lblPAge.Size = new System.Drawing.Size(118, 20);
            this.lblPAge.TabIndex = 3;
            this.lblPAge.Text = "Patient Age :";
            // 
            // lblPGender
            // 
            this.lblPGender.AutoSize = true;
            this.lblPGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPGender.Location = new System.Drawing.Point(135, 206);
            this.lblPGender.Name = "lblPGender";
            this.lblPGender.Size = new System.Drawing.Size(147, 20);
            this.lblPGender.TabIndex = 4;
            this.lblPGender.Text = "Patient Gender :";
            // 
            // lblPContract
            // 
            this.lblPContract.AutoSize = true;
            this.lblPContract.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPContract.Location = new System.Drawing.Point(135, 250);
            this.lblPContract.Name = "lblPContract";
            this.lblPContract.Size = new System.Drawing.Size(151, 20);
            this.lblPContract.TabIndex = 5;
            this.lblPContract.Text = "Patient Contact :";
            // 
            // txtPName
            // 
            this.txtPName.Location = new System.Drawing.Point(308, 117);
            this.txtPName.Name = "txtPName";
            this.txtPName.Size = new System.Drawing.Size(160, 22);
            this.txtPName.TabIndex = 6;
            // 
            // txtPAge
            // 
            this.txtPAge.Location = new System.Drawing.Point(308, 163);
            this.txtPAge.Name = "txtPAge";
            this.txtPAge.Size = new System.Drawing.Size(160, 22);
            this.txtPAge.TabIndex = 7;
            // 
            // txtPContract
            // 
            this.txtPContract.Location = new System.Drawing.Point(308, 250);
            this.txtPContract.Name = "txtPContract";
            this.txtPContract.Size = new System.Drawing.Size(160, 22);
            this.txtPContract.TabIndex = 9;
            // 
            // cmbPGender
            // 
            this.cmbPGender.FormattingEnabled = true;
            this.cmbPGender.Items.AddRange(new object[] {
            "male",
            "female"});
            this.cmbPGender.Location = new System.Drawing.Point(308, 202);
            this.cmbPGender.Name = "cmbPGender";
            this.cmbPGender.Size = new System.Drawing.Size(160, 24);
            this.cmbPGender.TabIndex = 10;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(135, 289);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(61, 20);
            this.lblType.TabIndex = 11;
            this.lblType.Text = "Type :";
            // 
            // cmbPType
            // 
            this.cmbPType.FormattingEnabled = true;
            this.cmbPType.Items.AddRange(new object[] {
            "regular",
            "irregular",
            "premium",
            "membership"});
            this.cmbPType.Location = new System.Drawing.Point(308, 289);
            this.cmbPType.Name = "cmbPType";
            this.cmbPType.Size = new System.Drawing.Size(160, 24);
            this.cmbPType.TabIndex = 12;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(165, 361);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 32);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.Location = new System.Drawing.Point(308, 361);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(95, 32);
            this.btnLogOut.TabIndex = 14;
            this.btnLogOut.Text = "LogOut";
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnDlt
            // 
            this.btnDlt.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDlt.Location = new System.Drawing.Point(165, 432);
            this.btnDlt.Name = "btnDlt";
            this.btnDlt.Size = new System.Drawing.Size(95, 32);
            this.btnDlt.TabIndex = 15;
            this.btnDlt.Text = "Delete";
            this.btnDlt.UseVisualStyleBackColor = false;
            this.btnDlt.Click += new System.EventHandler(this.btnDlt_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(308, 432);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 32);
            this.btnClear.TabIndex = 16;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvPatientList
            // 
            this.dgvPatientList.AllowUserToAddRows = false;
            this.dgvPatientList.AllowUserToDeleteRows = false;
            this.dgvPatientList.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvPatientList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatientList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.pid,
            this.pname,
            this.PAge,
            this.pcontract,
            this.PGender,
            this.ptype});
            this.dgvPatientList.Location = new System.Drawing.Point(490, 71);
            this.dgvPatientList.Name = "dgvPatientList";
            this.dgvPatientList.ReadOnly = true;
            this.dgvPatientList.RowHeadersWidth = 51;
            this.dgvPatientList.RowTemplate.Height = 24;
            this.dgvPatientList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatientList.Size = new System.Drawing.Size(496, 395);
            this.dgvPatientList.TabIndex = 17;
            this.dgvPatientList.DoubleClick += new System.EventHandler(this.dgvPatientList_DoubleClick);
            // 
            // pid
            // 
            this.pid.DataPropertyName = "pid";
            this.pid.HeaderText = "PID";
            this.pid.MinimumWidth = 6;
            this.pid.Name = "pid";
            this.pid.ReadOnly = true;
            this.pid.Width = 125;
            // 
            // pname
            // 
            this.pname.DataPropertyName = "pname";
            this.pname.HeaderText = "PName";
            this.pname.MinimumWidth = 6;
            this.pname.Name = "pname";
            this.pname.ReadOnly = true;
            this.pname.Width = 125;
            // 
            // PAge
            // 
            this.PAge.DataPropertyName = "page";
            this.PAge.HeaderText = "PAge";
            this.PAge.MinimumWidth = 6;
            this.PAge.Name = "PAge";
            this.PAge.ReadOnly = true;
            this.PAge.Width = 125;
            // 
            // pcontract
            // 
            this.pcontract.DataPropertyName = "pcontract";
            this.pcontract.HeaderText = "Pcontract";
            this.pcontract.MinimumWidth = 6;
            this.pcontract.Name = "pcontract";
            this.pcontract.ReadOnly = true;
            this.pcontract.Width = 125;
            // 
            // PGender
            // 
            this.PGender.DataPropertyName = "pgender";
            this.PGender.HeaderText = "PGender";
            this.PGender.MinimumWidth = 6;
            this.PGender.Name = "PGender";
            this.PGender.ReadOnly = true;
            this.PGender.Width = 125;
            // 
            // ptype
            // 
            this.ptype.DataPropertyName = "ptype";
            this.ptype.HeaderText = "PType";
            this.ptype.MinimumWidth = 6;
            this.ptype.Name = "ptype";
            this.ptype.ReadOnly = true;
            this.ptype.Width = 125;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(135, 328);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(80, 20);
            this.lblSearch.TabIndex = 18;
            this.lblSearch.Text = "Search :";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(308, 328);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(160, 22);
            this.txtSearch.TabIndex = 19;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnShowDetails
            // 
            this.btnShowDetails.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnShowDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowDetails.Location = new System.Drawing.Point(203, 484);
            this.btnShowDetails.Name = "btnShowDetails";
            this.btnShowDetails.Size = new System.Drawing.Size(150, 32);
            this.btnShowDetails.TabIndex = 20;
            this.btnShowDetails.Text = "Show Details ";
            this.btnShowDetails.UseVisualStyleBackColor = false;
            this.btnShowDetails.Click += new System.EventHandler(this.btnShowDetails_Click);
            // 
            // btnBill
            // 
            this.btnBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnBill.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBill.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnBill.Image = ((System.Drawing.Image)(resources.GetObject("btnBill.Image")));
            this.btnBill.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBill.Location = new System.Drawing.Point(-3, -5);
            this.btnBill.Name = "btnBill";
            this.btnBill.Size = new System.Drawing.Size(217, 56);
            this.btnBill.TabIndex = 21;
            this.btnBill.Text = "Make Bill";
            this.btnBill.UseVisualStyleBackColor = false;
            this.btnBill.Click += new System.EventHandler(this.btnBill_Click);
            // 
            // btnRecord
            // 
            this.btnRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecord.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnRecord.Image = ((System.Drawing.Image)(resources.GetObject("btnRecord.Image")));
            this.btnRecord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecord.Location = new System.Drawing.Point(0, -10);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(253, 68);
            this.btnRecord.TabIndex = 22;
            this.btnRecord.Text = "Bill Record";
            this.btnRecord.UseVisualStyleBackColor = false;
            this.btnRecord.Click += new System.EventHandler(this.btnRecord_Click);
            // 
            // btnIssueDoctor
            // 
            this.btnIssueDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnIssueDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIssueDoctor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueDoctor.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnIssueDoctor.Image = ((System.Drawing.Image)(resources.GetObject("btnIssueDoctor.Image")));
            this.btnIssueDoctor.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueDoctor.Location = new System.Drawing.Point(0, -8);
            this.btnIssueDoctor.Name = "btnIssueDoctor";
            this.btnIssueDoctor.Size = new System.Drawing.Size(232, 75);
            this.btnIssueDoctor.TabIndex = 23;
            this.btnIssueDoctor.Text = "Issue Doctor ";
            this.btnIssueDoctor.UseVisualStyleBackColor = false;
            this.btnIssueDoctor.Click += new System.EventHandler(this.btnIssueDoctor_Click);
            // 
            // btnIssueRecords
            // 
            this.btnIssueRecords.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnIssueRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueRecords.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnIssueRecords.Image = ((System.Drawing.Image)(resources.GetObject("btnIssueRecords.Image")));
            this.btnIssueRecords.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueRecords.Location = new System.Drawing.Point(-5, -42);
            this.btnIssueRecords.Name = "btnIssueRecords";
            this.btnIssueRecords.Size = new System.Drawing.Size(243, 149);
            this.btnIssueRecords.TabIndex = 24;
            this.btnIssueRecords.Text = "Issue Record";
            this.btnIssueRecords.UseVisualStyleBackColor = false;
            this.btnIssueRecords.Click += new System.EventHandler(this.btnIssueRecords_Click);
            // 
            // btnIssueNurse
            // 
            this.btnIssueNurse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnIssueNurse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueNurse.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIssueNurse.Image = ((System.Drawing.Image)(resources.GetObject("btnIssueNurse.Image")));
            this.btnIssueNurse.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueNurse.Location = new System.Drawing.Point(-6, -21);
            this.btnIssueNurse.Name = "btnIssueNurse";
            this.btnIssueNurse.Size = new System.Drawing.Size(249, 96);
            this.btnIssueNurse.TabIndex = 25;
            this.btnIssueNurse.Text = "Assign Nurse";
            this.btnIssueNurse.UseVisualStyleBackColor = false;
            this.btnIssueNurse.Click += new System.EventHandler(this.btnIssueNurse_Click);
            // 
            // btnNurseIssueRecords
            // 
            this.btnNurseIssueRecords.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnNurseIssueRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNurseIssueRecords.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNurseIssueRecords.Image = ((System.Drawing.Image)(resources.GetObject("btnNurseIssueRecords.Image")));
            this.btnNurseIssueRecords.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNurseIssueRecords.Location = new System.Drawing.Point(-5, -20);
            this.btnNurseIssueRecords.Name = "btnNurseIssueRecords";
            this.btnNurseIssueRecords.Size = new System.Drawing.Size(241, 96);
            this.btnNurseIssueRecords.TabIndex = 26;
            this.btnNurseIssueRecords.Text = "Assign Record";
            this.btnNurseIssueRecords.UseVisualStyleBackColor = false;
            this.btnNurseIssueRecords.Click += new System.EventHandler(this.btnNurseIssueRecords_Click);
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.top_panel.Controls.Add(this.label1);
            this.top_panel.Controls.Add(this.pictureBox1);
            this.top_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.top_panel.Location = new System.Drawing.Point(0, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(1089, 40);
            this.top_panel.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bell MT", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Info;
            this.label1.Location = new System.Drawing.Point(57, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Clerk First Page Operation";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(41, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.sidebar.Controls.Add(this.billContainer);
            this.sidebar.Controls.Add(this.DoctorContainer);
            this.sidebar.Controls.Add(this.NurseContainer);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 40);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(52, 713);
            this.sidebar.TabIndex = 2;
            // 
            // billContainer
            // 
            this.billContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.billContainer.Controls.Add(this.panel1);
            this.billContainer.Controls.Add(this.panel2);
            this.billContainer.Controls.Add(this.panel3);
            this.billContainer.Location = new System.Drawing.Point(3, 3);
            this.billContainer.Name = "billContainer";
            this.billContainer.Size = new System.Drawing.Size(217, 50);
            this.billContainer.TabIndex = 30;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnBillContainer);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(217, 46);
            this.panel1.TabIndex = 0;
            // 
            // btnBillContainer
            // 
            this.btnBillContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnBillContainer.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBillContainer.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnBillContainer.Image = ((System.Drawing.Image)(resources.GetObject("btnBillContainer.Image")));
            this.btnBillContainer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBillContainer.Location = new System.Drawing.Point(-7, -19);
            this.btnBillContainer.Name = "btnBillContainer";
            this.btnBillContainer.Size = new System.Drawing.Size(315, 84);
            this.btnBillContainer.TabIndex = 0;
            this.btnBillContainer.Text = "Bill Operation";
            this.btnBillContainer.UseVisualStyleBackColor = false;
            this.btnBillContainer.Click += new System.EventHandler(this.btnBillContainer_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnBill);
            this.panel2.Location = new System.Drawing.Point(3, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(217, 44);
            this.panel2.TabIndex = 28;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnRecord);
            this.panel3.Location = new System.Drawing.Point(3, 105);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(217, 50);
            this.panel3.TabIndex = 29;
            // 
            // DoctorContainer
            // 
            this.DoctorContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.DoctorContainer.Controls.Add(this.panel4);
            this.DoctorContainer.Controls.Add(this.panel5);
            this.DoctorContainer.Controls.Add(this.panel6);
            this.DoctorContainer.Location = new System.Drawing.Point(3, 59);
            this.DoctorContainer.Name = "DoctorContainer";
            this.DoctorContainer.Size = new System.Drawing.Size(217, 61);
            this.DoctorContainer.TabIndex = 25;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnDoctorOP);
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(217, 56);
            this.panel4.TabIndex = 1;
            // 
            // btnDoctorOP
            // 
            this.btnDoctorOP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnDoctorOP.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoctorOP.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDoctorOP.Image = ((System.Drawing.Image)(resources.GetObject("btnDoctorOP.Image")));
            this.btnDoctorOP.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctorOP.Location = new System.Drawing.Point(-11, -11);
            this.btnDoctorOP.Name = "btnDoctorOP";
            this.btnDoctorOP.Size = new System.Drawing.Size(319, 82);
            this.btnDoctorOP.TabIndex = 0;
            this.btnDoctorOP.Text = "Doctor Op.";
            this.btnDoctorOP.UseVisualStyleBackColor = false;
            this.btnDoctorOP.Click += new System.EventHandler(this.btnDoctorOP_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnIssueDoctor);
            this.panel5.Location = new System.Drawing.Point(3, 65);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(217, 57);
            this.panel5.TabIndex = 1;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.btnIssueRecords);
            this.panel6.Location = new System.Drawing.Point(3, 128);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(217, 60);
            this.panel6.TabIndex = 28;
            // 
            // NurseContainer
            // 
            this.NurseContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.NurseContainer.Controls.Add(this.panel7);
            this.NurseContainer.Controls.Add(this.panel8);
            this.NurseContainer.Controls.Add(this.panel9);
            this.NurseContainer.Location = new System.Drawing.Point(3, 126);
            this.NurseContainer.Name = "NurseContainer";
            this.NurseContainer.Size = new System.Drawing.Size(229, 60);
            this.NurseContainer.TabIndex = 27;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btnNurseContainer);
            this.panel7.Location = new System.Drawing.Point(3, 3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(217, 57);
            this.panel7.TabIndex = 28;
            // 
            // btnNurseContainer
            // 
            this.btnNurseContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnNurseContainer.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNurseContainer.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnNurseContainer.Image = ((System.Drawing.Image)(resources.GetObject("btnNurseContainer.Image")));
            this.btnNurseContainer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNurseContainer.Location = new System.Drawing.Point(-5, -12);
            this.btnNurseContainer.Name = "btnNurseContainer";
            this.btnNurseContainer.Size = new System.Drawing.Size(313, 80);
            this.btnNurseContainer.TabIndex = 0;
            this.btnNurseContainer.Text = "Nurse Op.";
            this.btnNurseContainer.UseVisualStyleBackColor = false;
            this.btnNurseContainer.Click += new System.EventHandler(this.btnNurseContainer_Click);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.btnIssueNurse);
            this.panel8.Location = new System.Drawing.Point(3, 66);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(217, 58);
            this.panel8.TabIndex = 1;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.btnNurseIssueRecords);
            this.panel9.Location = new System.Drawing.Point(3, 130);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(217, 53);
            this.panel9.TabIndex = 26;
            // 
            // billTransition
            // 
            this.billTransition.Tick += new System.EventHandler(this.billTransition_Tick);
            // 
            // DoctorTransition
            // 
            this.DoctorTransition.Tick += new System.EventHandler(this.DoctorTransition_Tick);
            // 
            // NurseTransition
            // 
            this.NurseTransition.Tick += new System.EventHandler(this.NurseTransition_Tick);
            // 
            // sidebarTransition
            // 
            this.sidebarTransition.Tick += new System.EventHandler(this.sidebarTransition_Tick);
            // 
            // ClerkFirstPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1089, 753);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.top_panel);
            this.Controls.Add(this.btnShowDetails);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.dgvPatientList);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDlt);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbPType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbPGender);
            this.Controls.Add(this.txtPContract);
            this.Controls.Add(this.txtPAge);
            this.Controls.Add(this.txtPName);
            this.Controls.Add(this.lblPContract);
            this.Controls.Add(this.lblPGender);
            this.Controls.Add(this.lblPAge);
            this.Controls.Add(this.lblPName);
            this.Controls.Add(this.txtPID);
            this.Controls.Add(this.lblPId);
            this.Name = "ClerkFirstPage";
            this.Text = "ClerkFirstPage";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientList)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.sidebar.ResumeLayout(false);
            this.billContainer.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.DoctorContainer.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.NurseContainer.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPId;
        private System.Windows.Forms.TextBox txtPID;
        private System.Windows.Forms.Label lblPName;
        private System.Windows.Forms.Label lblPAge;
        private System.Windows.Forms.Label lblPGender;
        private System.Windows.Forms.Label lblPContract;
        private System.Windows.Forms.TextBox txtPName;
        private System.Windows.Forms.TextBox txtPAge;
        private System.Windows.Forms.TextBox txtPContract;
        private System.Windows.Forms.ComboBox cmbPGender;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbPType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Button btnDlt;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvPatientList;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnShowDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn pid;
        private System.Windows.Forms.DataGridViewTextBoxColumn pname;
        private System.Windows.Forms.DataGridViewTextBoxColumn PAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn pcontract;
        private System.Windows.Forms.DataGridViewTextBoxColumn PGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn ptype;
        private System.Windows.Forms.Button btnBill;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Button btnIssueDoctor;
        private System.Windows.Forms.Button btnIssueRecords;
        private System.Windows.Forms.Button btnIssueNurse;
        private System.Windows.Forms.Button btnNurseIssueRecords;
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBillContainer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel billContainer;
        private System.Windows.Forms.Timer billTransition;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnDoctorOP;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.FlowLayoutPanel DoctorContainer;
        private System.Windows.Forms.Timer DoctorTransition;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btnNurseContainer;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.FlowLayoutPanel NurseContainer;
        private System.Windows.Forms.Timer NurseTransition;
        private System.Windows.Forms.Timer sidebarTransition;
    }
}