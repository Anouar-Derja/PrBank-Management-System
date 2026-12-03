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
    public partial class frmFindAndDeleteClient : Form
    {
        private readonly clsCustomer _customerService =
     new clsCustomer(new CustomerDataAdapter());
        private int _currentCustomerID = -1;

        public frmFindAndDeleteClient()
        {
            InitializeComponent();
            ApplyModernDesign();
        }

        private void DisplayCustomer(DataRow customerRow)
        {
            try
            {
                _currentCustomerID = Convert.ToInt32(customerRow["CustomerID"]);

                // Set textbox values
                txtCustomerID.Text = customerRow["CustomerID"]?.ToString() ?? "";
                txteFirstName.Text = customerRow["FirstName"]?.ToString() ?? "";
                txtelastName.Text = customerRow["LastName"]?.ToString() ?? "";
                textePhone.Text = customerRow["Phone"]?.ToString() ?? "";
                txteAccountNumber.Text = customerRow["AccountNumber"]?.ToString() ?? "";
                txtePincode.Text = customerRow["PinCode"]?.ToString() ?? "";

                // Handle Account Balance
                if (customerRow["AccountBalance"] != DBNull.Value)
                {
                    decimal balance = Convert.ToDecimal(customerRow["AccountBalance"]);
                    textAccountBalance.Text = balance.ToString("C");
                }
                else
                {
                    textAccountBalance.Text = "$0.00";
                }

                // Handle Date of Birth
                if (customerRow["DateOfBirth"] != DBNull.Value)
                {
                    dtpeDateofBirth.Value = Convert.ToDateTime(customerRow["DateOfBirth"]);
                }

                // Enable delete button
                btunDelete.Enabled = true;

                // Show success message
                lbleStatus.Text = $"Customer found: {txteFirstName.Text} {txtelastName.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying customer data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        private void ClearForm()
        {
            txteFirstName.Clear();
            txtelastName.Clear();
            textePhone.Clear();
            txteAccountNumber.Clear();
            textAccountBalance.Clear();
            txtePincode.Clear();

            dtpeDateofBirth.Value = DateTime.Now;

            _currentCustomerID = -1;

            btunDelete.Enabled = false;

            lbleStatus.Text = "Status: Not Found";
        }

        private void frmFindAndDeleteClient_Load_1(object sender, EventArgs e)
        {
            cmbSearch.Items.Clear();
            cmbSearch.Items.AddRange(new string[] {
              "AccountNumber",
        "FirstName",
        "LastName",
        "Phone",
        "CustomerID"

            });
            cmbSearch.SelectedIndex = 0;
            ConfigureSearchResultsGrid();

            dgvSearchResults.DataSource = null;

        }

        private void btunDelete_Click(object sender, EventArgs e)
        {
            if (_currentCustomerID == -1)
            {
                MessageBox.Show("Please select a customer first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerName = $"{txteFirstName.Text} {txtelastName.Text}";
            string accountNumber = txteAccountNumber.Text;

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete this customer?\n\n" +
                $"Name: {customerName}\n" +
                $"Account: {accountNumber}\n\n" +
                "This action cannot be undone!",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                bool isDeleted = _customerService.DeleteCustomer(_currentCustomerID);

                if (isDeleted)
                {
                    MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                   
                    btunDelete.Enabled = false;
                    lbleStatus.Text = "Customer deleted successfully";
                }
                else
                {
                    MessageBox.Show("Failed to delete customer. They may have existing transactions.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ConfigureSearchResultColumns()
        {
            string[] hiddenColumns =
            {
        "PinCode",
        "DateOfBirth",
        "AccountBalance",
        "AccountStatus",
        "CreatedAt",
        "UserID",
        "Username"
    };

            foreach (string column in hiddenColumns)
            {
                if (dgvSearchResults.Columns.Contains(column))
                {
                    dgvSearchResults.Columns[column].Visible = false;
                }
            }

            string[,] headers =
            {
        { "CustomerID", "Customer ID" },
        { "FirstName", "First Name" },
        { "LastName", "Last Name" },
        { "AccountNumber", "Account Number" },
        { "Phone", "Phone Number" }
    };

            for (int i = 0; i < headers.GetLength(0); i++)
            {
                string columnName = headers[i, 0];

                if (dgvSearchResults.Columns.Contains(columnName))
                {
                    dgvSearchResults.Columns[columnName].HeaderText =
                        headers[i, 1];
                }
            }
        }
        private void ConfigureSearchResultsGrid()
        {
            dgvSearchResults.AutoGenerateColumns = true;
            dgvSearchResults.ReadOnly = true;
            dgvSearchResults.AllowUserToAddRows = false;
            dgvSearchResults.AllowUserToDeleteRows = false;
            dgvSearchResults.MultiSelect = false;
            dgvSearchResults.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSearchResults.RowHeadersVisible = false;
            dgvSearchResults.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSearchResults.BackgroundColor = Color.FromArgb(5, 22, 43);
            dgvSearchResults.GridColor = Color.FromArgb(20, 55, 85);

            dgvSearchResults.EnableHeadersVisualStyles = false;

            dgvSearchResults.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(8, 32, 58);

            dgvSearchResults.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvSearchResults.DefaultCellStyle.BackColor =
                Color.FromArgb(8, 26, 50);

            dgvSearchResults.DefaultCellStyle.ForeColor = Color.White;

            dgvSearchResults.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 115, 200);

            dgvSearchResults.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvSearchResults.ColumnHeadersHeight = 35;
            dgvSearchResults.RowTemplate.Height = 32;

            dgvSearchResults.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvSearchResults.AllowUserToResizeRows = false;
        }
        private void ApplyModernDesign()
        {
        

            // Main panels
            pnlSearch.BackColor = Color.FromArgb(8, 26, 50);
            pnlCustomerDetails.BackColor = Color.FromArgb(8, 26, 50);


            // Search box
            textCustomer.BackColor = Color.FromArgb(13, 35, 61);
            textCustomer.ForeColor = Color.White;
            textCustomer.BorderStyle = BorderStyle.FixedSingle;
            textCustomer.Font = new Font("Segoe UI", 10F);

            // Search method
            cmbSearch.BackColor = Color.FromArgb(13, 35, 61);
            cmbSearch.ForeColor = Color.White;
            cmbSearch.FlatStyle = FlatStyle.Flat;
            cmbSearch.Font = new Font("Segoe UI", 10F);
            cmbSearch.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Customer detail fields
            foreach (Control control in pnlCustomerDetails.Controls)
            {
                if (control is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(13, 35, 61);
                    txt.ForeColor = Color.White;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Segoe UI", 10F);
                    txt.ReadOnly = true;
                }
            }

            // Status
            lbleStatus.ForeColor = Color.FromArgb(150, 175, 205);
            lbleStatus.Text = "Status: Not Found";

            StyleButton(
             btunFind,
             Color.FromArgb(0, 115, 230),
              Color.FromArgb(0, 190, 255));

            StyleButton(
                btunDelete,
                Color.FromArgb(145, 20, 40),
                Color.FromArgb(255, 55, 75));

            StyleButton(
                btunClose,
                Color.FromArgb(15, 42, 69),
                Color.FromArgb(75, 160, 210));

            // Initially, no customer is selected
            btunDelete.Enabled = false;
        }

        private void StyleButton(
          Button button,
          Color background,
          Color border)
        {
            if (button == null)
            {
                MessageBox.Show(
                    "A button reference is null. Check the control name in the Designer.",
                    "Design Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            button.BackColor = background;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(20, 55, 90);

            button.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold);

            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
        private void BtunClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSearchResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow selectedRow =
                dgvSearchResults.Rows[e.RowIndex];

            if (selectedRow.Cells["CustomerID"].Value == null)
                return;

            int customerID = Convert.ToInt32(
                selectedRow.Cells["CustomerID"].Value);

            // Find the selected customer in the search results
            DataRow[] customerRows = ((DataTable)dgvSearchResults.DataSource)
                .Select($"CustomerID = {customerID}");

            if (customerRows.Length > 0)
            {
                DisplayCustomer(customerRows[0]);
            }


        }

        private void btunFind_Click_1(object sender, EventArgs e)
        {

            try
            {
                string searchValue = textCustomer.Text.Trim();

                string searchBy = cmbSearch.SelectedItem?.ToString()
                                  ?? "FirstName";

                if (string.IsNullOrWhiteSpace(searchValue))
                {
                    MessageBox.Show(
                        "Please enter a search value.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Reset previous customer selection
                _currentCustomerID = -1;
                btunDelete.Enabled = false;

                ClearForm();

                // Search through the Business layer
                DataTable searchResults =
                    _customerService.FindCustomer(searchValue, searchBy);

                // No results found
                if (searchResults.Rows.Count == 0)
                {
                    dgvSearchResults.DataSource = null;

                    MessageBox.Show(
                        "No customers found with the specified criteria.",
                        "Search Results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // Display all matching customers
                dgvSearchResults.DataSource = searchResults;

                // Configure result columns
                ConfigureSearchResultColumns();

                lbleStatus.Text =
                    $"{searchResults.Rows.Count} customer(s) found.";

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error searching for customer: {ex.Message}",
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            textCustomer.Clear();
            cmbSearch.SelectedIndex = 0;
            dgvSearchResults.DataSource = null;

            ClearForm();
        }
    }
    
    

}

