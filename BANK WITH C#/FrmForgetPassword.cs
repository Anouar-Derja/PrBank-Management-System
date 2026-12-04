using BankingBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Windows.Forms;
using static BankingBusiness.clsUser;

namespace BANK_WITH_C_
{
    public partial class FrmForgetPassword : Form
    {
        private readonly clsUser _userService =
    new clsUser(new UserDataAdapter());
        public FrmForgetPassword()
        {
            InitializeComponent();
            ApplyForgotPasswordDesign();
            ShowStep(1);
            this.FormBorderStyle = FormBorderStyle.None;
        }
        private string _email = string.Empty;
        private string _resetToken = string.Empty;
        private DateTime _otpExpiresAt;
        private System.Windows.Forms.Timer _otpTimer;
        private int _userID = -1;
        private int _otpID = -1;
        private const int OTP_VALIDITY_MINUTES = 5;

        // ===== THEME COLORS =====
        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 20, 40);
        private readonly Color neonBlue = Color.FromArgb(0, 170, 255);
        private readonly Color neonCyan = Color.FromArgb(0, 235, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color mutedText = Color.FromArgb(155, 190, 220);

        // ===== APPLY FORM DESIGN =====
        private void ApplyForgotPasswordDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;

            StyleTextBox(txtEmail);
            StyleTextBox(txtOTP);
            StyleTextBox(txtNewPassword);
            StyleTextBox(txtConfirmPassword);

            txtEmail.MaxLength = 254;
            txtOTP.MaxLength = 6;
            txtNewPassword.MaxLength = 50;
            txtConfirmPassword.MaxLength = 50;

            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            StylePrimaryButton(btnSendOTP);
            StylePrimaryButton(btnVerifyOTP);
            StylePrimaryButton(btnResetPassword);

            StyleSecondaryButton(btnResendOTP);
            StyleSecondaryButton(btnCancel);
            StyleSecondaryButton(btnExit);
        }

