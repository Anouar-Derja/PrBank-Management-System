using BankingBusiness;
using System;

using System.Data;

using System.Drawing;

using System.Windows.Forms;

namespace BANK_WITH_C_
{
 
   public partial class frmTransfer : Form
    {
        private readonly clsTransactionType _transactionService =
    new clsTransactionType(new TransactionDataAdapter());
        private readonly clsCustomer _customerService =
    new clsCustomer(new CustomerDataAdapter());
        private int _transactionID = -1;
            private string _originalFromAccount = "";
            private string _fromAccountNumber = string.Empty;
            private string _toAccountNumber = string.Empty;

            private decimal _myBalance = 0m;
           private decimal _recipientBalance = 0m;

           private bool _isSenderAccountLoaded = false;
           private bool _isRecipientLoaded = false;

        public frmTransfer(int transactionID) : this()
        {
                _transactionID = transactionID;
        }

        public frmTransfer()
            {
                InitializeComponent();
            ApplyTransferDesign();
        }

            private void LoadTransactionData(int transactionID)
            {
                try
                {
                    DataRow transactionData = _transactionService.GetTransactionByID(transactionID);

                    if (transactionData != null)
                    {
                        DisplayTransactionData(transactionData);
                        this.Text = $"Transfer - Transaction #{transactionData["TransactionID"]}";
                    }
                    else
                    {
                        MessageBox.Show($"Transaction ID {transactionID} not found in database!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading transaction: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void DisplayTransactionData(DataRow transactionRow)
            {
                try
                {
                    _transactionID = Convert.ToInt32(transactionRow["TransactionID"]);

                    string fromAccount = transactionRow["FromAccount"]?.ToString() ?? "";
                    string toAccount = transactionRow["ToAccount"]?.ToString() ?? "";
                    decimal amount = transactionRow["Amount"] != DBNull.Value ?
                                    Convert.ToDecimal(transactionRow["Amount"]) : 0;
                    string description = transactionRow["Description"]?.ToString() ?? "";

                    _originalFromAccount = fromAccount;

                    if (!string.IsNullOrEmpty(fromAccount))
                    {
                        SetMyAccountInfoFromDatabase(fromAccount);
                    }

                txtTransferAmount.Text = amount.ToString("F2");
                    txtDescription.Text = description;
                    txtSearchAccount.Text = toAccount;

                    lblStatus.Text = "Transaction data loaded. Search for the account you want to transfer TO.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error displaying transaction data: " + ex.Message,
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        private void SetMyAccountInfoFromDatabase(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return;

            txtMyAccount.Text = accountNumber.Trim();

            LoadSenderAccount();
        }


        private bool ValidateTransfer()
        {
            // 1. Check sender account
            if (!_isSenderAccountLoaded)
            {
                MessageBox.Show(
                    "Please load a valid sender account.",
                    "Invalid Sender",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMyAccount.Focus();
                return false;
            }

            // 2. Check recipient account
            if (!_isRecipientLoaded)
            {
                MessageBox.Show(
                    "Please search and select a valid recipient account.",
                    "Invalid Recipient",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSearchAccount.Focus();
                return false;
            }

            // 3. Prevent transferring to the same account
            if (string.Equals(
                _fromAccountNumber,
                _toAccountNumber,
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Sender and recipient accounts cannot be the same.",
                    "Invalid Transfer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // 4. Validate transfer amount
            if (!decimal.TryParse(
                txtTransferAmount.Text.Trim(),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal amount))
            {
                MessageBox.Show(
                    "Please enter a valid transfer amount.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTransferAmount.Focus();
                return false;
            }

            // 5. Amount must be greater than zero
            if (amount <= 0)
            {
                MessageBox.Show(
                    "Transfer amount must be greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTransferAmount.Focus();
                return false;
            }

            // 6. Allow a maximum of two decimal places
            if (amount != decimal.Round(amount, 2))
            {
                MessageBox.Show(
                    "Transfer amount cannot have more than two decimal places.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTransferAmount.Focus();
                return false;
            }

            // 7. Check available balance
            if (amount > _myBalance)
            {
                MessageBox.Show(
                    "Insufficient funds.\nAvailable balance: "
                    + _myBalance.ToString("N2") + " MAD",
                    "Insufficient Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTransferAmount.Focus();
                return false;
            }

            // 8. Prevent self-transfer again at validation level
            return true;
        }

        private decimal CalculateRemainingBalance()
        {
            if (!decimal.TryParse(
                txtTransferAmount.Text.Trim(),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal amount))
            {
                return _myBalance;
            }

            if (amount <= 0 || amount > _myBalance)
            {
                return _myBalance;
            }

            return _myBalance - amount;
        }

        private void UpdateTransferSummary()
        {
            // 1. Display sender account
            lblSummaryFromAccount.Text =
                _isSenderAccountLoaded
                ? _fromAccountNumber
                : "--";

            // 2. Display recipient account
            lblSummaryToAccount.Text =
                _isRecipientLoaded
                ? _toAccountNumber
                : "--";

            // 3. Read transfer amount
            bool amountValid = decimal.TryParse(
                txtTransferAmount.Text.Trim(),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal amount);

            amountValid = amountValid &&
                          amount > 0 &&
                          amount == decimal.Round(amount, 2);

            // 4. Display transfer amount
            lblSummaryAmount.Text = amountValid
                ? amount.ToString("N2") + " MAD"
                : "0.00 MAD";

            // 5. Calculate and display remaining balance
            decimal remainingBalance = CalculateRemainingBalance();

            lblRemainingBalance.Text =
                remainingBalance.ToString("N2") + " MAD";
        }
        private void UpdateAvailableBalance()
        {
            lblAvailableBalance.Text = _isSenderAccountLoaded
                ? "Available: " + _myBalance.ToString("N2") + " MAD"
                : "Available: 0.00 MAD";
        }
        private void RefreshTransferInformation()
        {
            UpdateAvailableBalance();
            UpdateTransferSummary();
        }
        private void LoadSenderAccount()
        {
            // 1. Reset sender information
            _isSenderAccountLoaded = false;
            _fromAccountNumber = string.Empty;
            _myBalance = 0m;

            txtMyName.Clear();
            txtMyBalance.Clear();

            // 2. Get the sender account number
            string accountNumber = txtMyAccount.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                MessageBox.Show(
                    "Please enter a sender account number.",
                    "Missing Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMyAccount.Focus();
                return;
            }

            try
            {
                // 3. Search through the Business layer
                DataTable accountData =
                    _customerService.FindCustomer(accountNumber, "AccountNumber");

                // 4. Check whether the account exists
                if (accountData == null || accountData.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Sender account not found.",
                        "Account Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 5. Get sender information
                DataRow account = accountData.Rows[0];

                _fromAccountNumber =
                    Convert.ToString(account["AccountNumber"]);

                _myBalance =
                    Convert.ToDecimal(account["AccountBalance"]);

                // 6. Display sender information
                txtMyName.Text =
                    $"{account["FirstName"]} {account["LastName"]}";

                txtMyBalance.Text =
                    _myBalance.ToString("N2") + " MAD";

                // 7. Mark sender account as loaded
                _isSenderAccountLoaded = true;
                ClearRecipientInformation();
                // 8. Update the transfer summary
                UpdateTransferSummary();

                RefreshTransferInformation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading sender account: " + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


       private void btntransfer_Click_1(object sender, EventArgs e)
       {

            // 1. Validate all transfer information
            if (!ValidateTransfer())
                return;

            decimal amount = decimal.Parse(
                txtTransferAmount.Text.Trim(),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture);

            // 2. Confirm the transfer
            string message =
                "Please confirm this transfer:\n\n" +
                "From Account: " + _fromAccountNumber + "\n" +
                "To Account: " + _toAccountNumber + "\n" +
                "Amount: " + amount.ToString("N2") + " MAD\n" +
                "Remaining Balance: " +
                (_myBalance - amount).ToString("N2") + " MAD\n\n" +
                "Do you want to continue?";

            DialogResult result = MessageBox.Show(
                message,
                "Confirm Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // 3. Process the transfer
            try
            {
                if (!clsCurrentUser.IsLoggedIn)
                    throw new InvalidOperationException(
                        "No employee is currently logged in.");

                string description = txtDescription.Text.Trim();

                int currentUserID = GetCurrentUserID();

                bool success = _transactionService.TransferFunds(
                    fromAccount: _fromAccountNumber,
                    toAccount: _toAccountNumber,
                    amount: amount,
                    description: description,
                    userID: currentUserID
                );

                // 4. Handle the result
                if (success)
                {
                    MessageBox.Show(
                        "Transfer completed successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Transfer failed. Please verify the account information, " +
                        "available balance, and database connection.",
                        "Transfer Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while processing the transfer:\n\n" + ex.Message,
                    "Transfer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private int GetCurrentUserID()
        {
            if (!clsCurrentUser.IsLoggedIn)
            {
                throw new InvalidOperationException(
                    "No employee is currently logged in.");
            }

            return clsCurrentUser.User.UserID;
        }

        private void frmTransfer_Load(object sender, EventArgs e)
         {
            // Check whether the employee is logged in
            if (!clsCurrentUser.IsLoggedIn)
            {
                MessageBox.Show(
                    "No employee is currently logged in.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            if (!clsCurrentUser.HasPermission("CanTransaction"))
            {
                MessageBox.Show(
                    "You do not have permission to perform transfers.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            if (_transactionID != -1)
            {
                LoadTransactionData(_transactionID);
            }
        }

            private void btnCancel_Click_1(object sender, EventArgs e)
            {
                this.Close();
            }

         

        public void SetTransferData(string fromAccount, string toAccount, decimal amount, string description)
            {
                _originalFromAccount = fromAccount;

                if (!string.IsNullOrEmpty(fromAccount))
                {
                    SetMyAccountInfoFromDatabase(fromAccount);
                }

                // Only pre-fill if values are provided
                if (amount > 0)
                {
                txtTransferAmount.Text = amount.ToString("F2");
                }

                if (!string.IsNullOrEmpty(description))
                {
                    txtDescription.Text = description;
                }

                if (!string.IsNullOrEmpty(toAccount))
                {
                    txtSearchAccount.Text = toAccount;
                }

                lblStatus.Text = "Transaction data loaded. Search for the account you want to transfer TO.";
            }


        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 20, 40);
        private readonly Color neonBlue = Color.FromArgb(0, 100, 255);
        private readonly Color neonCyan = Color.FromArgb(0, 220, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color mutedText = Color.FromArgb(135, 175, 210);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);

        private void ApplyTransferDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;

            // Search account
            StyleTextBox(txtSearchAccount);

            // From Account
            StyleTextBox(txtMyName);
            StyleTextBox(txtMyAccount);
            StyleTextBox(txtMyBalance);
            StyleTextBox(txtDescription);

            // To Account
            StyleTextBox(txtAccountClient);
            StyleTextBox(txtClientName);
            StyleTextBox(txtBalance);

            // Transfer amount
            StyleTextBox(txtTransferAmount);

            StylePrimaryButton(btnSearch);
            StyleTransferButton(btnTransfer);
            StyleDangerButton(btnCancel);
            StylePrimaryButton(btnEnter);
        }

        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 11F);
            txt.Height = 38;
            txt.UseSystemPasswordChar = false;
            txt.Margin = new Padding(3, 6, 3, 6);

            txt.Enter += (s, e) =>
            {
                if (!txt.ReadOnly)
                    txt.BackColor = Color.FromArgb(8, 35, 65);
            };

            txt.Leave += (s, e) =>
            {
                txt.BackColor = txt.ReadOnly
                    ? Color.FromArgb(12, 35, 60)
                    : fieldColor;
            };

            if (txt.ReadOnly)
                txt.BackColor = Color.FromArgb(12, 35, 60);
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
                Color.FromArgb(0, 40, 120);

            btn.BackColor = Color.FromArgb(0, 55, 175);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Height = 46;

            btn.MouseEnter += (s, e) =>
                btn.FlatAppearance.BorderColor = Color.White;

            btn.MouseLeave += (s, e) =>
                btn.FlatAppearance.BorderColor = neonCyan;
        }

        private void StyleTransferButton(Button btn)
        {
            if (btn == null) return;

            StylePrimaryButton(btn);

            btn.BackColor = Color.FromArgb(0, 65, 190);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.Height = 52;
            btn.Width = 235;
            btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 100, 230);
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
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Height = 52;
            btn.Width = 210;

            btn.MouseEnter += (s, e) =>
                btn.FlatAppearance.BorderColor = Color.FromArgb(255, 120, 140);

            btn.MouseLeave += (s, e) =>
                btn.FlatAppearance.BorderColor = dangerRed;
        }
        private void ClearRecipientInformation()
        {
            _isRecipientLoaded = false;
            _toAccountNumber = string.Empty;
            _recipientBalance = 0m;

            txtSearchAccount.Clear();
            txtClientName.Clear();
            txtAccountClient.Clear();
            txtBalance.Clear();

            RefreshTransferInformation();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Reset previous recipient information
            _isRecipientLoaded = false;
            _toAccountNumber = string.Empty;
            _recipientBalance = 0m;

            txtClientName.Clear();
            txtAccountClient.Clear();
            txtBalance.Clear();


            // 2. Get the entered account number
            string accountNumber = txtSearchAccount.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                MessageBox.Show(
                    "Please enter a recipient account number.",
                    "Missing Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSearchAccount.Focus();
                return;
            }

            try
            {
                // 3. Search through the Business layer
                DataTable accountData =
                    _customerService.FindCustomer(accountNumber, "AccountNumber");

                // 4. Check whether the account exists
                if (accountData == null || accountData.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Recipient account not found.",
                        "Account Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    
                    return;
                }

                // 5. Get recipient information
                DataRow account = accountData.Rows[0];

                string recipientAccount =
                    Convert.ToString(account["AccountNumber"]);

                // 6. Prevent transferring to the same account
                if (string.Equals(
                    recipientAccount,
                    _fromAccountNumber,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Sender and recipient accounts cannot be the same.",
                        "Invalid Transfer",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                   
                    return;
                }

                // 7. Store recipient information
                _toAccountNumber = recipientAccount;

                _recipientBalance =
                    Convert.ToDecimal(account["AccountBalance"]);

                // 8. Display recipient information
                txtClientName.Text =
                    $"{account["FirstName"]} {account["LastName"]}";

                txtAccountClient.Text = _toAccountNumber;

                txtBalance.Text =
                    _recipientBalance.ToString("N2") + " MAD";

                // 9. Mark recipient as loaded
                _isRecipientLoaded = true;

                RefreshTransferInformation();

                MessageBox.Show(
                    "Recipient account found successfully!",
                    "Account Verified",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching recipient account: " + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtTransferAmount_TextChanged(object sender, EventArgs e)
        {
            RefreshTransferInformation();
        }

        private void btnSwapAccounts_Click(object sender, EventArgs e)
        {
            // Both accounts must be loaded
            if (!_isSenderAccountLoaded || !_isRecipientLoaded)
            {
                MessageBox.Show(
                    "Please load both accounts before swapping.",
                    "Invalid Operation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Save current sender information
            string tempAccount = _fromAccountNumber;
            decimal tempBalance = _myBalance;

            // Exchange sender and recipient information
            _fromAccountNumber = _toAccountNumber;
            _myBalance = _recipientBalance;

            _toAccountNumber = tempAccount;
            _recipientBalance = tempBalance;

            // Update displayed information
            txtMyAccount.Text = _fromAccountNumber;
            txtMyBalance.Text = _myBalance.ToString("N2") + " $";

            txtSearchAccount.Text = _toAccountNumber;
            txtAccountClient.Text = _toAccountNumber;
            txtBalance.Text = _recipientBalance.ToString("N2") + " $";

            // Refresh summary
            RefreshTransferInformation();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            // Reset account information
            _fromAccountNumber = string.Empty;
            _toAccountNumber = string.Empty;

            _myBalance = 0m;
            _recipientBalance = 0m;

            _isSenderAccountLoaded = false;
            _isRecipientLoaded = false;

            // Clear TextBoxes
            txtMyName.Clear();
            txtMyAccount.Clear();
            txtMyBalance.Clear();

            txtSearchAccount.Clear();
            txtClientName.Clear();
            txtAccountClient.Clear();
            txtBalance.Clear();

            txtTransferAmount.Clear();
            txtDescription.Clear();


            // Refresh displayed information
            RefreshTransferInformation();

            txtMyAccount.Focus();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            LoadSenderAccount();
        }
    }
}



       