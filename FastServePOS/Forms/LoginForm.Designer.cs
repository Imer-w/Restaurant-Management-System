using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class LoginForm
    {
        private Panel panelCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtPin;
        private TextBox txtRfid;
        private Button btnLogin;
        private Button btnPinLogin;
        private Button btnRfidLogin;

        private void InitializeComponent()
        {
            panelCard = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtPin = new TextBox();
            txtRfid = new TextBox();
            btnLogin = UiPalette.CreatePrimaryButton("Login");
            btnPinLogin = UiPalette.CreateSecondaryButton("PIN Login");
            btnRfidLogin = UiPalette.CreateSecondaryButton("RFID / NFC Login");
            SuspendLayout();

            Text = "FastServe POS - Login";
            ClientSize = new Size(480, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Shown += LoginForm_Shown;

            panelCard.Dock = DockStyle.Fill;
            panelCard.Padding = new Padding(40);
            panelCard.BackColor = Color.White;

            lblTitle.Text = "FastServe POS";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 25);
            lblTitle.AutoSize = true;

            lblSubtitle.Text = "Professional Restaurant Management";
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(42, 60);
            lblSubtitle.AutoSize = true;

            txtUsername.Location = new Point(45, 105);
            txtUsername.Width = 380;

            txtPassword.Location = new Point(45, 145);
            txtPassword.Width = 380;
            txtPassword.PasswordChar = '*';

            txtPin.Location = new Point(45, 185);
            txtPin.Width = 180;
            txtPin.PasswordChar = '*';

            txtRfid.Location = new Point(245, 185);
            txtRfid.Width = 180;

            btnLogin.Location = new Point(45, 235);
            btnLogin.Width = 380;
            btnLogin.Click += BtnLogin_Click;

            btnPinLogin.Location = new Point(45, 285);
            btnPinLogin.Width = 180;
            btnPinLogin.Click += BtnPinLogin_Click;

            btnRfidLogin.Location = new Point(245, 285);
            btnRfidLogin.Width = 180;
            btnRfidLogin.Click += BtnRfidLogin_Click;

            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(CreateLabel("Username", 45, 88));
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(CreateLabel("Password", 45, 128));
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(CreateLabel("PIN", 45, 168));
            panelCard.Controls.Add(txtPin);
            panelCard.Controls.Add(CreateLabel("RFID / NFC", 245, 168));
            panelCard.Controls.Add(txtRfid);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(btnPinLogin);
            panelCard.Controls.Add(btnRfidLogin);

            Controls.Add(panelCard);
            ResumeLayout(false);
        }

        private static Label CreateLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(80, 80, 80) };
        }
    }
}
