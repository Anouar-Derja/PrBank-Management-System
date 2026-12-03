using BankingBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
        public frmLogin()
        {

            InitializeComponent();
            ApplyLoginDesign();
            MakePictureBoxRounded(pictureBoxBank, 20);
        }
  
            private string settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BankApp", "user.config");

           
            private void btnLogin_Click(object sender, EventArgs e)
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter both username and password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Authenticate user
                clsUser user = clsUser.Authenticate(username, password);

                if (user != null)
                {
                    // Store the current user
                    clsCurrentUser.User = user;

                    if (chkRememberMe.Checked)
                    {
                        // Save username to file
                        SaveUsername(username);
                    }
                    else
                    {
                        // Clear saved username
                        SaveUsername("");
                    }

                    // Open main menu
                    frmMainMenu mainMenu = new frmMainMenu();
                    mainMenu.Show();
                    this.Hide();
                }
                else
                {
                txtPassword.Clear();
                txtPassword.Focus();
                MessageBox.Show("Invalid username or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void frmLogin_Load(object sender, EventArgs e)
            {
            ApplyRoundedCorners(25);
            // Load saved username if it exists
            string savedUsername = LoadUsername();
                if (!string.IsNullOrEmpty(savedUsername))
                {
                    txtUsername.Text = savedUsername;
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
                    Console.WriteLine("Error saving username: " + ex.Message);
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
                    Console.WriteLine("Error loading username: " + ex.Message);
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
            txtUsername.BackColor = InputBackground;
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F);

            // Password textbox
            txtPassword.BackColor = InputBackground;
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);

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

    }
   
}
