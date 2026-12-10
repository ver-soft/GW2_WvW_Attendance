namespace GW2_WvW_Attendance_Uploader
{
    public partial class frmChangeUploadToken : Form
    {
        public frmChangeUploadToken()
        {
            InitializeComponent();
        }

        #region Get / Set functions

        /// <summary>
        /// Set the upload token after the form is loaded
        /// </summary>
        /// <param name="uploadToken"></param>
        public void SetUploadToken(string uploadToken)
        {
            this.txtUploadToken.Text = uploadToken;
        }

        /// <summary>
        /// Allow the caller to get the upload token after OK is selected and the toke is validated
        /// </summary>
        /// <returns></returns>
        public string GetUploadToken()
        {
            return this.txtUploadToken.Text;
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// OK handler. It only proceeds to close if the token is in fact valid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void cmdOk_Click(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show($"Token validation failed. Check logs for more information.{Environment.NewLine}{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtUploadToken.BackColor = Color.MistyRose;
                this.txtUploadToken.Focus();
            }
        }

        /// <summary>
        /// Cancels out and updates nothing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Only enable OK if the text is not blank
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtUploadToken_TextChanged(object sender, EventArgs e)
        {
            cmdOk.Enabled = !string.IsNullOrWhiteSpace(txtUploadToken.Text);
        }

        #endregion
    }
}
