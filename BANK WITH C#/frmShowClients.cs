using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankingBusiness;

using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using OpenTK.Graphics.ES11;

namespace BANK_WITH_C_
{
    public partial class frmShowClients : Form
    {
        private readonly clsCustomer _customerService =
    new clsCustomer(new CustomerDataAdapter());
        private DataTable _dtClients;

        private const int PageSize = 10;

        private int _currentPage = 1;

        private int _totalPages = 1;

        private DataView _clientsView;
        public frmShowClients()
        {
            InitializeComponent();
        }
 
        private void DgvClients_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // This event fires AFTER data binding is complete
            // Now we can safely access the columns

            try
            {
                // Check if we have enough columns
                if (dgvClient.Columns.Count < 9)
                {
                    MessageBox.Show($"Expected at least 9 columns, but found {dgvClient.Columns.Count}");
                    return;
                }

                dgvClient.Columns[0].HeaderText = "CustomerID";
                dgvClient.Columns[0].Width = 110;

                dgvClient.Columns[1].HeaderText = "AccountNumber";
                dgvClient.Columns[1].Width = 120;

                dgvClient.Columns[2].HeaderText = "PinCode";
                dgvClient.Columns[2].Width = 350;

                dgvClient.Columns[3].HeaderText = "FirstName";
                dgvClient.Columns[3].Width = 120;

                dgvClient.Columns[4].HeaderText = "LastName";
                dgvClient.Columns[4].Width = 120;

                dgvClient.Columns[5].HeaderText = "Phone";
                dgvClient.Columns[5].Width = 120;

                dgvClient.Columns[6].HeaderText = "DateOfBirth";
                dgvClient.Columns[6].Width = 120;

                dgvClient.Columns[7].HeaderText = "AccountBalance";
                dgvClient.Columns[7].Width = 120;

                dgvClient.Columns[8].HeaderText = "AccountStatus";
                dgvClient.Columns[8].Width = 120; // Added width for consistency

                // Optional: Format specific columns
                dgvClient.Columns[6].DefaultCellStyle.Format = "yyyy-MM-dd"; // Format DateOfBirth
                dgvClient.Columns[7].DefaultCellStyle.Format = "C2"; // Format AccountBalance as currency

                // Optional: Hide sensitive columns like PinCode
                dgvClient.Columns[2].Visible = false; // Hide PinCode column

                // Remove the event handler to prevent multiple subscriptions
                dgvClient.DataBindingComplete -= DgvClients_DataBindingComplete;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error configuring grid columns: {ex.Message}");
            }
        }

