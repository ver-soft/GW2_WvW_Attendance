using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GW2_WvW_Attendance_Uploader
{
    public partial class frmLoading : Form
    {
        public frmLoading()
        {
            InitializeComponent();
        }

        private void frmLoading_Load(object sender, EventArgs e)
        {
            lblTitle.Parent = picLoading;
            lblStatus.Parent = picLoading;
            lblTitle.BackColor = Color.FromArgb(128, 0, 0, 0);//.BackColor = Color.Transparent;
            lblStatus.BackColor = Color.FromArgb(128, 0, 0, 0);//.BackColor = Color.Transparent;
        }

        public void UpdateStatus(string status)
        {
            lblStatus.Text = status;
            lblStatus.Refresh();
            Application.DoEvents(); // Allow the UI to update
        }
    }
}
