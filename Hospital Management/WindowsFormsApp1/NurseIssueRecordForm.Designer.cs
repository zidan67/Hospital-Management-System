namespace WindowsFormsApp1
{
    partial class NurseIssueRecordForm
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
            this.dgvNurseIssueList = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNurseIssueList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNurseIssueList
            // 
            this.dgvNurseIssueList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNurseIssueList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNurseIssueList.Location = new System.Drawing.Point(0, 0);
            this.dgvNurseIssueList.Name = "dgvNurseIssueList";
            this.dgvNurseIssueList.RowHeadersWidth = 51;
            this.dgvNurseIssueList.RowTemplate.Height = 24;
            this.dgvNurseIssueList.Size = new System.Drawing.Size(800, 450);
            this.dgvNurseIssueList.TabIndex = 0;
            this.dgvNurseIssueList.DoubleClick += new System.EventHandler(this.dgvNurseIssueList_DoubleClick);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Info;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(352, 392);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // NurseIssueRecordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvNurseIssueList);
            this.Name = "NurseIssueRecordForm";
            this.Text = "NurseIssueRecordForm";
            this.Load += new System.EventHandler(this.NurseIssueRecordForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNurseIssueList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvNurseIssueList;
        private System.Windows.Forms.Button btnClose;
    }
}