        private void frmShowClients_Load_1(object sender, EventArgs e)
        {
            try
            {
                InitializeFilters();

                _dtClients = _customerService.GetAllCustomers();

                _clientsView = new DataView(_dtClients);

                StyleClientsGrid();

                ConfigureClientColumns();

                DisplayCurrentPage();
                StyleSecondaryButton(btnExit);
                StyleSecondaryButton(btnReset);
                StyleSecondaryButton(btnSearch);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading clients: " + ex.Message,
                    "Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
  
        private readonly Color fieldColor = Color.FromArgb(4, 17, 35);
        private readonly Color neonBlue = Color.FromArgb(0, 195, 255);

        private readonly Color whiteText = Color.FromArgb(230, 242, 255);
      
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
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ConfigureClientColumns()
        {
            if (dgvClient.Columns.Count == 0)
                return;

            // Hide sensitive or internal columns
            string[] hiddenColumns =
            {
        "PinCode",
        "CreatedAt",
        "UserID",
        "Username",
        "CustomerID"
    };

            foreach (string column in hiddenColumns)
            {
                if (dgvClient.Columns.Contains(column))
                    dgvClient.Columns[column].Visible = false;
            }

            // Friendly column headers
            if (dgvClient.Columns.Contains("AccountNumber"))
                dgvClient.Columns["AccountNumber"].HeaderText = "Account Number";

            if (dgvClient.Columns.Contains("FirstName"))
                dgvClient.Columns["FirstName"].HeaderText = "First Name";

            if (dgvClient.Columns.Contains("LastName"))
                dgvClient.Columns["LastName"].HeaderText = "Last Name";

            if (dgvClient.Columns.Contains("Phone"))
                dgvClient.Columns["Phone"].HeaderText = "Phone Number";

            if (dgvClient.Columns.Contains("DateOfBirth"))
                dgvClient.Columns["DateOfBirth"].HeaderText = "Date of Birth";

            if (dgvClient.Columns.Contains("AccountBalance"))
            {
                dgvClient.Columns["AccountBalance"].HeaderText = "Balance";

                dgvClient.Columns["AccountBalance"]
                    .DefaultCellStyle.Format = "N2";
            }

            if (dgvClient.Columns.Contains("DateOfBirth"))
            {
                dgvClient.Columns["DateOfBirth"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }
        private void InitializeFilters()
        {
           

            // Status
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All Statuses");
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Inactive");
            cmbStatus.SelectedIndex = 0;
        }
        private void ApplyFilters()
        {
            string searchValue = txtSearch.Text.Trim();

            List<string> filters = new List<string>();

            // Search by account number, first name, last name or phone
            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                string safeValue = searchValue.Replace("'", "''");

                filters.Add(
                    $"Convert(AccountNumber, 'System.String') LIKE '%{safeValue}%' " +
                    $"OR FirstName LIKE '%{safeValue}%' " +
                    $"OR LastName LIKE '%{safeValue}%' " +
                    $"OR Phone LIKE '%{safeValue}%'"
                );
            }


            // Filter by account status
            if (cmbStatus.SelectedIndex > 0)
            {
                string status = cmbStatus.Text.Replace("'", "''");

                filters.Add($"AccountStatus = '{status}'");
            }

            _clientsView.RowFilter = string.Join(" AND ", filters);

            _currentPage = 1;

            DisplayCurrentPage();

        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            cmbStatus.SelectedIndex = 0;

            _clientsView.RowFilter = string.Empty;

            _currentPage = 1;

            DisplayCurrentPage();
        }
        private void AddPageButton(
    string text,
    bool enabled,
    Action onClick,
    bool isSelected = false)
        {
            Button button = new Button();

            button.Text = text;
            button.Width = 35;
            button.Height = 35;
            button.Margin = new Padding(3);

            button.Enabled = enabled;
            button.Cursor = Cursors.Hand;

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.BackColor = isSelected
                ? Color.FromArgb(0, 170, 255)
                : Color.FromArgb(18, 40, 70);

            button.ForeColor = Color.White;

            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            button.Click += (sender, e) => onClick();

            flpPagination.Controls.Add(button);
        }
        private void CreatePaginationButtons()
        {
            flpPagination.Controls.Clear();

            AddPageButton("<", _currentPage > 1, () =>
            {
                _currentPage--;
                DisplayCurrentPage();
            });

            for (int page = 1; page <= _totalPages; page++)
            {
                int selectedPage = page;

                AddPageButton(
                    page.ToString(),
                    true,
                    () =>
                    {
                        _currentPage = selectedPage;
                        DisplayCurrentPage();
                    },
                    page == _currentPage
                );
            }

            AddPageButton(">", _currentPage < _totalPages, () =>
            {
                _currentPage++;
                DisplayCurrentPage();
            });
        }
        private void DisplayCurrentPage()
        {
            int totalClients = _clientsView.Count;

            _totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalClients / (double)PageSize)
            );

            // Keep current page within valid limits
            _currentPage = Math.Max(1, Math.Min(_currentPage, _totalPages));

            int startIndex = (_currentPage - 1) * PageSize;

            DataTable pageTable = _clientsView.ToTable();

            DataTable currentPageTable = pageTable.Clone();


            for (int i = startIndex;
                 i < Math.Min(startIndex + PageSize, pageTable.Rows.Count);
                 i++)
            {
                currentPageTable.ImportRow(pageTable.Rows[i]);
            }

            dgvClient.DataSource = currentPageTable;


            lblTotalClients.Text = $"Total Clients: {totalClients:N0}";

            ConfigureClientColumns();

            CreatePaginationButtons();
        }

        private void StyleClientsGrid()
        {
            // Main grid
            dgvClient.BackgroundColor = Color.FromArgb(11, 27, 51);
            dgvClient.BorderStyle = BorderStyle.None;
            dgvClient.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvClient.GridColor = Color.FromArgb(18, 48, 77);

            // Behavior
            dgvClient.ReadOnly = true;
            dgvClient.AllowUserToAddRows = false;
            dgvClient.AllowUserToDeleteRows = false;
            dgvClient.AllowUserToResizeRows = false;
            dgvClient.RowHeadersVisible = false;
            dgvClient.MultiSelect = false;
            dgvClient.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvClient.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvClient.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            // General cell style
            dgvClient.DefaultCellStyle.BackColor =
                Color.FromArgb(11, 27, 51);
            dgvClient.DefaultCellStyle.ForeColor =
                Color.FromArgb(220, 232, 245);
            dgvClient.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 180);
            dgvClient.DefaultCellStyle.SelectionForeColor =
                Color.White;
            dgvClient.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);
            dgvClient.DefaultCellStyle.Padding =
                new Padding(5, 2, 5, 2);

            // Alternating rows
            dgvClient.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(14, 35, 61);
            dgvClient.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(220, 232, 245);
            dgvClient.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 180);
            dgvClient.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.White;

            // Column headers
            dgvClient.EnableHeadersVisualStyles = false;
            dgvClient.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            dgvClient.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(22, 46, 78);
            dgvClient.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvClient.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(22, 46, 78);
            dgvClient.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;
            dgvClient.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvClient.ColumnHeadersHeight = 38;
            dgvClient.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row height
            dgvClient.RowTemplate.Height = 34;

            // Remove the white border around the grid
            dgvClient.AdvancedCellBorderStyle.All =
                DataGridViewAdvancedCellBorderStyle.Single;
            // Remove scrollbars
            dgvClient.ScrollBars = ScrollBars.None;

            // Fit columns to available width
            dgvClient.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Fit row heights
            dgvClient.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvClient.RowTemplate.Height = 34;
            dgvClient.ColumnHeadersHeight = 38;

            // Hide row header
            dgvClient.RowHeadersVisible = false;

            // Prevent users from resizing rows
            dgvClient.AllowUserToResizeRows = false;

            // Search TextBox
            txtSearch.BackColor = Color.FromArgb(11, 27, 51);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);

            

            // Status ComboBox
            cmbStatus.BackColor = Color.FromArgb(11, 27, 51);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

       
        }

     
    }
}