        // ===== TEXTBOX DESIGN =====
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);

            txt.Enter -= TextBox_Enter;
            txt.Leave -= TextBox_Leave;

            txt.Enter += TextBox_Enter;
            txt.Leave += TextBox_Leave;
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
                txt.BackColor = Color.FromArgb(8, 35, 65);
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
                txt.BackColor = fieldColor;
        }

        // ===== PRIMARY BUTTON =====
        private void StylePrimaryButton(Button btn)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 75, 160);

            btn.BackColor = Color.FromArgb(0, 55, 145);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // ===== SECONDARY BUTTON =====
        private void StyleSecondaryButton(Button btn)
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(8, 35, 65);

            btn.BackColor = fieldColor;
            btn.ForeColor = whiteText;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
        private void ShowStep(int step)
        {
            // Hide all panels
            pnlEnterEmail.Visible = false;
            pnlVerifyOTP.Visible = false;
            pnlResetPassword.Visible = false;

            // Show selected panel
            switch (step)
            {
                case 1:
                    pnlEnterEmail.Visible = true;
                    break;

                case 2:
                    pnlVerifyOTP.Visible = true;
                    break;

                case 3:
                    pnlResetPassword.Visible = true;
                    break;
            }

            // Update progress labels
            lblStep1.ForeColor = step >= 1
                ? Color.FromArgb(0, 195, 255)
                : Color.Gray;

            lblStep2.ForeColor = step >= 2
                ? Color.FromArgb(0, 195, 255)
                : Color.Gray;

            lblStep3.ForeColor = step >= 3
                ? Color.FromArgb(0, 195, 255)
                : Color.Gray;
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Validate empty fields.
            if (string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in both password fields.",
                    "Reset Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Validate password length.
            if (newPassword.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.",
                    "Reset Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNewPassword.Focus();
                return;
            }

            // Confirm passwords match.
            if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Reset Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            // Validate reset token.
            if (string.IsNullOrEmpty(_resetToken))
            {
                MessageBox.Show(
                    "Your password reset session is invalid. Please restart the process.",
                    "Reset Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ShowStep(1);
                return;
            }

            try
            {
                bool success = _userService.CompletePasswordReset(
                    _resetToken,
                    newPassword
                );

                if (success)
                {
                    MessageBox.Show(
                        "Your password has been reset successfully!",
                        "Reset Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Clear sensitive information.
                    _resetToken = string.Empty;
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();
                    txtOTP.Clear();

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Password reset failed. Your reset session may have expired.",
                        "Reset Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while resetting your password.\n" + ex.Message,
                    "Reset Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSendOTP_Click(object sender, EventArgs e)
        {

            string email = txtEmail.Text.Trim();

            // Validate email input.
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter your email address.",
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return;
            }

            try
            {
                // Find an active user with a verified email.
                DataTable userTable = _userService.GetUserByEmail(email);

                if (userTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No active account with a verified email was found.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                _userID = Convert.ToInt32(userTable.Rows[0]["UserID"]);
                _email = email;

                // Generate and save OTP.
                string otp = _userService.GenerateAndSaveOTP(_userID);

                if (string.IsNullOrEmpty(otp))
                {
                    MessageBox.Show(
                        "Unable to generate OTP. Please try again later.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Retrieve saved OTP information.
                DataTable otpTable = _userService.GetLatestOTP(_userID);

                if (otpTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Unable to retrieve OTP information.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                _otpID = Convert.ToInt32(otpTable.Rows[0]["OTPID"]);
                _otpExpiresAt = Convert.ToDateTime(
                    otpTable.Rows[0]["ExpiresAt"]);

                // DEMO ONLY: Display OTP instead of sending an email.
                MessageBox.Show(
                    $"Your verification code is: {otp}\n\n" +
                    "This code expires in 5 minutes.",
                    "Demo OTP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtOTP.Clear();
                ShowStep(2);
                txtOTP.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while generating the OTP.\n" + ex.Message,
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            string enteredOTP = txtOTP.Text.Trim();

            if (string.IsNullOrWhiteSpace(enteredOTP))
            {
                MessageBox.Show(
                    "Please enter the verification code.",
                    "Forgot Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtOTP.Focus();
                return;
            }

            OTPVerificationResult result =
                _userService.VerifyOTP(_userID, enteredOTP);

            switch (result)
            {
                case OTPVerificationResult.Success:

                    _resetToken = _userService.GenerateResetToken(_otpID);

                    if (string.IsNullOrEmpty(_resetToken))
                    {
                        MessageBox.Show(
                            "Unable to create password reset session. Please try again.",
                            "Forgot Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    MessageBox.Show(
                        "OTP verified successfully! You can now reset your password.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ShowStep(3);
                    txtNewPassword.Focus();
                    break;

                case OTPVerificationResult.Invalid:

                    MessageBox.Show(
                        "Incorrect OTP. Please try again.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtOTP.Clear();
                    txtOTP.Focus();
                    break;

                case OTPVerificationResult.Expired:

                    MessageBox.Show(
                        "Your OTP has expired. Please request a new one.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    break;

                case OTPVerificationResult.Locked:

                    MessageBox.Show(
                        "You have exceeded the maximum number of attempts. Please request a new OTP.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    break;

                default:

                    MessageBox.Show(
                        "An error occurred during OTP verification.",
                        "Forgot Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    break;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResendOTP_Click(object sender, EventArgs e)
        {
            // Invalidate the previous OTP
            bool invalidated = _userService.InvalidateUserOTPs(_userID);

            if (!invalidated)
            {
                MessageBox.Show("Could not resend OTP. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Generate and save a new OTP
            string newOTP = _userService.GenerateAndSaveOTP(_userID);

            if (string.IsNullOrEmpty(newOTP))
            {
                MessageBox.Show("Failed to generate a new OTP.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Demo: display the OTP
            MessageBox.Show($"Your new OTP is: {newOTP}",
                "OTP Resent", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
