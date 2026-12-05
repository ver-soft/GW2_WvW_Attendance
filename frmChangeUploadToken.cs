using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GW2_WvW_Attendance_Uploader
{
    public partial class frmChangeUploadToken : Form
    {
        public frmChangeUploadToken()
        {
            InitializeComponent();
        }

        public void SetUploadToken(string uploadToken)
        {
            this.txtUploadToken.Text = uploadToken;
        }

        public string GetUploadToken()
        {
            return this.txtUploadToken.Text;
        }

        private void cmdOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtUploadToken_TextChanged(object sender, EventArgs e)
        {
            cmdOk.Enabled = !string.IsNullOrWhiteSpace(txtUploadToken.Text);
        }
    }
}
