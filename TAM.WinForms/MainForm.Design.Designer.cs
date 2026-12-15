namespace TAM.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            btnStart = new Button();
            btnStop = new Button();
            btnExport = new Button();
            lblInactiveUsers = new Label();
            pnlHeader = new Panel();
            lblTitle = new Label();
            label1 = new Label();
            lblSubtitle = new Label();
            pnlStatistics = new Panel();
            pnlStatics = new TableLayoutPanel();
            pnlTotalUsers = new Panel();
            lblTotalUsersTitel = new Label();
            lblTotalUsers = new Label();
            pnlActiveUsers = new Panel();
            pnlInactiveUsers = new Panel();
            lblInactiveUsersTitle = new Label();
            label2 = new Label();
            lblActiveUsersTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlHeader.SuspendLayout();
            pnlStatistics.SuspendLayout();
            pnlStatics.SuspendLayout();
            pnlTotalUsers.SuspendLayout();
            pnlActiveUsers.SuspendLayout();
            pnlInactiveUsers.SuspendLayout();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(0, 188);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Size = new Size(377, 233);
            dgvUsers.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.ActiveCaption;
            btnStart.Location = new Point(0, 426);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(161, 24);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start monitoring";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(167, 427);
            btnStop.Name = "btnStop";
            btnStop.RightToLeft = RightToLeft.No;
            btnStop.Size = new Size(129, 23);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stop monitoring";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(302, 426);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 23);
            btnExport.TabIndex = 3;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // lblInactiveUsers
            // 
            lblInactiveUsers.BackColor = Color.Transparent;
            lblInactiveUsers.Dock = DockStyle.Fill;
            lblInactiveUsers.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblInactiveUsers.ForeColor = Color.FromArgb(251, 191, 36);
            lblInactiveUsers.Location = new Point(0, 0);
            lblInactiveUsers.Margin = new Padding(0);
            lblInactiveUsers.Name = "lblInactiveUsers";
            lblInactiveUsers.Size = new Size(109, 84);
            lblInactiveUsers.TabIndex = 6;
            lblInactiveUsers.Text = "0";
            lblInactiveUsers.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(37, 42, 53);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(377, 67);
            pnlHeader.TabIndex = 8;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F);
            lblTitle.ForeColor = SystemColors.Control;
            lblTitle.Location = new Point(15, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 37);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Teams Activity Monitor";
            lblTitle.Click += this.label1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(369, 44);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 10;
            label1.Text = "label1";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.Silver;
            lblSubtitle.Location = new Point(19, 47);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(186, 19);
            lblSubtitle.TabIndex = 11;
            lblSubtitle.Text = "Real-time activity monitoring";
            // 
            // pnlStatistics
            // 
            pnlStatistics.BackColor = Color.FromArgb(23, 27, 36);
            pnlStatistics.Controls.Add(pnlStatics);
            pnlStatistics.Dock = DockStyle.Top;
            pnlStatistics.Location = new Point(0, 67);
            pnlStatistics.Name = "pnlStatistics";
            pnlStatistics.Padding = new Padding(10);
            pnlStatistics.Size = new Size(377, 114);
            pnlStatistics.TabIndex = 9;
            // 
            // pnlStatics
            // 
            pnlStatics.BackColor = Color.Transparent;
            pnlStatics.ColumnCount = 3;
            pnlStatics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            pnlStatics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            pnlStatics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            pnlStatics.Controls.Add(pnlInactiveUsers, 2, 0);
            pnlStatics.Controls.Add(pnlActiveUsers, 1, 0);
            pnlStatics.Controls.Add(pnlTotalUsers, 0, 0);
            pnlStatics.Dock = DockStyle.Fill;
            pnlStatics.Location = new Point(10, 10);
            pnlStatics.Name = "pnlStatics";
            pnlStatics.RowCount = 1;
            pnlStatics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlStatics.Size = new Size(357, 94);
            pnlStatics.TabIndex = 10;
            // 
            // pnlTotalUsers
            // 
            pnlTotalUsers.BackColor = Color.FromArgb(37, 42, 53);
            pnlTotalUsers.Controls.Add(lblTotalUsersTitel);
            pnlTotalUsers.Controls.Add(lblTotalUsers);
            pnlTotalUsers.Dock = DockStyle.Fill;
            pnlTotalUsers.Location = new Point(5, 5);
            pnlTotalUsers.Margin = new Padding(5);
            pnlTotalUsers.Name = "pnlTotalUsers";
            pnlTotalUsers.Size = new Size(109, 84);
            pnlTotalUsers.TabIndex = 10;
            // 
            // lblTotalUsersTitel
            // 
            lblTotalUsersTitel.BackColor = Color.Transparent;
            lblTotalUsersTitel.Dock = DockStyle.Top;
            lblTotalUsersTitel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalUsersTitel.ForeColor = Color.Silver;
            lblTotalUsersTitel.Location = new Point(0, 0);
            lblTotalUsersTitel.Margin = new Padding(5);
            lblTotalUsersTitel.Name = "lblTotalUsersTitel";
            lblTotalUsersTitel.Size = new Size(109, 25);
            lblTotalUsersTitel.TabIndex = 6;
            lblTotalUsersTitel.Text = "Total users";
            lblTotalUsersTitel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalUsers
            // 
            lblTotalUsers.Dock = DockStyle.Fill;
            lblTotalUsers.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalUsers.ForeColor = Color.White;
            lblTotalUsers.Location = new Point(0, 0);
            lblTotalUsers.Margin = new Padding(0);
            lblTotalUsers.Name = "lblTotalUsers";
            lblTotalUsers.Size = new Size(109, 84);
            lblTotalUsers.TabIndex = 7;
            lblTotalUsers.Text = "0";
            lblTotalUsers.TextAlign = ContentAlignment.MiddleCenter;
            lblTotalUsers.Click += this.lblTotalUsers_Click;
            // 
            // pnlActiveUsers
            // 
            pnlActiveUsers.BackColor = Color.FromArgb(37, 42, 53);
            pnlActiveUsers.Controls.Add(lblActiveUsersTitle);
            pnlActiveUsers.Controls.Add(label2);
            pnlActiveUsers.Dock = DockStyle.Fill;
            pnlActiveUsers.Location = new Point(124, 5);
            pnlActiveUsers.Margin = new Padding(5);
            pnlActiveUsers.Name = "pnlActiveUsers";
            pnlActiveUsers.Size = new Size(109, 84);
            pnlActiveUsers.TabIndex = 8;
            // 
            // pnlInactiveUsers
            // 
            pnlInactiveUsers.BackColor = Color.FromArgb(37, 42, 53);
            pnlInactiveUsers.Controls.Add(lblInactiveUsersTitle);
            pnlInactiveUsers.Controls.Add(lblInactiveUsers);
            pnlInactiveUsers.Dock = DockStyle.Fill;
            pnlInactiveUsers.Location = new Point(243, 5);
            pnlInactiveUsers.Margin = new Padding(5);
            pnlInactiveUsers.Name = "pnlInactiveUsers";
            pnlInactiveUsers.Size = new Size(109, 84);
            pnlInactiveUsers.TabIndex = 11;
            // 
            // lblInactiveUsersTitle
            // 
            lblInactiveUsersTitle.BackColor = Color.Transparent;
            lblInactiveUsersTitle.Dock = DockStyle.Top;
            lblInactiveUsersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInactiveUsersTitle.ForeColor = Color.Silver;
            lblInactiveUsersTitle.Location = new Point(0, 0);
            lblInactiveUsersTitle.Name = "lblInactiveUsersTitle";
            lblInactiveUsersTitle.Size = new Size(109, 25);
            lblInactiveUsersTitle.TabIndex = 0;
            lblInactiveUsersTitle.Text = "Inactive users";
            lblInactiveUsersTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(74, 222, 128);
            label2.Location = new Point(0, 0);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(109, 84);
            label2.TabIndex = 11;
            label2.Text = "0";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActiveUsersTitle
            // 
            lblActiveUsersTitle.BackColor = Color.Transparent;
            lblActiveUsersTitle.Dock = DockStyle.Top;
            lblActiveUsersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblActiveUsersTitle.ForeColor = Color.Silver;
            lblActiveUsersTitle.Location = new Point(0, 0);
            lblActiveUsersTitle.Margin = new Padding(5);
            lblActiveUsersTitle.Name = "lblActiveUsersTitle";
            lblActiveUsersTitle.Size = new Size(109, 25);
            lblActiveUsersTitle.TabIndex = 10;
            lblActiveUsersTitle.Text = "Active Users";
            lblActiveUsersTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(377, 452);
            Controls.Add(pnlStatistics);
            Controls.Add(pnlHeader);
            Controls.Add(btnExport);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(dgvUsers);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStatistics.ResumeLayout(false);
            pnlStatics.ResumeLayout(false);
            pnlTotalUsers.ResumeLayout(false);
            pnlActiveUsers.ResumeLayout(false);
            pnlInactiveUsers.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvUsers;
        private Button btnStart;
        private Button btnStop;
        private Button btnExport;
        private Label lblInactiveUsers;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label label1;
        private Label lblSubtitle;
        private Panel pnlStatistics;
        private TableLayoutPanel pnlStatics;
        private Panel pnlTotalUsers;
        private Label lblTotalUsersTitel;
        private Label lblTotalUsers;
        private Panel pnlActiveUsers;
        private Panel pnlInactiveUsers;
        private Label lblInactiveUsersTitle;
        private Label label2;
        private Label lblActiveUsersTitle;
    }
}
