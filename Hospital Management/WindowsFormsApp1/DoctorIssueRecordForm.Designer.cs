namespace WindowsFormsApp1
{
    partial class DoctorIssueRecordForm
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
            this.dgvIssueList = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvIssueList
            // 
            this.dgvIssueList.BackgroundColor = System.Drawing.Color.LightBlue;
            this.dgvIssueList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIssueList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIssueList.Location = new System.Drawing.Point(0, 0);
            this.dgvIssueList.Name = "dgvIssueList";
            this.dgvIssueList.RowHeadersWidth = 51;
            this.dgvIssueList.RowTemplate.Height = 24;
            this.dgvIssueList.Size = new System.Drawing.Size(800, 450);
            this.dgvIssueList.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Info;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(349, 403);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // DoctorIssueRecordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvIssueList);
            this.Name = "DoctorIssueRecordForm";
            this.Text = "DoctorIssueRecordForm";
            this.Load += new System.EventHandler(this.DoctorIssueRecordForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvIssueList;
        private System.Windows.Forms.Button btnClose;
    }
}