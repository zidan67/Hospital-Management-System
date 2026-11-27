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
    public partial class Dashboard : Form
    {
        formDashboard dashboard;
        formReport1 report1;
        formSettings user;
        public Dashboard() 
        {
            InitializeComponent();
        }
        bool menuExpand = false;

        private void menuTransition_Tick(object sender, EventArgs e)
        {
           
            
        }

        bool sidebarExpand = true;
        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                sidebar.Width -= 5;
                if(sidebar.Width <= 72)
                {
                    sidebarExpand = false ;
                    sidebarTransition.Stop();
        
                }
            }
            else
            {
                sidebar.Width += 5;
                if(sidebar.Width >= 252)
                {
                    sidebarExpand = true ;
                    sidebarTransition.Stop();
            

                }
            }


        }

        private void btnHam_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (dashboard == null)
            {
                dashboard = new formDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.MdiParent  = this;
                dashboard.Dock = DockStyle.Fill;
                dashboard.Show();


            }
            else
            {
                dashboard.Activate();
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
         
            dashboard = null;
        }
        private void formReport1(object sender, EventArgs e)
        {
            report1 = new formReport1();
            report1.FormClosed += Report1_FormClosed;
            report1.MdiParent = this;
            report1.Dock = DockStyle.Fill;
            report1.Show();
        }
        private void Report1_FormClosed(object sender, FormClosedEventArgs e)
        {
            report1 = null;
         
        }
        private void Settings_Click(object sender, EventArgs e)
        {
            user = new formSettings();
            user.FormClosed += User_FormClosed;
            user.MdiParent = this;
            user.Dock = DockStyle.Fill;
            user.Show();
        }
        private void User_FormClosed(object sender, FormClosedEventArgs e)
        {
            user = null;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }
    }
}