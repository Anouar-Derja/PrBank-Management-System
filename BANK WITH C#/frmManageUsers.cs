using BankingBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmManageUsers : Form
    {
        private readonly clsUser _userService =
    new clsUser(new UserDataAdapter());
        private List<clsUser> _users = new List<clsUser>();
        private List<clsUser> _filteredUsers = new List<clsUser>();

        private int _currentPage = 1;
        private int _pageSize = 10;

        private int _totalPages = 0;

        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 25, 48);
        private readonly Color neonCyan = Color.FromArgb(0, 220, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);
        private readonly Color mutedText =
            Color.FromArgb(140, 175, 210);
        private readonly Color neonBlue =
              Color.FromArgb(0, 150, 255);
        // ===== PREMIUM NEON THEME =====

        private readonly Color successGreen =
            Color.FromArgb(0, 230, 140);


        public frmManageUsers()
            {
                InitializeComponent();
            // Do not use a context menu
            dgvUser.ContextMenuStrip = null;

            // Register events once
            dgvUser.DataBindingComplete += DgvUsers_DataBindingComplete;
            dgvUser.CellContentClick += DgvUser_CellContentClick;

            txtSearchUsername.TextChanged += txtSearchUsername_TextChanged;
            cmbAccountStatus.SelectedIndexChanged += cmbAccountStatus_SelectedIndexChanged;

            cmbRowsPerPage.SelectedIndexChanged +=
               cmbRowsPerPage_SelectedIndexChanged;

            ApplyManageUsersDesign();
        }
        private void RefreshUserStatistics()
        {
            List<clsUser> users = _userService.GetAllUsers();

            // Total users
            lblTotalUsersCount.Text = users.Count.ToString();

            // Active users
            lblActiveUsers.Text = users.Count(u => u.IsActive).ToString();

            // Admin users
            lblAdminUsers.Text = users.Count(u =>
                        u.CanAddClient &&
                        u.CanManageUser &&
                        u.CanShowClient &&
                        u.CanUpdateClient &&
                        u.CanTransaction &&
                        u.CanFindDeleteClient).ToString();

        }

        private void DgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvUser.Columns.Count == 0)
                return;

            // Configure existing database columns by name
            SetColumn("UserID", "ID", 60);
            SetColumn("Username", "Username", 150);
            SetColumn("Email", "Email", 200);
            SetColumn("CreatedAt", "Created Date", 150);
            SetColumn("IsActive", "Status", 90);

            SetColumn("CanAddClient", "Add Client", 100);
            SetColumn("CanManageUser", "Manage User", 110);
            SetColumn("CanShowClient", "Show Client", 100);
            SetColumn("CanUpdateClient", "Update Client", 110);
            SetColumn("CanTransaction", "Transaction", 110);
            SetColumn("CanFindDeleteClient", "Find/Delete Client", 140);

            // Add action buttons only once
            AddActionButton(
                "Edit",
                "EDIT",
                Color.FromArgb(0, 80, 190),
                neonCyan);

            AddActionButton(
                "Delete",
                "DELETE",
                Color.FromArgb(55, 5, 22),
                dangerRed);
        }

        private void RefreshUserList()
        {
            try
            {
                _users = _userService.GetAllUsers();
                ApplyUserFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading users: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetColumn(
            string columnName,
            string header,
            int width,
            bool visible = true)
        {
            if (!dgvUser.Columns.Contains(columnName))
                return;

            DataGridViewColumn column =
                dgvUser.Columns[columnName];

            column.HeaderText = header;
            column.Width = width;
            column.Visible = visible;
        }

        // Add Edit/Delete buttons to the grid
        private void AddActionButton(
            string name,
            string text,
            Color backColor,
            Color borderColor)
        {
            if (dgvUser.Columns.Contains(name))
                return;

            DataGridViewButtonColumn buttonColumn =
                new DataGridViewButtonColumn();

            buttonColumn.Name = name;
            buttonColumn.HeaderText = name;
            buttonColumn.Text = text;
            buttonColumn.UseColumnTextForButtonValue = true;
            buttonColumn.Width = 85;
            buttonColumn.FlatStyle = FlatStyle.Flat;

            buttonColumn.DefaultCellStyle.BackColor = backColor;
            buttonColumn.DefaultCellStyle.ForeColor = Color.White;
            buttonColumn.DefaultCellStyle.SelectionBackColor = backColor;
            buttonColumn.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvUser.Columns.Add(buttonColumn);
        }

        // Handle Edit/Delete button clicks
        private void DgvUser_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow row = dgvUser.Rows[e.RowIndex];

            if (row.Cells["UserID"].Value == null)
                return;

            int userID = Convert.ToInt32(
                row.Cells["UserID"].Value);

            if (dgvUser.Columns[e.ColumnIndex].Name == "Edit")
            {
                EditUser(userID);
            }
            else if (dgvUser.Columns[e.ColumnIndex].Name == "Delete")
            {
                DeleteUser(row, userID);
            }
        }

        // Open the existing Update User form
        private void EditUser(int userID)
        {
            using (frmUpdateUsers form = new frmUpdateUsers(userID))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshUserList();
                    RefreshUserStatistics();
                }
            }

            RefreshUserList();
        }

        // Delete selected user
        private void DeleteUser(DataGridViewRow row, int userID)
        {
            string username =
                Convert.ToString(row.Cells["Username"].Value);

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete user '{username}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (_userService.DeleteUser(userID))
                {
                    MessageBox.Show(
                        "User deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    RefreshUserList();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to delete user.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting user: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Premium grid styling
        private void StyleUsersGrid()
        {
            dgvUser.BackgroundColor = bgColor;
            dgvUser.BorderStyle = BorderStyle.None;
            dgvUser.GridColor = Color.FromArgb(0, 75, 125);

            dgvUser.EnableHeadersVisualStyles = false;

            dgvUser.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(5, 45, 80);

            dgvUser.ColumnHeadersDefaultCellStyle.ForeColor =
                whiteText;

            dgvUser.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvUser.ColumnHeadersHeight = 40;

            dgvUser.DefaultCellStyle.BackColor = fieldColor;
            dgvUser.DefaultCellStyle.ForeColor = whiteText;

            dgvUser.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 65, 105);

            dgvUser.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvUser.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgvUser.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(7, 25, 45);

            dgvUser.RowTemplate.Height = 42;

            dgvUser.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvUser.AllowUserToResizeRows = false;
            dgvUser.RowHeadersVisible = false;
        }

      


        private void frmManageUsers_Load_1(object sender, EventArgs e)
            {
            RefreshUserStatistics();
            dgvUser.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            dgvUser.MultiSelect = false;
            dgvUser.ReadOnly = true;
            dgvUser.AllowUserToAddRows = false;
            dgvUser.AllowUserToDeleteRows = false;
            dgvUser.RowHeadersVisible = false;
            dgvUser.AutoGenerateColumns = true;

            cmbRowsPerPage.Items.Clear();
            cmbRowsPerPage.Items.AddRange(new object[] {5,10,20,30});
            cmbRowsPerPage.SelectedItem = 10;

            cmbAccountStatus.Items.Clear();
            cmbAccountStatus.Items.Add("All Users");
            cmbAccountStatus.Items.Add("Active");
            cmbAccountStatus.Items.Add("Inactive");
            cmbAccountStatus.SelectedIndex = 0;


            StyleUsersGrid();
            RefreshUserList();
           
            }
      

            private void button2_Click_1(object sender, EventArgs e)
            {
                this.Close();
            }

            private void tmsUpdate_Click(object sender, EventArgs e)
            {
                if (dgvUser.CurrentRow != null && dgvUser.CurrentRow.Cells["UserID"].Value != null)
                {
                    int userID = Convert.ToInt32(dgvUser.CurrentRow.Cells["UserID"].Value);
                    frmUpdateUsers frmUpdateUser = new frmUpdateUsers(userID);
                    frmUpdateUser.ShowDialog();
                    RefreshUserList();
                }
                else
                {
                    MessageBox.Show("Please select a user first by right-clicking on a row.");
                }
            }

            private void TsmDelete_Click(object sender, EventArgs e)
            {
                if (dgvUser.CurrentRow != null && dgvUser.CurrentRow.Cells["UserID"].Value != null)
                {
                    int userID = Convert.ToInt32(dgvUser.CurrentRow.Cells["UserID"].Value);
                    string username = dgvUser.CurrentRow.Cells["Username"].Value.ToString();

                    if (MessageBox.Show($"Are you sure you want to delete user '{username}'?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (_userService.DeleteUser(userID))
                        {
                            MessageBox.Show("User deleted successfully.");
                            RefreshUserList();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete user.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user first by clicking on a row.");
                }
            }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (frmAddUser form = new frmAddUser())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshUserList();
                    RefreshUserStatistics();
                }
            }
        }
        private void ApplyUserFilters()
        {
            string searchText = txtSearchUsername.Text.Trim();
            IEnumerable<clsUser> filtered = _users;

            if(!string.IsNullOrWhiteSpace(searchText))
            {
                filtered= filtered.Where(username => username.Username.IndexOf(searchText,StringComparison.OrdinalIgnoreCase)>=0);
            }

            if (cmbAccountStatus.SelectedIndex == 1)
            {
                filtered = filtered.Where(user => user.IsActive);
            }
            else if (cmbAccountStatus.SelectedIndex == 2)
            {
                filtered = filtered.Where(user => !user.IsActive);
            }

            _filteredUsers = filtered.ToList();
            _currentPage = 1;
            DisplayCurrentPage();

        }
        private void CreatePaginationButton(string text, int pageNumber)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 38,
                Height = 35,
                Margin = new Padding(4, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(8, 32, 58),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = pageNumber
            };

            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 195, 255);
            btn.FlatAppearance.BorderSize = 1;

            btn.Click += PaginationButton_Click;

            flpPagination.Controls.Add(btn);
        }
        private void ApplyManageUsersDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            DoubleBuffered = true;

            // Search textbox
            StyleSearchTextBox(txtSearchUsername);

            // User filter
            StyleComboBox(cmbAccountStatus);

            // Main buttons
            StyleAddButton(btnAdd);
            StyleRefreshButton(btnRefreshUsers);
            StyleExitButton(btnExit);

     
        }
        private void StyleSearchTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 12F);
            txt.Height = 42;

            txt.Margin = new Padding(4);
            txt.Cursor = Cursors.IBeam;

            txt.Enter -= SearchTextBox_Enter;
            txt.Leave -= SearchTextBox_Leave;

            txt.Enter += SearchTextBox_Enter;
            txt.Leave += SearchTextBox_Leave;
        }

        private void SearchTextBox_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
                txt.BackColor = Color.FromArgb(8, 38, 70);
        }

        private void SearchTextBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
                txt.BackColor = fieldColor;
        }

        // ==========================================
        // FILTER COMBOBOX
        // ==========================================
        private void StyleComboBox(ComboBox cmb)
        {
            if (cmb == null) return;

            cmb.BackColor = fieldColor;
            cmb.ForeColor = whiteText;
            cmb.Font = new Font("Segoe UI", 11F);
            cmb.FlatStyle = FlatStyle.Flat;

            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.IntegralHeight = false;
            cmb.DropDownHeight = 220;

            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 30;

            cmb.DrawItem -= ComboBox_DrawItem;
            cmb.DrawItem += ComboBox_DrawItem;
        }

        private void ComboBox_DrawItem(
            object sender, DrawItemEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;

            if (cmb == null || e.Index < 0)
                return;

            bool selected =
                (e.State & DrawItemState.Selected) != 0;

            Color itemColor = selected
                ? Color.FromArgb(0, 65, 115)
                : fieldColor;

            using (SolidBrush brush = new SolidBrush(itemColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            TextRenderer.DrawText(
                e.Graphics,
                cmb.GetItemText(cmb.Items[e.Index]),
                cmb.Font,
                e.Bounds,
                whiteText,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.LeftAndRightPadding
            );
        }

        // ==========================================
        // REUSABLE BUTTON BASE
        // ==========================================
        private void StyleBaseButton(
            Button btn,
            Color backColor,
            Color foreColor,
            Color borderColor,
            Color hoverColor)
        {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;

            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = borderColor;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 40, 90);

            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;

            btn.MouseEnter -= Button_MouseEnter;
            btn.MouseLeave -= Button_MouseLeave;

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;

            btn.Tag = borderColor;
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
                btn.FlatAppearance.BorderColor = Color.White;
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag is Color)
                btn.FlatAppearance.BorderColor = (Color)btn.Tag;
        }

        // ==========================================
        // ADD USER
        // ==========================================
        private void StyleAddButton(Button btn)
        {
            StyleBaseButton(
                btn,
                Color.FromArgb(0, 65, 190),
                Color.White,
                neonCyan,
                Color.FromArgb(0, 90, 220));
        }

        // ==========================================
        // REFRESH
        // ==========================================
        private void StyleRefreshButton(Button btn)
        {
            StyleBaseButton(
                btn,
                fieldColor,
                neonCyan,
                neonBlue,
                Color.FromArgb(0, 50, 85));
        }


        // ==========================================
        // EXIT / BACK
        // ==========================================
        private void StyleExitButton(Button btn)
        {
            StyleBaseButton(
                btn,
                fieldColor,
                mutedText,
                neonBlue,
                Color.FromArgb(20, 40, 65));
        }

    
        private void PaginationButton_Click(object sender, EventArgs e)
        {

            if (sender is Button btn && btn.Tag is int page)
            {
                if (page < 1 || page > _totalPages)
                    return;

                _currentPage = page;

                DisplayCurrentPage();
            }
        }
        private void UpdateShowingUsersLabel()
        {
            int totalUsers = _filteredUsers.Count;

            if (totalUsers == 0)
            {
                lblShowingUsers.Text = "Showing 0 users";
                return;
            }

            int start = ((_currentPage - 1) * _pageSize) + 1;

            int end = Math.Min(
                _currentPage * _pageSize,
                totalUsers);

            lblShowingUsers.Text =
                $"Showing {start}-{end} of {totalUsers} users";
        }
        private void GeneratePaginationButtons()
        {
            flpPagination.Controls.Clear();

            if (_totalPages == 0)
                return;

            // First page
            CreatePaginationButton("<<", 1);

            // Previous page
            CreatePaginationButton("<",
                Math.Max(1, _currentPage - 1));

            // Page numbers
            for (int page = 1; page <= _totalPages; page++)
            {
                CreatePaginationButton(
                    page.ToString(), page);
            }

            // Next page
            CreatePaginationButton(">",
                Math.Min(_totalPages, _currentPage + 1));

            // Last page
            CreatePaginationButton(">>", _totalPages);

            // Highlight current page
            foreach (Control control in flpPagination.Controls)
            {
                if (control is Button btn &&
                    (int)btn.Tag == _currentPage &&
                    btn.Text == _currentPage.ToString())
                {
                    btn.BackColor = neonBlue;
                    btn.ForeColor = Color.White;
                }
            }
        }
        private void DisplayCurrentPage()
        {
            int totalUsers = _filteredUsers.Count;
            _totalPages = (int)Math.Ceiling((double)totalUsers / _pageSize);

            if (_totalPages > 0 && _currentPage > _totalPages)
            {
                _currentPage = _totalPages;
            }

            int startIndex = (_currentPage-1) * _pageSize;
            List<clsUser> pageUsers = _filteredUsers.Skip(startIndex).Take(_pageSize).ToList();

            dgvUser.DataSource = null;
            dgvUser.DataSource = pageUsers;

            UpdateShowingUsersLabel();
            GeneratePaginationButtons();
        }
        private void txtSearchUsername_TextChanged(object sender, EventArgs e)
        {
            ApplyUserFilters();
        }

        private void cmbAccountStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyUserFilters();
        }

        private void btnRefreshUsers_Click(object sender, EventArgs e)
        {
            txtSearchUsername.Clear();
            cmbAccountStatus.SelectedIndex = 0;

            RefreshUserList();
        }

        private void cmbRowsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRowsPerPage.SelectedItem == null)
                return;

            _pageSize = Convert.ToInt32(
                cmbRowsPerPage.SelectedItem);

            _currentPage = 1;

            DisplayCurrentPage();
        }
       

    }
}

