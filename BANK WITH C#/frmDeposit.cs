using Banking_DataAccess;
using BankingBusiness;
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
        private readonly clsBankTransaction _bankTransactionService =
    new clsBankTransaction(new BankTransactionDataAdapter());
        private readonly clsTransactionType _transactionService =
    new clsTransactionType(new TransactionDataAdapter());
        private readonly clsCustomer _customerService =
        new clsCustomer(new CustomerDataAdapter());
        private string _accountNumber;
        private decimal _currentBalance;
        private bool _isAccountLoaded = false;
        private bool _isLoadingClients = false;
        private bool _isUpdatingComboBox = false;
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
        private void SetDepositStatus(string title, string message)
        {
            lblDepositStatusTitle.Text = title;
            lblDepositStatusMessage.Text = message;
        }
        private void LoadClients()
        {
            try
            {
                _isLoadingClients = true;

                DataTable clients = _customerService.GetAllCustomers();

                if (clients == null || clients.Rows.Count == 0)
                {
                    cmbClient.DataSource = null;
                    return;
                }

                // Create a column containing the client's full name.
                if (!clients.Columns.Contains("FullName"))
                    clients.Columns.Add("FullName", typeof(string));

                foreach (DataRow row in clients.Rows)
                {
                    row["FullName"] =
                        $"{row["FirstName"]} {row["LastName"]}";
                }

                cmbClient.DataSource = clients;
                cmbClient.DisplayMember = "FullName";
                cmbClient.ValueMember = "AccountNumber";

                // Start without a selected client.
                cmbClient.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load clients: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingClients = false;
            }
        }

        private void frmDeposit_Load(object sender, EventArgs e)
        {
            LoadClients();

            ClearAccountInfo();
            ResetAccountActivitySummary();

            SetDepositStatus(
                "Ready",
                "Search for a client account to start a deposit.");


            if (!string.IsNullOrWhiteSpace(_accountNumber))
            {
                txtAccountNumber.Text = _accountNumber;
                btnSearch.PerformClick();
            }
        }
        private void LoadAccountActivitySummary(string accountNumber)
        {
            DataTable transactions =
                _bankTransactionService.GetTransactionsByAccount(accountNumber);

            var deposits = transactions.AsEnumerable()
                .Where(row =>
                    Convert.ToInt32(row["TransactionTypeID"]) ==
                    (int)clsTransactionType.TransactionType.Deposit
                    &&
                    !row.IsNull("ToAccount")
                    &&
                    row.Field<string>("ToAccount") == accountNumber)
                .ToList();

            // Calculate total deposits.
            decimal totalDeposits = deposits.Sum(
                row => Convert.ToDecimal(row["Amount"]));

            // Calculate number of deposits.
            int depositCount = deposits.Count;

            // Get the latest deposit date.
            DateTime? lastDepositDate = depositCount > 0
                ? deposits.Max(
                    row => Convert.ToDateTime(row["TransactionDate"]))
                : (DateTime?)null;

            // Display results.
            lblLastDepositDateValue.Text =
                lastDepositDate.HasValue
                    ? lastDepositDate.Value.ToString("dd/MM/yyyy HH:mm")
                    : "No deposits yet";

            lblTotalDepositsValue.Text =
                totalDeposits.ToString("N2") + "$";

            lblDepositCountValue.Text =
                depositCount.ToString();
        }
        private void ResetAccountActivitySummary()
        {
            lblLastDepositDateValue.Text = "—";
            lblTotalDepositsValue.Text = "0.00 $";
            lblDepositCountValue.Text = "0";
        }
        private void UpdateDepositButtonState()
        {
            bool isValidAmount =
                decimal.TryParse(txtAmount.Text, out decimal amount)
                && amount > 0;

            btnDeposit.Enabled =
                _isAccountLoaded && isValidAmount;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            ClearAccountInfo();
            ResetAccountActivitySummary();

            string accountNumber = txtAccountNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                SetDepositStatus("Validation", "Please enter an account number.");

                MessageBox.Show(
                    "Please enter an account number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAccountNumber.Focus();
                return;
            }

            try
            {
                DataTable accountData =
                    _customerService.FindCustomer(accountNumber, "AccountNumber");

                if (accountData == null || accountData.Rows.Count == 0)
                {
                    SetDepositStatus("Not Found", "Account number was not found.");

                    MessageBox.Show(
                        "Account not found.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                DataRow account = accountData.Rows[0];

                // Display client information.
                txtClientName.Text =
                    $"{account["FirstName"]} {account["LastName"]}";

                _currentBalance =
                    Convert.ToDecimal(account["AccountBalance"]);

                txtCurrentBalance.Text = _currentBalance.ToString("N2");

                // Synchronize ComboBox selection.
                cmbClient.SelectedValue = accountNumber;

                _isAccountLoaded = true;

                // Load account activity.
                LoadAccountActivitySummary(accountNumber);

                SetDepositStatus(
                    "Account Found",
                    "Enter a deposit amount to continue.");

                UpdateDepositButtonState();
            }
            catch (Exception ex)
            {
                ClearAccountInfo();
                ResetAccountActivitySummary();

                SetDepositStatus("Error", "Unable to retrieve account information.");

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

            btnDeposit.Enabled = false;
        }

        private bool ValidateDeposit()
        {
            if (!_isAccountLoaded)
            {
                MessageBox.Show(
                    "Please search for a valid account first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAccountNumber.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Enter a valid deposit amount greater than zero.",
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
            DataTable accountData =
                _customerService.FindCustomer(accountNumber, "AccountNumber");

            if (accountData == null || accountData.Rows.Count == 0)
                throw new InvalidOperationException(
                    "Unable to refresh account information.");

            DataRow account = accountData.Rows[0];

            _currentBalance =
                Convert.ToDecimal(account["AccountBalance"]);

            txtCurrentBalance.Text = _currentBalance.ToString("N2");

            LoadAccountActivitySummary(accountNumber);
        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (!ValidateDeposit())
                return;

            decimal amount = decimal.Parse(txtAmount.Text);
            string description = txtDescription.Text.Trim();
            string accountNumber = txtAccountNumber.Text.Trim();

            int currentUserID = GetCurrentUserID();

            DialogResult confirmation = MessageBox.Show(
                $"Confirm deposit of {amount:N2} $ to account {accountNumber}?",
                "Confirm Deposit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                bool success = _transactionService.ProcessDeposit(
                    accountNumber,
                    amount,
                    description,
                    currentUserID);

                if (!success)
                {
                    SetDepositStatus("Failed", "The deposit could not be completed.");

                    MessageBox.Show(
                        "Deposit failed. Please try again.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                RefreshAccountInformation(accountNumber);

                txtAmount.Clear();
                txtDescription.Clear();

                SetDepositStatus(
                    "Success",
                    $"Deposit of {amount:N2} $ completed successfully.");

                MessageBox.Show(
                    "Deposit completed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetDepositStatus("Error", "An error occurred during the deposit.");

                MessageBox.Show(
                    "Error during deposit: " + ex.Message,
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
            UpdateDepositButtonState();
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAccountNumber.Clear();
            txtAmount.Clear();
            txtDescription.Clear();

            ClearAccountInfo();
            ResetAccountActivitySummary();

            SetDepositStatus(
                "Ready",
                "Search for a client account to start a deposit.");

            txtAccountNumber.Focus();
        }

        private void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingClients || _isUpdatingComboBox)
                return;

            if (cmbClient.SelectedIndex < 0 ||
                cmbClient.SelectedValue == null)
                return;

            string accountNumber = cmbClient.SelectedValue.ToString();

            txtAccountNumber.Text = accountNumber;

            btnSearch.PerformClick();
        }
    }
}
