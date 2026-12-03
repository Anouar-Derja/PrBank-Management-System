using Banking_DataAccess;
using BankingBusiness;
using System;
using System.Globalization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmWithdraw : Form
    {
        private readonly clsTransactionType _transactionService =
    new clsTransactionType(new TransactionDataAdapter());
        private readonly clsCustomer _customerService =
    new clsCustomer(new CustomerDataAdapter());
        private string _accountNumber;
        private decimal _currentBalance;
        private bool _isAccountLoaded = false;

        public frmWithdraw()
        {
            InitializeComponent();
           
            ApplyInputDesign();
            ApplyButtonDesign();
        }

        public frmWithdraw(string accountNumber) : this()
        {
            _accountNumber = accountNumber;
        }

        private void frmWithdraw_Load(object sender, EventArgs e)
        {
            

            if (!string.IsNullOrEmpty(_accountNumber))
            {
                txtAccountNumber.Text = _accountNumber;
                btnSearch.PerformClick();
            }
        }
        private void UpdateWithdrawButtonState()
        {
            bool amountValid = decimal.TryParse(
                txtAmount.Text.Trim(),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal amount)
                && amount > 0
                && amount == decimal.Round(amount, 2);

            bool sufficientFunds =
                amountValid && amount <= _currentBalance;

            bool withinLimit =
                amountValid && amount <= 10000m;

            btnWithdraw.Enabled =
                _isAccountLoaded &&
                sufficientFunds &&
                withinLimit;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Clear previously loaded account information.
            ClearAccountInfo();

            string accountNumber = txtAccountNumber.Text.Trim();
           
          
                if (string.IsNullOrWhiteSpace(accountNumber))
                {
                    MessageBox.Show(
                        "Please enter an account number.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtAccountNumber.Focus();
                    return;
                }
            try
            {
                // Search through the Business layer.
                DataTable accountData =
                           _customerService.FindCustomer(accountNumber, "AccountNumber");

                // Check whether the account exists.
                if (accountData == null || accountData.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Account not found.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // Get the customer's information.
                DataRow account = accountData.Rows[0];

                // Display customer information.
                txtClientName.Text =
                    $"{account["FirstName"]} {account["LastName"]}";

                _currentBalance =
                    Convert.ToDecimal(account["AccountBalance"]);

                txtCurrentBalance.Text =
                    _currentBalance.ToString("N2") + " MAD";

                // Mark account as successfully loaded.
                _isAccountLoaded = true;

                UpdateWithdrawButtonState();
            }
            catch (Exception ex)
            {
                   MessageBox.Show(
                   "Error searching account: " + ex.Message,
                  "Error",
                 MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void ClearAccountInfo()
        {
            _isAccountLoaded = false;

            _currentBalance = 0;

            txtClientName.Clear();
            txtCurrentBalance.Clear();

            btnWithdraw.Enabled = false;
        }


        private bool ValidateWithdrawal()
        {
            // 1. Check whether an account is loaded.
            if (!_isAccountLoaded)
            {
                MessageBox.Show(
                    "Please search and select a valid account.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAccountNumber.Focus();
                return false;
            }

            // 2. Check whether the amount is a valid decimal.
            if (!decimal.TryParse(
                txtAmount.Text.Trim(),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal amount))
            {
                MessageBox.Show(
                    "Please enter a valid withdrawal amount.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            // 3. Amount must be greater than zero.
            if (amount <= 0)
            {
                MessageBox.Show(
                    "Withdrawal amount must be greater than zero.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            // 4. Allow only two decimal places.
            if (amount != decimal.Round(amount, 2))
            {
                MessageBox.Show(
                    "Withdrawal amount cannot have more than two decimal places.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            // 5. Check available balance.
            if (amount > _currentBalance)
            {
                MessageBox.Show(
                    $"Insufficient funds. Current balance: {_currentBalance:N2} MAD",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            // 6. Check maximum withdrawal limit.
            if (amount > 10000m)
            {
                MessageBox.Show(
                    "Withdrawal amount cannot exceed 10,000 MAD.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();
                return false;
            }

            return true;
        }


        private void RefreshAccountInformation(string accountNumber)
        {
            // 1. Retrieve the latest account information
            DataTable accountData =
                _customerService.FindCustomer(accountNumber, "AccountNumber");

            // 2. Check whether the account exists
            if (accountData == null || accountData.Rows.Count == 0)
                return;

            // 3. Get the account's first row
            DataRow account = accountData.Rows[0];

            // 4. Update the balance in memory
            _currentBalance = Convert.ToDecimal(account["AccountBalance"]);

            // 5. Update the balance displayed in the form
            txtCurrentBalance.Text = _currentBalance.ToString("N2") + " $";

            // 6. Update the Withdraw button state
            UpdateWithdrawButtonState();
        }


        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            // 1. Validate the withdrawal
            if (!ValidateWithdrawal())
                return;

            // 2. Get the withdrawal information
            decimal amount = decimal.Parse(
                txtAmount.Text.Trim(),
                System.Globalization.CultureInfo.InvariantCulture);

            string accountNumber = txtAccountNumber.Text.Trim();
            string description = txtDescription.Text.Trim();

            try
            {
                // 3. Get the currently logged-in user
                int currentUserID = GetCurrentUserID();

                // 4. Ask the user to confirm
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to withdraw {amount:N2} MAD " +
                    $"from account {accountNumber}?",
                    "Confirm Withdrawal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // 5. Process the withdrawal through the Business layer
                bool success = _transactionService.ProcessWithdrawal(
                    accountNumber: accountNumber,
                    amount: amount,
                    description: description,
                    userID: currentUserID
                );

                // 6. Handle the result
                if (!success)
                {
                    MessageBox.Show(
                        "Withdrawal failed. Please try again.",
                        "Withdrawal Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }
                // 7. Refresh account information from the database
                RefreshAccountInformation(accountNumber);

                // 8. Clear input fields
                txtAmount.Clear();
                txtDescription.Clear();

                // 9. Show success
                MessageBox.Show(
                    "Withdrawal completed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error during withdrawal: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetCurrentUserID()
        {
            if (!clsCurrentUser.IsLoggedIn)
                throw new InvalidOperationException(
                    "No user is currently logged in.");

            return clsCurrentUser.User.UserID;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && ((TextBox)sender).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateWithdrawButtonState();

        }

        private void txtAccountNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch.PerformClick();
                e.Handled = true;
            }
        }
        private readonly Color DarkBackground =
        Color.FromArgb(4, 18, 38);

        private readonly Color InputBackground =
            Color.FromArgb(3, 22, 43);

        private readonly Color Cyan =
            Color.FromArgb(0, 195, 255);

        private readonly Color WhiteText =
            Color.FromArgb(235, 245, 255);

        private readonly Color MutedText =
            Color.FromArgb(145, 175, 210);

       

        // TEXTBOX DESIGN
        private void ApplyInputDesign()
        {
            StyleTextBox(txtAccountNumber);
            StyleTextBox(txtClientName);
            StyleTextBox(txtCurrentBalance);
            StyleTextBox(txtAmount);
            StyleTextBox(txtDescription);
            StyleTextBox(txtWithdrawalNumber);

            // Read-only information fields
            txtClientName.ReadOnly = true;
            txtCurrentBalance.ReadOnly = true;

            txtClientName.ForeColor = MutedText;
            txtCurrentBalance.ForeColor = MutedText;
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.BackColor = InputBackground;
            txt.ForeColor = WhiteText;

            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);

            txt.Margin = new Padding(0);
        }

        // BUTTON DESIGN
        private void ApplyButtonDesign()
        {
            StyleNeonButton(btnSearch);
            StyleNeonButton(btnWithdraw);
            StyleCancelButton(btnCancel);
        }

        private void StyleNeonButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Cyan;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 75, 165);

            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 45, 110);

            btn.BackColor = Color.FromArgb(0, 75, 190);
            btn.ForeColor = Color.White;

            btn.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        private void StyleCancelButton(Button btn)
        {
            Color red = Color.FromArgb(255, 55, 85);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = red;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(100, 15, 40);

            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(65, 8, 25);

            btn.BackColor = Color.FromArgb(45, 10, 28);
            btn.ForeColor = Color.White;

            btn.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

    }
}
