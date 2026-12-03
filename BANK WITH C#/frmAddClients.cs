using BANK_WITH_C_.Properties;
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
    public partial class frmAddUpdateClients : Form
    {
        private readonly clsCustomer _customerService =
       new clsCustomer(new CustomerDataAdapter());

        public frmAddUpdateClients()
        {
            InitializeComponent();

        }

        private bool ValidateInput()
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(txteFirstName.Text))
            {
                MessageBox.Show("Please enter First Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txteLastName.Text))
            {
                MessageBox.Show("Please enter Last Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }

            // Validate international phone number
         
              string phone = txtePhone.Text.Trim();

             if (string.IsNullOrWhiteSpace(phone) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(
                        phone, @"^\+[1-9]\d{7,14}$"))
             {
                    MessageBox.Show(
                        "Please enter a valid international phone number.\nExample: +14155552671",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                txtePhone.Focus();
                    return false;
              }
   

            if (string.IsNullOrWhiteSpace(txtPincode.Text) || txtPincode.Text.Length != 4 || !txtPincode.Text.All(char.IsDigit))
            {
                MessageBox.Show("Please enter a 4-digit PIN code", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPincode.Focus();
                return false;
            }

            // Validate account balance
            if (!decimal.TryParse(txtAccountSalary.Text, out decimal balance) || balance < 0)
            {
                MessageBox.Show("Please enter a valid account balance", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountSalary.Focus();
                return false;
            }

            // Validate age (at least 18 years old)

            if (dtpiDateOBirth.Value.Date>DateTime.Today.AddYears(-18))
            {
                MessageBox.Show("Client must be at least 18 years old", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpiDateOBirth.Focus();
                return false;
            }

            return true;
        }
        public static readonly Random _random = new Random();
        private string GenerateAccountNumber()
        {
            // Generate a unique account number (e.g., CHK + random digits)

            return "CHK" + _random.Next(100000, 1000000);
        }


        private void ClearForm()
        {
            txteFirstName.Clear();
            txteLastName.Clear();
            txtePhone.Clear();
            txtAccountNumber.Clear();
            txtAccountSalary.Text = "0.00";
            txtPincode.Clear();
            dtpiDateOBirth.Value = DateTime.Now.AddYears(-18);
           
            txteFirstName.Focus();
        }


        private void txtAccountBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers and decimal point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Only allow one decimal point
            if (e.KeyChar == '.' && ((TextBox)sender).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void txtPincode_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limit to 4 digits
            if (txtPincode.Text.Length >= 4 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (!ValidateInput())
                {
                    return;
                }

                // Generate a unique account number if not provided
                string accountNumber = string.IsNullOrWhiteSpace(txtAccountNumber.Text) ?
                    GenerateAccountNumber() : txtAccountNumber.Text.Trim();
                if (!decimal.TryParse(txtAccountSalary.Text, out decimal balance))
                {
                    MessageBox.Show("Invalid account balance.");
                    txtAccountSalary.Focus();
                    return;
                }
                if (clsCurrentUser.User == null)
                {
                    MessageBox.Show("Please log in before adding a customer.");
                    return;
                }
                // Create new customer
                int newCustomerID = _customerService.AddNewCustomer(
                    AccountNumber: accountNumber,
                    PinCode: txtPincode.Text,
                    FirstName: txteFirstName.Text.Trim(),
                    LastName: txteLastName.Text.Trim(),
                    Phone: txtePhone.Text.Trim(),
                    DateOfBirth: dtpiDateOBirth.Value,
                    AccountBalance: balance,
                    AccountStatus: "Active",
                    CreatedAt: DateTime.Now,
                    UserID: clsCurrentUser.User.UserID
                    );
              

                if (newCustomerID != -1)
                {
                    MessageBox.Show($"Client added successfully!\nClient ID: {newCustomerID}\nAccount Number: {accountNumber}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                  
                }
                else
                {
                    MessageBox.Show("Failed to add client. Please try again.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding client: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclear_Click_1(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void frmAddUpdateClients_Load(object sender, EventArgs e)
        {
            dtpiDateOBirth.Value = DateTime.Now.AddYears(-18); // Default to 18 years old
            txtAccountSalary.Text = "0.00";

            // TextBoxes
            StyleTextBox(txteFirstName);
            StyleTextBox(txteLastName);
            StyleTextBox(txtAccountNumber);
            StyleTextBox(txtAccountSalary);
            StyleTextBox(txtePhone);
            StyleTextBox(txtPincode);

            // DateTimePicker
            StyleDateTimePicker(dtpiDateOBirth);

            // Buttons
            StylePrimaryButton(btnAdd);
            StylePrimaryButton(btnGenerateAccountNumber);
            StyleDangerButton(btnClear);
            StyleSecondaryButton(btnExit);

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private readonly Color bgColor = Color.FromArgb(5, 20, 40);
        private readonly Color fieldColor = Color.FromArgb(4, 17, 35);
        private readonly Color neonBlue = Color.FromArgb(0, 195, 255);
        private readonly Color brightBlue = Color.FromArgb(0, 95, 255);
        private readonly Color whiteText = Color.FromArgb(230, 242, 255);
        private readonly Color placeholderColor = Color.FromArgb(145, 175, 210);
        private readonly Color redNeon = Color.FromArgb(255, 45, 85);

        // ===== TEXTBOX DESIGN =====
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null)
            {
                MessageBox.Show("A TextBox control is null. Check its name in the Designer.");
                return;
            }
            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txt.Height = 38;
        }
        // DateTimePicker — Neon Blue Design
        private void StyleDateTimePicker(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd MMMM yyyy";
            dtp.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            dtp.CalendarForeColor = Color.White;
            dtp.CalendarMonthBackground = Color.FromArgb(10, 25, 48);
            dtp.CalendarTitleBackColor = Color.FromArgb(0, 120, 255);
            dtp.CalendarTitleForeColor = Color.White;
            dtp.CalendarTrailingForeColor = Color.Gray;
            dtp.BackColor = Color.FromArgb(10, 25, 48);
            dtp.ForeColor = Color.White;
        }

        // ===== PRIMARY BUTTON DESIGN =====
        private void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;
            btn.BackColor = brightBlue;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(0, 145, 255);
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 240, 255);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = brightBlue;
                btn.FlatAppearance.BorderColor = neonBlue;
            };
        }

        // ===== DANGER / CLEAR BUTTON DESIGN =====
        private void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = redNeon;
            btn.BackColor = Color.FromArgb(55, 8, 30);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(110, 10, 40);
                btn.FlatAppearance.BorderColor = Color.FromArgb(255, 120, 145);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(55, 8, 30);
                btn.FlatAppearance.BorderColor = redNeon;
            };
        }

        // ===== SECONDARY BUTTON DESIGN =====
        private void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;
            btn.BackColor = fieldColor;
            btn.ForeColor = whiteText;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(10, 45, 80);
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 240, 255);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = fieldColor;
                btn.FlatAppearance.BorderColor = neonBlue;
            };
        }

       

        private void btnGenerateAccountNumber_Click(object sender, EventArgs e)
        {
            txtAccountNumber.ReadOnly = false;
            txtAccountNumber.Text= GenerateAccountNumber();
        }

        private void txtePhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow numbers, the plus sign, and control keys
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '+')
            {
                e.Handled = true;
            }

            // Allow + only at the beginning
            if (e.KeyChar == '+' && txtePhone.SelectionStart != 0)
            {
                e.Handled = true;
            }

            // Allow only one +
            if (e.KeyChar == '+' && txtePhone.Text.Contains("+"))
            {
                e.Handled = true;
            }
        }
    }
}

