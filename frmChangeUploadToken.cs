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

        private async void cmdOk_Click(object sender, EventArgs e)
        {
            // attempt to validate the token
            UploadToken.TokenStatus validationStatus = await UploadToken.Validate(this.txtUploadToken.Text);

            if (validationStatus != UploadToken.TokenStatus.Valid)
            {
                MessageBox.Show($"Token validation failed. Check logs for more information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtUploadToken.BackColor = Color.MistyRose;
                this.txtUploadToken.Focus();
            }
            else
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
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
