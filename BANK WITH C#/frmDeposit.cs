using Banking_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class FrmDeposit : Form
    {

        private string _accountNumber;
        private decimal _currentBalance;


        public FrmDeposit()
        {
            InitializeComponent();
            ApplyDepositControlsDesign();

        }
        public FrmDeposit(string accountNumber) : this()
        {
            _accountNumber = accountNumber;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
        
            private void frmDeposit_Load(object sender, EventArgs e)
            {
               

                // If account number was provided, auto-search
                if (!string.IsNullOrEmpty(_accountNumber))
                {
                    txtAccountNumber.Text = _accountNumber;
                    btnSearch.PerformClick();
                }
            }

            private void btnSearch_Click(object sender, EventArgs e)
            {
                try
                {
                    string accountNumber = txtAccountNumber.Text.Trim();

                

                    // Search for customer account
                    DataTable accountData = clsCustomerData.FindCustomer(accountNumber, "AccountNumber");

                    if (accountData.Rows.Count > 0)
                    {
                        DataRow account = accountData.Rows[0];

                        // Display account information
                        txtClientName.Text = $"{account["FirstName"]} {account["LastName"]}";
                        _currentBalance = Convert.ToDecimal(account["AccountBalance"]);
                        txtCurrentBalance.Text = _currentBalance.ToString("C2");

                        lblStatus.Text = "Account found. Enter deposit amount";
                        btnDeposit.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Account not found", "Search",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAccountInfo();
                        btnDeposit.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching account: " + ex.Message, "Error");
                }
            }

            private void ClearAccountInfo()
            {
                txtClientName.Text = "Not found";
                txtCurrentBalance.Text = "$0.00";
                _currentBalance = 0;
            }

            private bool ValidateDeposit()
            {
                // Validate amount
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid amount greater than zero", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus();
                    return false;
                }

                // Validate account is selected
                if (string.IsNullOrEmpty(txtAccountNumber.Text) || txtClientName.Text == "Not found")
                {
                    MessageBox.Show("Please search and select a valid account", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAccountNumber.Focus();
                    return false;
                }

                return true;
            }

            private void btnDeposit_Click(object sender, EventArgs e)
            {
                if (!ValidateDeposit())
                    return;

                try
                {
                    decimal amount = decimal.Parse(txtAmount.Text);
                    string description = txtDescription.Text.Trim();
                    string accountNumber = txtAccountNumber.Text;

                    // Get current user ID (you'll need to implement this based on your auth system)
                    int currentUserID = GetCurrentUserID();

                    bool success = clsTransactionData.ProcessDeposit(
                        accountNumber: accountNumber,
                        amount: amount,
                        description: description,
                        userID: currentUserID
                    );

                    if (success)
                    {
                        MessageBox.Show("Deposit completed successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Update balance display
                        _currentBalance += amount;
                        txtCurrentBalance.Text = _currentBalance.ToString("C2");

                        // Clear amount for new deposit
                        txtAmount.Text = "";
                        txtDescription.Text = "";

                        lblStatus.Text = "Deposit successful. Ready for next transaction";
                    }
                    else
                    {
                        MessageBox.Show("Deposit failed. Please try again.", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during deposit: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private int GetCurrentUserID()
            {
                try
                {
                    // TODO: Replace with your actual user authentication logic
                    // For now, return a default user ID
                    return 1;
                }
                catch
                {
                    MessageBox.Show("Could not get current user ID. Using default ID 1.", "Warning");
                    return 1;
                }
            }

           

            private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
            {
                // Allow only numbers and decimal point
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }

                // Allow only one decimal point
                if (e.KeyChar == '.' && ((TextBox)sender).Text.IndexOf('.') > -1)
                {
                    e.Handled = true;
                }
            }

            private void txtAmount_TextChanged(object sender, EventArgs e)
            {
                // Enable deposit button only when amount is valid
                btnDeposit.Enabled = !string.IsNullOrEmpty(txtAmount.Text) &&
                                   decimal.TryParse(txtAmount.Text, out decimal amount) &&
                                   amount > 0 &&
                                   txtClientName.Text != "Not found";
            }
        private readonly Color InputBackground = Color.FromArgb(8, 25, 46);
        private readonly Color Cyan = Color.FromArgb(0, 195, 255);
        private readonly Color WhiteText = Color.FromArgb(235, 245, 255);
        private readonly Color Blue = Color.FromArgb(0, 105, 230);
        private readonly Color Red = Color.FromArgb(210, 35, 65);

        private void ApplyDepositControlsDesign()
        {
            // Text boxes only
            StyleTextBox(txtAccountNumber);
            StyleTextBox(txtClientName);
            StyleTextBox(txtCurrentBalance);
            StyleTextBox(txtAmount);
            StyleTextBox(txtDescription);

            // Buttons only
            StyleSearchButton();
            StylePrimaryButton(btnDeposit);
            StyleCancelButton(btnCancel);
            //combobox only
            StyleClientComboBox();

        }
        private void StyleClientComboBox()
        {
            cmbClient.BackColor = Color.FromArgb(8, 25, 46);
            cmbClient.ForeColor = Color.White;
            cmbClient.Font = new Font("Segoe UI", 10F);
            cmbClient.FlatStyle = FlatStyle.Flat;
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void StyleTextBox(TextBox txt)
        {
            txt.BackColor = InputBackground;
            txt.ForeColor = WhiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);
        }

        private void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Cyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 80, 160);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 55, 120);

            btn.BackColor = Blue;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleCancelButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 65, 90);
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(75, 15, 30);

            btn.BackColor = Color.FromArgb(35, 12, 28);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }
        private void StyleSearchButton()
        {
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.BorderColor =
                Color.FromArgb(0, 195, 255);

            btnSearch.BackColor = Color.FromArgb(0, 105, 230);
            btnSearch.ForeColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.UseVisualStyleBackColor = false;

            btnSearch.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 145, 245);

            btnSearch.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 75, 170);

            btnSearch.MouseEnter += (s, e) =>
            {
                btnSearch.FlatAppearance.BorderSize = 2;
            };

            btnSearch.MouseLeave += (s, e) =>
            {
                btnSearch.FlatAppearance.BorderSize = 1;
            };
        }
    }
}
