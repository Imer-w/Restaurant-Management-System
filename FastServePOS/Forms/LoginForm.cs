using System;
using System.Windows.Forms;
using FastServePOS.Helpers;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class LoginForm : BaseForm
    {
        private readonly AuthService _authService;

        public LoginForm(AuthService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var session = _authService.LoginWithPassword(txtUsername.Text.Trim(), txtPassword.Text);
                if (session == null)
                {
                    ShowError("Invalid username or password.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnPinLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var session = _authService.LoginWithPin(txtUsername.Text.Trim(), txtPin.Text.Trim());
                if (session == null)
                {
                    ShowError("Invalid username or PIN.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnRfidLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var session = _authService.LoginWithRfid(txtRfid.Text.Trim());
                if (session == null)
                {
                    ShowError("RFID card not recognized.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
