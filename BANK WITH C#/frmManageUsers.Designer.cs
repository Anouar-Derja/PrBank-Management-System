namespace BANK_WITH_C_
{
    partial class frmManageUsers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageUsers));
            this.dgvUser = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.neonPanel1 = new BANK_WITH_C_.NeonPanel();
            this.label18 = new System.Windows.Forms.Label();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.neonPanel6 = new BANK_WITH_C_.NeonPanel();
            this.flpPagination = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.cmbRowsPerPage = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblShowingUsers = new System.Windows.Forms.Label();
            this.neonPanel5 = new BANK_WITH_C_.NeonPanel();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSearchUsername = new System.Windows.Forms.TextBox();
            this.btnRefreshUsers = new System.Windows.Forms.Button();
            this.cmbAccountStatus = new System.Windows.Forms.ComboBox();
            this.neonPanel4 = new BANK_WITH_C_.NeonPanel();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.lblAdminUsers = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.neonPanel3 = new BANK_WITH_C_.NeonPanel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.lblActiveUsers = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.neonPanel2 = new BANK_WITH_C_.NeonPanel();
            this.lblTotalUsersCount = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.neonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.neonPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            this.neonPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.neonPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.neonPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.neonPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUser
            // 
            this.dgvUser.AllowUserToAddRows = false;
            this.dgvUser.AllowUserToDeleteRows = false;
            this.dgvUser.AllowUserToResizeRows = false;
            this.dgvUser.BackgroundColor = System.Drawing.Color.White;
            this.dgvUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUser.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvUser.Location = new System.Drawing.Point(34, 322);
            this.dgvUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvUser.MultiSelect = false;
            this.dgvUser.Name = "dgvUser";
            this.dgvUser.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUser.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUser.Size = new System.Drawing.Size(1316, 467);
            this.dgvUser.TabIndex = 2;
            this.dgvUser.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label2.Font = new System.Drawing.Font("Impact", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Location = new System.Drawing.Point(565, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 43);
            this.label2.TabIndex = 3;
            this.label2.Text = "Manage";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.Location = new System.Drawing.Point(33, 43);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(145, 48);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Add User";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(1216, 43);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(133, 48);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(29, 23);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(72, 67);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 6;
            this.pictureBox5.TabStop = false;
            // 
            // neonPanel1
            // 
            this.neonPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel1.BorderRadius = 10;
            this.neonPanel1.BorderSize = 2;
            this.neonPanel1.BorderThickness = 2;
            this.neonPanel1.Controls.Add(this.label18);
            this.neonPanel1.Controls.Add(this.pictureBox7);
            this.neonPanel1.Controls.Add(this.label2);
            this.neonPanel1.Controls.Add(this.neonPanel6);
            this.neonPanel1.Controls.Add(this.neonPanel5);
            this.neonPanel1.Controls.Add(this.neonPanel4);
            this.neonPanel1.Controls.Add(this.neonPanel3);
            this.neonPanel1.Controls.Add(this.neonPanel2);
            this.neonPanel1.Controls.Add(this.btnExit);
            this.neonPanel1.Controls.Add(this.dgvUser);
            this.neonPanel1.Controls.Add(this.btnAdd);
            this.neonPanel1.ForeColor = System.Drawing.Color.White;
            this.neonPanel1.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel1.GlowSize = 8;
            this.neonPanel1.Location = new System.Drawing.Point(-2, 1);
            this.neonPanel1.Name = "neonPanel1";
            this.neonPanel1.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel1.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel1.Size = new System.Drawing.Size(1370, 914);
            this.neonPanel1.TabIndex = 7;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label18.Font = new System.Drawing.Font("Impact", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label18.Location = new System.Drawing.Point(694, 38);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(89, 43);
            this.label18.TabIndex = 215;
            this.label18.Text = "User";
            // 
            // pictureBox7
            // 
            this.pictureBox7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(456, 19);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(103, 85);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 175;
            this.pictureBox7.TabStop = false;
            // 
            // neonPanel6
            // 
            this.neonPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel6.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel6.BorderRadius = 10;
            this.neonPanel6.BorderSize = 2;
            this.neonPanel6.BorderThickness = 2;
            this.neonPanel6.Controls.Add(this.flpPagination);
            this.neonPanel6.Controls.Add(this.pictureBox8);
            this.neonPanel6.Controls.Add(this.cmbRowsPerPage);
            this.neonPanel6.Controls.Add(this.label6);
            this.neonPanel6.Controls.Add(this.lblShowingUsers);
            this.neonPanel6.ForeColor = System.Drawing.Color.White;
            this.neonPanel6.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel6.GlowSize = 8;
            this.neonPanel6.Location = new System.Drawing.Point(33, 797);
            this.neonPanel6.Name = "neonPanel6";
            this.neonPanel6.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel6.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel6.Size = new System.Drawing.Size(1316, 99);
            this.neonPanel6.TabIndex = 9;
            // 
            // flpPagination
            // 
            this.flpPagination.Location = new System.Drawing.Point(471, 28);
            this.flpPagination.Name = "flpPagination";
            this.flpPagination.Size = new System.Drawing.Size(365, 43);
            this.flpPagination.TabIndex = 175;
            this.flpPagination.Click += new System.EventHandler(this.PaginationButton_Click);
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(20, 21);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(63, 62);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox8.TabIndex = 174;
            this.pictureBox8.TabStop = false;
            // 
            // cmbRowsPerPage
            // 
            this.cmbRowsPerPage.FormattingEnabled = true;
            this.cmbRowsPerPage.Location = new System.Drawing.Point(1239, 40);
            this.cmbRowsPerPage.Name = "cmbRowsPerPage";
            this.cmbRowsPerPage.Size = new System.Drawing.Size(53, 21);
            this.cmbRowsPerPage.TabIndex = 173;
            this.cmbRowsPerPage.SelectedIndexChanged += new System.EventHandler(this.cmbRowsPerPage_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label6.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label6.Location = new System.Drawing.Point(1071, 40);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(129, 23);
            this.label6.TabIndex = 172;
            this.label6.Text = "Rows per page:";
            // 
            // lblShowingUsers
            // 
            this.lblShowingUsers.AutoSize = true;
            this.lblShowingUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.lblShowingUsers.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowingUsers.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lblShowingUsers.Location = new System.Drawing.Point(90, 40);
            this.lblShowingUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShowingUsers.Name = "lblShowingUsers";
            this.lblShowingUsers.Size = new System.Drawing.Size(149, 23);
            this.lblShowingUsers.TabIndex = 171;
            this.lblShowingUsers.Text = "lbl Showing users";
            // 
            // neonPanel5
            // 
            this.neonPanel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel5.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel5.BorderRadius = 10;
            this.neonPanel5.BorderSize = 2;
            this.neonPanel5.BorderThickness = 2;
            this.neonPanel5.Controls.Add(this.pictureBox9);
            this.neonPanel5.Controls.Add(this.label5);
            this.neonPanel5.Controls.Add(this.label7);
            this.neonPanel5.Controls.Add(this.txtSearchUsername);
            this.neonPanel5.Controls.Add(this.btnRefreshUsers);
            this.neonPanel5.Controls.Add(this.cmbAccountStatus);
            this.neonPanel5.ForeColor = System.Drawing.Color.White;
            this.neonPanel5.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel5.GlowSize = 8;
            this.neonPanel5.Location = new System.Drawing.Point(33, 222);
            this.neonPanel5.Name = "neonPanel5";
            this.neonPanel5.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel5.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel5.Size = new System.Drawing.Size(1316, 92);
            this.neonPanel5.TabIndex = 8;
            // 
            // pictureBox9
            // 
            this.pictureBox9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox9.Image")));
            this.pictureBox9.Location = new System.Drawing.Point(20, 25);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(43, 43);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox9.TabIndex = 176;
            this.pictureBox9.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label5.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label5.Location = new System.Drawing.Point(695, 37);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 23);
            this.label5.TabIndex = 173;
            this.label5.Text = "Account Status";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label7.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label7.Location = new System.Drawing.Point(67, 37);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 23);
            this.label7.TabIndex = 172;
            this.label7.Text = "Search Username";
            // 
            // txtSearchUsername
            // 
            this.txtSearchUsername.Location = new System.Drawing.Point(224, 40);
            this.txtSearchUsername.Name = "txtSearchUsername";
            this.txtSearchUsername.Size = new System.Drawing.Size(371, 20);
            this.txtSearchUsername.TabIndex = 13;
            this.txtSearchUsername.TextChanged += new System.EventHandler(this.txtSearchUsername_TextChanged);
            // 
            // btnRefreshUsers
            // 
            this.btnRefreshUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.btnRefreshUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshUsers.Font = new System.Drawing.Font("Franklin Gothic Medium", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshUsers.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnRefreshUsers.Location = new System.Drawing.Point(1123, 25);
            this.btnRefreshUsers.Name = "btnRefreshUsers";
            this.btnRefreshUsers.Size = new System.Drawing.Size(145, 49);
            this.btnRefreshUsers.TabIndex = 12;
            this.btnRefreshUsers.Text = "Refresh";
            this.btnRefreshUsers.UseVisualStyleBackColor = false;
            this.btnRefreshUsers.Click += new System.EventHandler(this.btnRefreshUsers_Click);
            // 
            // cmbAccountStatus
            // 
            this.cmbAccountStatus.FormattingEnabled = true;
            this.cmbAccountStatus.Location = new System.Drawing.Point(843, 40);
            this.cmbAccountStatus.Name = "cmbAccountStatus";
            this.cmbAccountStatus.Size = new System.Drawing.Size(182, 21);
            this.cmbAccountStatus.TabIndex = 0;
            this.cmbAccountStatus.SelectedIndexChanged += new System.EventHandler(this.cmbAccountStatus_SelectedIndexChanged);
            // 
            // neonPanel4
            // 
            this.neonPanel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel4.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel4.BorderRadius = 10;
            this.neonPanel4.BorderSize = 2;
            this.neonPanel4.BorderThickness = 2;
            this.neonPanel4.Controls.Add(this.pictureBox6);
            this.neonPanel4.Controls.Add(this.lblAdminUsers);
            this.neonPanel4.Controls.Add(this.label4);
            this.neonPanel4.ForeColor = System.Drawing.Color.White;
            this.neonPanel4.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel4.GlowSize = 8;
            this.neonPanel4.Location = new System.Drawing.Point(922, 110);
            this.neonPanel4.Name = "neonPanel4";
            this.neonPanel4.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel4.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel4.Size = new System.Drawing.Size(427, 112);
            this.neonPanel4.TabIndex = 7;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(30, 23);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(72, 67);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 175;
            this.pictureBox6.TabStop = false;
            // 
            // lblAdminUsers
            // 
            this.lblAdminUsers.AutoSize = true;
            this.lblAdminUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.lblAdminUsers.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminUsers.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lblAdminUsers.Location = new System.Drawing.Point(109, 56);
            this.lblAdminUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdminUsers.Name = "lblAdminUsers";
            this.lblAdminUsers.Size = new System.Drawing.Size(124, 23);
            this.lblAdminUsers.TabIndex = 174;
            this.lblAdminUsers.Text = "lblAdminUsers";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label4.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label4.Location = new System.Drawing.Point(109, 23);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 23);
            this.label4.TabIndex = 173;
            this.label4.Text = "Admin Users";
            // 
            // neonPanel3
            // 
            this.neonPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel3.BorderRadius = 10;
            this.neonPanel3.BorderSize = 2;
            this.neonPanel3.BorderThickness = 2;
            this.neonPanel3.Controls.Add(this.pictureBox4);
            this.neonPanel3.Controls.Add(this.lblActiveUsers);
            this.neonPanel3.Controls.Add(this.label3);
            this.neonPanel3.ForeColor = System.Drawing.Color.White;
            this.neonPanel3.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel3.GlowSize = 8;
            this.neonPanel3.Location = new System.Drawing.Point(476, 110);
            this.neonPanel3.Name = "neonPanel3";
            this.neonPanel3.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel3.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel3.Size = new System.Drawing.Size(427, 112);
            this.neonPanel3.TabIndex = 7;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(28, 23);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(72, 67);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 174;
            this.pictureBox4.TabStop = false;
            // 
            // lblActiveUsers
            // 
            this.lblActiveUsers.AutoSize = true;
            this.lblActiveUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.lblActiveUsers.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveUsers.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lblActiveUsers.Location = new System.Drawing.Point(118, 56);
            this.lblActiveUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActiveUsers.Name = "lblActiveUsers";
            this.lblActiveUsers.Size = new System.Drawing.Size(121, 23);
            this.lblActiveUsers.TabIndex = 173;
            this.lblActiveUsers.Text = "lblActiveUsers";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label3.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label3.Location = new System.Drawing.Point(118, 22);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 23);
            this.label3.TabIndex = 172;
            this.label3.Text = "Active Users";
            // 
            // neonPanel2
            // 
            this.neonPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.neonPanel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel2.BorderRadius = 10;
            this.neonPanel2.BorderSize = 2;
            this.neonPanel2.BorderThickness = 2;
            this.neonPanel2.Controls.Add(this.lblTotalUsersCount);
            this.neonPanel2.Controls.Add(this.label12);
            this.neonPanel2.Controls.Add(this.pictureBox5);
            this.neonPanel2.ForeColor = System.Drawing.Color.White;
            this.neonPanel2.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.neonPanel2.GlowSize = 8;
            this.neonPanel2.Location = new System.Drawing.Point(34, 110);
            this.neonPanel2.Name = "neonPanel2";
            this.neonPanel2.NeonColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.neonPanel2.Padding = new System.Windows.Forms.Padding(4);
            this.neonPanel2.Size = new System.Drawing.Size(427, 112);
            this.neonPanel2.TabIndex = 6;
            // 
            // lblTotalUsersCount
            // 
            this.lblTotalUsersCount.AutoSize = true;
            this.lblTotalUsersCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.lblTotalUsersCount.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUsersCount.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lblTotalUsersCount.Location = new System.Drawing.Point(124, 56);
            this.lblTotalUsersCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalUsersCount.Name = "lblTotalUsersCount";
            this.lblTotalUsersCount.Size = new System.Drawing.Size(162, 23);
            this.lblTotalUsersCount.TabIndex = 172;
            this.lblTotalUsersCount.Text = "lblTotalUsersCount";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(25)))), ((int)(((byte)(49)))));
            this.label12.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.label12.Location = new System.Drawing.Point(124, 22);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(98, 23);
            this.label12.TabIndex = 171;
            this.label12.Text = "Total Users";
            // 
            // frmManageUsers
            // 
            this.ClientSize = new System.Drawing.Size(1367, 910);
            this.Controls.Add(this.neonPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmManageUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmManageUsers_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.neonPanel1.ResumeLayout(false);
            this.neonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.neonPanel6.ResumeLayout(false);
            this.neonPanel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            this.neonPanel5.ResumeLayout(false);
            this.neonPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.neonPanel4.ResumeLayout(false);
            this.neonPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.neonPanel3.ResumeLayout(false);
            this.neonPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.neonPanel2.ResumeLayout(false);
            this.neonPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip cmsManageUser;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridView dgvUser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox pictureBox5;
        private NeonPanel neonPanel1;
        private NeonPanel neonPanel5;
        private NeonPanel neonPanel4;
        private NeonPanel neonPanel3;
        private NeonPanel neonPanel2;
        private NeonPanel neonPanel6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblShowingUsers;
        private System.Windows.Forms.ComboBox cmbAccountStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnRefreshUsers;
        private System.Windows.Forms.ComboBox cmbRowsPerPage;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearchUsername;
        private System.Windows.Forms.Label lblAdminUsers;
        private System.Windows.Forms.Label lblActiveUsers;
        private System.Windows.Forms.Label lblTotalUsersCount;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.FlowLayoutPanel flpPagination;
    }
}