using BankingBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmAddUser : Form
    {
        private readonly clsUser _userService =
    new clsUser(new UserDataAdapter());
        public frmAddUser()
        {
            InitializeComponent();
            ApplyAddUserDesign();
            txtUsername.MaxLength = 20;
            txtPassword.MaxLength = 50;
            txtEmail.MaxLength = 254;
            txtPassword.UseSystemPasswordChar = true;
        }

        private void frmAddUser_Load(object sender, EventArgs e)
        {
            // Set default permissions if needed
            chkShowClient.Checked = true; // Most users should at least be able to view clients
        }
      

        private bool ValidateUserInput()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter Email.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return false;
            }

            try
            {
                var address = new System.Net.Mail.MailAddress(email);

                if (address.Address != email)
                    throw new FormatException();
            }
            catch
            {
                MessageBox.Show("Please enter a valid Email address.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return false;
            }

            if (_userService.IsEmailExists(email))
            {
                MessageBox.Show("Email already exists. Please use another email.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
                return false;
            }
            // Check required fields
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter Username", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Password", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Validate username length
            if (username.Length <3 || username.Length>20)
            {
                MessageBox.Show("Username must be between 3 and 20 characters.", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Validate password length
            if (password.Length < 8 || password.Length > 50)
            {
                MessageBox.Show("Password must be between 8 and 50 characters.", "Validation Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Check if username already exists (for new users)
            if (_userService.IsUsernameExists(username))
            {
                MessageBox.Show("Username already exists. Please choose a different username.",
                               "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Validate that at least one permission is selected
            if (!chkAddClient.Checked && !chkManageUser.Checked && !chkShowClient.Checked &&
                !chkUpdateClient.Checked && !chkTransaction.Checked && !chkFindDeleteClient.Checked)
            {
                MessageBox.Show("Please select at least one permission for the user",
                               "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkShowClient.Focus();
                return false;
            }

            return true;
        }

        private void btneAdd_Click(object sender, EventArgs e)
        {
            // Validate input REMOVED THE DUPLICATE VALIDATION
            if (!ValidateUserInput())
                return;
            string username = txtUsername.Text.Trim();
            // Add user to database
            bool success = _userService.AddUser(
                username,
                txtEmail.Text,
                txtPassword.Text,
                chkAddClient.Checked,
                chkManageUser.Checked,
                chkShowClient.Checked,
                chkUpdateClient.Checked,
                chkTransaction.Checked,
                chkFindDeleteClient.Checked
            );

            if (success)
            {
                MessageBox.Show("User added successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(
                "Unable to add the user. Please check the information and try again.",
                  "Operation Failed",
                  MessageBoxButtons.OK,
                   MessageBoxIcon.Error);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 20, 40);
        private readonly Color neonBlue = Color.FromArgb(0, 100, 255);
        private readonly Color neonCyan = Color.FromArgb(0, 220, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);

        private void ApplyAddUserDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;

            // Textboxes
            StyleTextBox(txtUsername);
            StyleTextBox(txtPassword);
            StyleTextBox(txtEmail);

            // Permission checkboxes
            StyleCheckBox(chkAddClient);
            StyleCheckBox(chkManageUser);
            StyleCheckBox(chkShowClient);
            StyleCheckBox(chkUpdateClient);
            StyleCheckBox(chkTransaction);
            StyleCheckBox(chkFindDeleteClient);

            // Buttons
            StylePrimaryButton(btnCreateUser);
            StyleSecondaryButton(btnClear);
            StyleDangerButton(btnCancel);
            
        }
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 12F);
            txt.Height = 40;
         

            txt.Enter += (s, e) =>
            {
                txt.BackColor = Color.FromArgb(8, 35, 65);
            };

            txt.Leave += (s, e) =>
            {
                txt.BackColor = fieldColor;
            };
        }
        private void StyleCheckBox(CheckBox chk)
        {
            if (chk == null) return;

            chk.AutoSize = false;
        
            chk.FlatStyle = FlatStyle.Flat;
            chk.FlatAppearance.BorderSize = 1;
            chk.FlatAppearance.BorderColor = neonCyan;
            chk.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(8, 40, 75);
            chk.Cursor = Cursors.Hand;
            chk.Padding = new Padding(8, 0, 4, 0);
            
        }
        private void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 75, 190);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 45, 120);

            btn.BackColor = Color.FromArgb(0, 55, 175);
            btn.ForeColor = Color.White;
            
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleSecondaryButton(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 55, 90);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 35, 65);

            btn.BackColor = fieldColor;
            btn.ForeColor = neonCyan;
           
            
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleDangerButton(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = dangerRed;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(100, 10, 35);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(65, 5, 20);

            btn.BackColor = Color.FromArgb(40, 5, 22);
            btn.ForeColor = Color.White;
           
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }
        private void ClearForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            chkAddClient.Checked = false;
            chkManageUser.Checked = false;
            chkShowClient.Checked = true;
            chkUpdateClient.Checked = false;
            chkTransaction.Checked = false;
            chkFindDeleteClient.Checked = false;

            txtUsername.Focus();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }

}

