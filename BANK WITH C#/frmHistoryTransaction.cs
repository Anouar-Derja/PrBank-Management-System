using Banking_DataAccess;
using BankingBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmHistoryTransaction : Form
    {
        private DataTable _dtTransaction = BankingBusiness.clsBankTransactionData.GetAllBankTransaction();


       
        public frmHistoryTransaction()
        {
            InitializeComponent();
            ApplyTransactionHistoryDesign();
            StyleTransactionTypeCells();

        }


        private void DgvTransaction_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                if (dgvTransactions.Columns.Count < 10) // Updated to 10 columns
                {
                    MessageBox.Show($"Expected at least 10 columns, but found {dgvTransactions.Columns.Count}");
                    return;
                }

                // Set proper column names
                dgvTransactions.Columns["TransactionID"].HeaderText = "Transaction ID";
                dgvTransactions.Columns["TransactionID"].Width = 80;

                dgvTransactions.Columns["TypeName"].HeaderText = "Type";
                dgvTransactions.Columns["TypeName"].Width = 80;

                dgvTransactions.Columns["Amount"].HeaderText = "Amount";
                dgvTransactions.Columns["Amount"].Width = 80;
                dgvTransactions.Columns["Amount"].DefaultCellStyle.Format = "C2";

                dgvTransactions.Columns["BalanceAfter"].HeaderText = "Balance";
                dgvTransactions.Columns["BalanceAfter"].Width = 80;
                dgvTransactions.Columns["BalanceAfter"].DefaultCellStyle.Format = "C2";

                dgvTransactions.Columns["TransactionDate"].HeaderText = "Date";
                dgvTransactions.Columns["TransactionDate"].Width = 120;
                dgvTransactions.Columns["TransactionDate"].DefaultCellStyle.Format = "g";

                dgvTransactions.Columns["Description"].HeaderText = "Description";
                dgvTransactions.Columns["Description"].Width = 150;

                dgvTransactions.Columns["FromAccount"].HeaderText = "From Account";
                dgvTransactions.Columns["FromAccount"].Width = 100;

                dgvTransactions.Columns["ToAccount"].HeaderText = "To Account";
                dgvTransactions.Columns["ToAccount"].Width = 100;

                dgvTransactions.Columns["UserID"].HeaderText = "User ID";
                dgvTransactions.Columns["UserID"].Width = 60;


                // Remove the event handler to prevent multiple subscriptions
                dgvTransactions.DataBindingComplete -= DgvTransaction_DataBindingComplete;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error configuring grid columns: {ex.Message}");
            }
        }


        private void frmTransaction_Load_1(object sender, EventArgs e)
        {


            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.MultiSelect = false;
            

            try
            {
                // This is working - don't change it!
                _dtTransaction = Banking_DataAccess.clsBankTransaction.GetAllBankTransaction();
                dgvTransactions.DataSource = _dtTransaction;

                dgvTransactions.DataBindingComplete += DgvTransaction_DataBindingComplete;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transactions: {ex.Message}");
            }
        }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }
 
        // ===== THEME COLORS =====
        private readonly Color bgColor = Color.FromArgb(5, 15, 32);
        private readonly Color fieldColor = Color.FromArgb(3, 20, 40);
        private readonly Color panelColor = Color.FromArgb(6, 27, 52);
        private readonly Color neonBlue = Color.FromArgb(0, 170, 255);
        private readonly Color neonCyan = Color.FromArgb(0, 235, 255);
        private readonly Color whiteText = Color.FromArgb(235, 245, 255);
        private readonly Color mutedText = Color.FromArgb(155, 190, 220);
        private readonly Color dangerRed = Color.FromArgb(255, 45, 85);
        private readonly Color successGreen = Color.FromArgb(0, 255, 155);

       

        // ===== APPLY ALL DESIGNS =====
        private void ApplyTransactionHistoryDesign()
        {
            BackColor = bgColor;
            ForeColor = whiteText;
            Font = new Font("Segoe UI", 10F);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);
            DoubleBuffered = true;

            // TextBoxes
            StyleTextBox(txtAccountNumber);
            StyleTextBox(txtDescription);

            // ComboBoxes
            StyleComboBox(cmbClient);
            StyleComboBox(cmbTransactionType);

            // DateTimePickers
            StyleDateTimePicker(dtpFromDate);
            StyleDateTimePicker(dtpToDate);

            // Main buttons
            StylePrimaryButton(btnSearch);
            StyleRefreshButton(btnRefresh);
            StyleDangerButton(btnExit);

            // Pagination buttons
            StylePageButton(btnFirstPage);
            StylePageButton(btnPreviousPage);
            StylePageButton(btnNextPage);
            StylePageButton(btnLastPage);

            StylePageButton(btnPage1);
            StylePageButton(btnPage2);
            StylePageButton(btnPage3);
            StylePageButton(btnPage4);
            StylePageButton(btnPage5);

            // DataGridView
            StyleDataGridView(dgvTransactions);

            SetActivePageButton(btnPage1);
        }

        // ===== TEXTBOX =====
        private void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;

            txt.BackColor = fieldColor;
            txt.ForeColor = whiteText;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10F);
            txt.Height = 36;

            txt.Enter += (s, e) =>
            {
                txt.BackColor = Color.FromArgb(8, 35, 65);
            };

            txt.Leave += (s, e) =>
            {
                txt.BackColor = fieldColor;
            };
        }

        // ===== COMBOBOX =====
        private void StyleComboBox(ComboBox cmb)
        {
            if (cmb == null) return;

            cmb.BackColor = fieldColor;
            cmb.ForeColor = whiteText;
            cmb.Font = new Font("Segoe UI", 9F);
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.IntegralHeight = false;
            cmb.DropDownHeight = 220;
            cmb.ItemHeight = 24;

            cmb.DrawItem -= ComboBox_DrawItem;
            cmb.DrawItem += ComboBox_DrawItem;
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb == null || e.Index < 0) return;

            bool selected = (e.State & DrawItemState.Selected) != 0;

            Color itemBackColor = selected
                ? Color.FromArgb(0, 65, 115)
                : fieldColor;

            using (SolidBrush brush = new SolidBrush(itemBackColor))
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
                TextFormatFlags.VerticalCenter);

            e.DrawFocusRectangle();
        }

        // ===== DATETIME PICKER =====
        private void StyleDateTimePicker(DateTimePicker dtp)
        {
            if (dtp == null) return;

            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd/MM/yyyy";
            dtp.Font = new Font("Segoe UI", 9F);

            dtp.CalendarMonthBackground = fieldColor;
            dtp.CalendarForeColor = whiteText;
            dtp.CalendarTitleBackColor = Color.FromArgb(0, 50, 95);
            dtp.CalendarTitleForeColor = whiteText;
            dtp.CalendarTrailingForeColor = mutedText;
        }
        private void StyleRefreshButton(Button btn)
        {
            if (btn == null) return;

            btn.Size = new Size(115, 38);
            btn.MinimumSize = new Size(115, 38);
            btn.AutoSize = false;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 65, 110);

            btn.BackColor = panelColor;
            btn.ForeColor = neonCyan;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
        }
        // ===== PRIMARY BUTTON =====
        private void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonCyan;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(0, 75, 160);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(0, 45, 110);

            btn.BackColor = Color.FromArgb(0, 55, 145);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 42;

            btn.MouseEnter -= PrimaryButton_MouseEnter;
            btn.MouseLeave -= PrimaryButton_MouseLeave;
            btn.MouseEnter += PrimaryButton_MouseEnter;
            btn.MouseLeave += PrimaryButton_MouseLeave;

        }

        private void PrimaryButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
                btn.FlatAppearance.BorderColor = Color.White;
        }

        private void PrimaryButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
                btn.FlatAppearance.BorderColor = neonCyan;
        }

        // ===== PAGINATION BUTTONS =====

        private void StylePageButton(Button btn)
        {
            if (btn == null) return;

            btn.Size = new Size(36, 32);
            btn.MinimumSize = new Size(36, 32);
            btn.AutoSize = false;
            btn.Margin = new Padding(2);
            btn.Padding = Padding.Empty;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;

            btn.BackColor = fieldColor;
            btn.ForeColor = neonCyan;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btnFirstPage.Text = "<<";
            btnPreviousPage.Text = "<";
            btnNextPage.Text = ">";
            btnLastPage.Text = ">>";
        }


        // ===== HIGHLIGHT ACTIVE PAGE =====
        private void SetActivePageButton(Button activeButton)
        {
            Button[] pageButtons =
            {
            btnPage1,
            btnPage2,
            btnPage3,
            btnPage4,
            btnPage5,
            
        };

            foreach (Button btn in pageButtons)
            {
                btn.BackColor = fieldColor;
                btn.ForeColor = neonCyan;
                btn.FlatAppearance.BorderColor = neonBlue;
            }

            if (activeButton == null) return;

            activeButton.BackColor = neonBlue;
            activeButton.ForeColor = Color.White;
            activeButton.FlatAppearance.BorderColor = neonCyan;
        }

        // ===== DANGER BUTTON =====
        private void StyleDangerButton(Button btn)
        {
            if (btn == null) return;

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = dangerRed;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(90, 10, 35);
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(65, 5, 25);

            btn.BackColor = Color.FromArgb(45, 8, 25);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // ===== DATAGRIDVIEW =====
        private void StyleDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.SuspendLayout();

            dgv.BackgroundColor = bgColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(0, 85, 140);
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(5, 45, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = whiteText;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(5, 45, 80);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                whiteText;

            // Cell style
            dgv.DefaultCellStyle.BackColor = bgColor;
            dgv.DefaultCellStyle.ForeColor = whiteText;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 65, 105);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(7, 25, 45);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = whiteText;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 65, 105);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.White;

            // Grid behavior
            dgv.RowTemplate.Height = 35;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;

            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            // Keep vertical scrolling, remove horizontal scrolling.
            dgv.ScrollBars = ScrollBars.Vertical;

            // Fit columns to available width.
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ResumeLayout();
            dgv.ScrollBars = ScrollBars.None;

            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgv.RowTemplate.Height = 35;
            dgv.ColumnHeadersHeight = 40;
            dgv.Dock = DockStyle.None;
            dgv.Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right;
        }

        // ===== TRANSACTION TYPE COLORS =====
        private void StyleTransactionTypeCells()
        {
            foreach (DataGridViewRow row in dgvTransactions.Rows)
            {
                if (!dgvTransactions.Columns.Contains("Type"))
                    return;

                if (row.Cells["Type"].Value == null)
                    continue;

                string type = row.Cells["Type"].Value.ToString();

                DataGridViewCell cell = row.Cells["Type"];

                cell.Style.Font =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (type.Equals("Deposit",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = successGreen;
                }
                else if (type.Equals("Withdrawal",
                    StringComparison.OrdinalIgnoreCase) ||
                         type.Equals("Withdraw",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = dangerRed;
                }
                else if (type.Equals("Transfer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    cell.Style.ForeColor = neonCyan;
                }
            }
        }


        private void btnPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
