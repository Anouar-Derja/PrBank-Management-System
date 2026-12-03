using BankingBusiness;
using System;

using System.Data;
using System.Drawing;

using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmUpdateClients : Form
    {
        private readonly clsCustomer _customerService =
    new clsCustomer(new CustomerDataAdapter());
        private int _customerID = -1;
        public frmUpdateClients()
        {
            InitializeComponent();
            txtAccountsalary.ReadOnly = true;
            txtPincode.ReadOnly = true;
            txtAccountNumber.ReadOnly = true;
            // TextBoxes
            StyleTextBox(txteFirstName);
            StyleTextBox(txteLastName);
            StyleTextBox(txtAccountNumber);
            StyleTextBox(txtPincode);
            StyleTextBox(txtAccountsalary);
            StyleTextBox(txtePhone);
            StyleTextBox(txtSearchAccountNumber);

            // ComboBox
            StyleComboBox(cmbCustomer);

            // DateTimePicker
            StyleDateTimePicker(dtpDateOfBirth);

            // Buttons
            StylePrimaryButton(btnFind);
            StylePrimaryButton(btnUpdate);
            StyleDangerButton(btnClear);
        }



        private void DisplayCustomer(DataRow customerRow)
        {
            if (customerRow == null)
                throw new ArgumentNullException(nameof(customerRow));

            _customerID = Convert.ToInt32(customerRow["CustomerID"]);

            txteFirstName.Text = customerRow.IsNull("FirstName")
                ? ""
                : Convert.ToString(customerRow["FirstName"]);

            txteLastName.Text = customerRow.IsNull("LastName")
                ? ""
                : Convert.ToString(customerRow["LastName"]);

            txtAccountNumber.Text = customerRow.IsNull("AccountNumber")
                ? ""
                : Convert.ToString(customerRow["AccountNumber"]);

            txtPincode.Text = customerRow.IsNull("PinCode")
                ? ""
                : Convert.ToString(customerRow["PinCode"]);

            txtePhone.Text = customerRow.IsNull("Phone")
                ? ""
                : Convert.ToString(customerRow["Phone"]);

            // Account Balance
            decimal balance = customerRow.IsNull("AccountBalance")
                ? 0m
                : Convert.ToDecimal(customerRow["AccountBalance"]);

            txtAccountsalary.Text = balance.ToString("F2");

            // Date of Birth
            dtpDateOfBirth.Value = customerRow.IsNull("DateOfBirth")
                ? DateTime.Now.AddYears(-18)
                : Convert.ToDateTime(customerRow["DateOfBirth"]);
        }

        private bool ValidateInput()
        {
            // First Name
            if (string.IsNullOrWhiteSpace(txteFirstName.Text))
            {
                MessageBox.Show("Please enter First Name", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txteFirstName.Focus();
                return false;
            }
            // Last Name
            if (string.IsNullOrWhiteSpace(txteLastName.Text))
            {
                MessageBox.Show("Please enter Last Name", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txteLastName.Focus();
                return false;
            }
            // Phone
            if (string.IsNullOrWhiteSpace(txtePhone.Text))
            {
                MessageBox.Show(
                    "Please enter a phone number.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtePhone.Focus();
                return false;
            }



            return true;
        }
        private string GetSearchCriteria()
        {
            switch (cmbCustomer.SelectedIndex)
            {
                case 0 :
                    return "AccountNumber";
                case 1:
                    return "FirstName";
                case 2:
                    return "LastName";
                default:
                    return null;
            }
        }
        private void ClearCustomerFields()
        {
            txteFirstName.Clear();
            txteLastName.Clear();
            txtAccountNumber.Clear();
            txtPincode.Clear();
            txtePhone.Clear();
            txtAccountsalary.Text = "0.00";
            dtpDateOfBirth.Value = DateTime.Now.AddYears(-18);
  

            _customerID = -1;

            btnUpdate.Enabled = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void txtSearchValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Enter key to trigger Find button
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnFind.PerformClick();
                e.Handled = true;
            }
        }

        private void cmbSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear search value when search type changes
            txtSearchAccountNumber.Clear();
            txtSearchAccountNumber.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_customerID == -1)
                {
                    MessageBox.Show("Please find a customer first.", "Update Client",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidateInput())
                {
                    return;
                }

                // Update customer information
                bool updated = _customerService.UpdateCustomer(
                    CustomerID: _customerID,
                    FirstName: txteFirstName.Text.Trim(),
                    LastName: txteLastName.Text.Trim(),
                    Phone: txtePhone.Text.Trim(),
                    DateOfBirth: dtpDateOfBirth.Value,
                    AccountStatus: "Active"
                );

                if (updated)
                {
                    MessageBox.Show("Client updated successfully!", "Success",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCustomerFields();
                    btnUpdate.Enabled = false;
         
                }
                else
                {
                    MessageBox.Show("Failed to update client.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating client: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmUpdateClients_Load(object sender, EventArgs e)
        {
            try
            {

                dtpDateOfBirth.Value = DateTime.Now.AddYears(-18);

                // Initialize combo box
                cmbCustomer.Items.Add("Account Number");
                cmbCustomer.Items.Add("First Name");
                cmbCustomer.Items.Add("Last Name");
                cmbCustomer.SelectedIndex = 0;

                btnFind.Enabled = true;
                btnUpdate.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading form: " + ex.Message);
            }
        }
   


        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                ClearCustomerFields();
                string searchValue = txtSearchAccountNumber.Text.Trim();
                string searchType = GetSearchCriteria();

                if (searchType == null)
                {
                    MessageBox.Show(
                        "Please select a valid search criteria.",
                        "Search Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (string.IsNullOrWhiteSpace(searchValue))
                {

                    MessageBox.Show(
                        "Please enter a search value.",
                        "Find Client",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSearchAccountNumber.Focus();
                    return;
                }

                // Find customer by selected search type
                DataTable customerData = _customerService.FindCustomer(searchValue, searchType);

                if (customerData != null && customerData.Rows.Count > 0)
                {
                    // Display the first customer found (for simplicity)
                    DisplayCustomer(customerData.Rows[0]);
                    btnUpdate.Enabled = true;

                  
                }
                else
                {
                    MessageBox.Show($"No customer found with this {searchType.ToLower()}.", "Not Found",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCustomerFields();
                    btnUpdate.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ClearCustomerFields();

                MessageBox.Show(
                    "Error finding customer: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

      

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearCustomerFields();

        }
        // ===== NEON BLUE THEME =====
        private readonly Color fieldColor = Color.FromArgb(5, 22, 43);
        private readonly Color neonBlue = Color.FromArgb(0, 195, 255);
        private readonly Color brightBlue = Color.FromArgb(0, 100, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color mutedText = Color.FromArgb(145, 175, 210);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);

        // ===== TEXTBOX DESIGN =====
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txt.Height = 34;
        }

        // ===== COMBOBOX DESIGN =====
        private void StyleComboBox(ComboBox cmb)
        {
            if (cmb == null) return;

            cmb.BackColor = fieldColor;
            cmb.ForeColor = whiteText;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // ===== DATETIME PICKER DESIGN =====
        private void StyleDateTimePicker(DateTimePicker dtp)
        {
            if (dtp == null) return;

            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd MMMM yyyy";
            dtp.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dtp.CalendarForeColor = whiteText;
            dtp.CalendarMonthBackground = fieldColor;
            dtp.CalendarTitleBackColor = brightBlue;
            dtp.CalendarTitleForeColor = Color.White;
            dtp.CalendarTrailingForeColor = mutedText;
        }

        // ===== PRIMARY BUTTON: UPDATE / FIND =====
        private void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 75, 170);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 45, 110);

            btn.BackColor = Color.FromArgb(0, 55, 150);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        // ===== DANGER BUTTON: CLEAR / CANCEL =====
        private void StyleDangerButton(Button btn)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = dangerRed;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(100, 15, 40);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(65, 5, 25);

            btn.BackColor = Color.FromArgb(45, 8, 27);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

       
    }

   

}

