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
    public partial class frmUpdateClients : Form
    {
        private int _customerID = -1;
        public frmUpdateClients()
        {
            InitializeComponent();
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
            try
            {
                _customerID = Convert.ToInt32(customerRow["CustomerID"]);

                txteFirstName.Text = customerRow["FirstName"]?.ToString() ?? "";
                txteLastName.Text = customerRow["LastName"]?.ToString() ?? "";
                txtAccountNumber.Text = customerRow["AccountNumber"]?.ToString() ?? "";
                txtPincode.Text = customerRow["PinCode"]?.ToString() ?? "";
                txtePhone.Text = customerRow["Phone"]?.ToString() ?? "";

                // Handle account balance
                if (customerRow["AccountBalance"] != DBNull.Value)
                {
                    txtAccountsalary.Text = Convert.ToDecimal(customerRow["AccountBalance"]).ToString("F2");
                }
                else
                {
                    txtAccountsalary.Text = "0.00";
                }

                // Handle date of birth
                if (customerRow["DateOfBirth"] != DBNull.Value)
                {
                    dtpDateOfBirth.Value = Convert.ToDateTime(customerRow["DateOfBirth"]);
                }

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying customer data: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(txteFirstName.Text))
            {
                MessageBox.Show("Please enter First Name", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txteFirstName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txteLastName.Text))
            {
                MessageBox.Show("Please enter Last Name", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txteLastName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPincode.Text) || txtPincode.Text.Length != 4)
            {
                MessageBox.Show("Please enter a 4-digit PIN code", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPincode.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAccountsalary.Text, out decimal balance) || balance < 0)
            {
                MessageBox.Show("Please enter a valid account balance", "Validation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountsalary.Focus();
                return false;
            }

            return true;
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
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void btnUpdate_Click_1(object sender, EventArgs e)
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
                bool updated = clsCustomerData.UpdateCustomer(
                    CustomerID: _customerID,
                    FirstName: txteFirstName.Text,
                    LastName: txteLastName.Text,
                    Phone: txtePhone.Text,
                    DateOfBirth: dtpDateOfBirth.Value,
                    AccountStatus: "Active"
                );

                // Update account balance
                decimal newBalance = decimal.Parse(txtAccountsalary.Text);
                bool balanceUpdated = clsCustomerData.UpdateAccountBalance(_customerID, newBalance);

                if (updated || balanceUpdated)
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
        private string GenerateAccountNumber()
        {
            Random random = new Random();
            string prefix = "CHK";
            string numbers = random.Next(100000, 999999).ToString();
            return prefix + numbers;
        }


        private void btnfind_Click(object sender, EventArgs e)
        {
            try
            {
                string searchValue = txtSearchAccountNumber.Text.Trim();
                string searchType = cmbCustomer.SelectedItem.ToString();

                if (string.IsNullOrEmpty(searchValue))
                {
                    MessageBox.Show($"Please enter a {searchType.ToLower()} to find.", "Find Client",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Find customer by selected search type
                DataTable customerData = clsCustomerData.FindCustomer(searchValue, searchType);

                if (customerData.Rows.Count > 0)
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
                MessageBox.Show("Error finding customer: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateAccountNumber_Click(object sender, EventArgs e)
        {
            txtAccountNumber.Text = GenerateAccountNumber();

        }

        private void btnclear_Click(object sender, EventArgs e)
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

