using BankingBusiness;
using System;

using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace BANK_WITH_C_
{
    public partial class frmLogin : Form
    {
        private readonly clsUser _userService =
    new clsUser(new UserDataAdapter());
        public frmLogin()
        {

            InitializeComponent();
            ApplyLoginDesign();
            MakePictureBoxRounded(pictureBoxBank, 20);
        }
  
            private readonly string settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BankApp", "user.config");


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter both email and password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Authenticate using email and password
            clsUser user = _userService.Authenticate(email, password);

            if (user == null)
            {
                txtPassword.Clear();
                txtPassword.Focus();

                MessageBox.Show(
                    "Invalid email or password, or your account is inactive or not verified.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Store authenticated user in the current session
            clsCurrentUser.Login(user);

            // Remember email
            if (chkRememberMe.Checked)
                SaveUsername(email);
            else
                SaveUsername("");

            // Check whether the user has ONLY transaction permission.
            bool hasOnlyTransactionPermission =
                clsCurrentUser.HasPermission("CanTransaction") &&

                !clsCurrentUser.HasPermission("CanAddClient") &&
                !clsCurrentUser.HasPermission("CanManageUser") &&
                !clsCurrentUser.HasPermission("CanShowClient") &&
                !clsCurrentUser.HasPermission("CanUpdateClient") &&
                !clsCurrentUser.HasPermission("CanFindDeleteClient");

            // Open the appropriate form.
            if (hasOnlyTransactionPermission)
            {
                frmTransactionCenter transactionForm =
                    new frmTransactionCenter();

                transactionForm.FormClosed += (s, args) =>
                {
                    clsCurrentUser.Logout();
                    this.Close();
                };

                this.Hide();
                transactionForm.Show();
            }
            else
            {
                frmMainMenu mainMenu = new frmMainMenu();

                mainMenu.FormClosed += (s, args) =>
                {
                    clsCurrentUser.Logout();
                    this.Close();
                };

                this.Hide();
                mainMenu.Show();
            }
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {

            ApplyRoundedCorners(25);

            string savedEmail = LoadUsername();

            if (!string.IsNullOrEmpty(savedEmail))
            {
                txtEmail.Text = savedEmail;
                chkRememberMe.Checked = true;
            }
        }

            private void SaveUsername(string username)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
                    File.WriteAllText(settingsPath, username);
                }
                 catch (Exception ex)
                 {
                System.Diagnostics.Debug.WriteLine(
                    "Error saving username: " + ex.Message);
                 }
            }

            private string LoadUsername()
            {
                try
                {
                    if (File.Exists(settingsPath))
                    {
                        return File.ReadAllText(settingsPath);
                    }
                }
                catch (Exception ex)
                {
                  System.Diagnostics.Debug.WriteLine(
                    "Error loading username: " + ex.Message);
                 }
            return "";
            }

            private void btnCancel_Click(object sender, EventArgs e)
            {
                Application.Exit();
            }

            private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
            {
                // Allow login with Enter key in password field
                if (e.KeyChar == (char)Keys.Enter)
                {
                    btnLogin.PerformClick();
                    e.Handled = true;
                }
            }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse);

        [DllImport("user32.dll", EntryPoint = "SetWindowRgn")]
        private static extern int SetWindowRgn(
            IntPtr hWnd,
            IntPtr hRgn,
            bool bRedraw);
        

        private void ApplyRoundedCorners(int radius = 25)
        {
            IntPtr region = CreateRoundRectRgn(
                0, 0,
                Width + 1, Height + 1,
                radius, radius);

            SetWindowRgn(Handle, region, true);
        }

        private readonly Color InputBackground = Color.FromArgb(8, 32, 58);
        private readonly Color Cyan = Color.FromArgb(0, 195, 255);

        // Call after InitializeComponent()
        private void ApplyLoginDesign()
        {
            // Username textbox
            txtEmail.BackColor = InputBackground;
            txtEmail.ForeColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);


            // Password textbox
            txtPassword.BackColor = InputBackground;
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.UseSystemPasswordChar = true;

            // Login button
            StyleLoginButton(btnLogin);

            // Cancel button
            StyleCancelButton(btnCancel);
        }

        private void StyleLoginButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Cyan;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 110, 220);
            button.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 75, 170);

            button.BackColor = Color.FromArgb(0, 115, 240);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void StyleCancelButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Cyan;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(15, 48, 78);

            button.BackColor = Color.FromArgb(5, 22, 43);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
        private void MakePictureBoxRounded(PictureBox pictureBox, int radius)
        {
            Rectangle bounds = pictureBox.ClientRectangle;

            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int diameter = radius * 2;

                path.AddArc(bounds.Left, bounds.Top,
                            diameter, diameter, 180, 90);

                path.AddArc(bounds.Right - diameter, bounds.Top,
                            diameter, diameter, 270, 90);

                path.AddArc(bounds.Right - diameter,
                            bounds.Bottom - diameter,
                            diameter, diameter, 0, 90);

                path.AddArc(bounds.Left, bounds.Bottom - diameter,
                            diameter, diameter, 90, 90);

                path.CloseFigure();

                pictureBox.Region?.Dispose();
                pictureBox.Region = new Region(path);
            }
        }

      
        private void lklForgetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmForgetPassword frmForgetPassword = new FrmForgetPassword();
            frmForgetPassword.ShowDialog();
        }
    }
   
}
