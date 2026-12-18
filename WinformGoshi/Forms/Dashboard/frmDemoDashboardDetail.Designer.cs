namespace WinformGoshi.Forms.Dashboard
{
    partial class frmDemoDashboardDetail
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
            this.components = new System.ComponentModel.Container();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.pnlBreadcrumb = new System.Windows.Forms.Panel();
            this.pnlMonthSelector = new System.Windows.Forms.Panel();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlLinesHost = new System.Windows.Forms.Panel();
            this.pnlSectionHeader = new System.Windows.Forms.Panel();
            this.pnlSpacerAfterInv = new System.Windows.Forms.Panel();
            this.pnlInventoryBar = new System.Windows.Forms.Panel();
            this.pnlStockLedgerBtn = new System.Windows.Forms.Panel();
            this.pnlSpacerBeforeInv = new System.Windows.Forms.Panel();
            this.pnlKpiRow = new System.Windows.Forms.Panel();
            this.pnlKpiPlan = new System.Windows.Forms.Panel();
            this.pnlKpiGross = new System.Windows.Forms.Panel();
            this.pnlKpiNg = new System.Windows.Forms.Panel();
            this.pnlKpiOk = new System.Windows.Forms.Panel();
            this.pnlSpacerMid = new System.Windows.Forms.Panel();
            this.pnlModelBanner = new System.Windows.Forms.Panel();
            this.pnlBackBtn = new System.Windows.Forms.Panel();
            this.pnlShiftGroup = new System.Windows.Forms.Panel();
            this.pnlShiftAll = new System.Windows.Forms.Panel();
            this.pnlShiftDay = new System.Windows.Forms.Panel();
            this.pnlShiftNight = new System.Windows.Forms.Panel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.pnlTopHeader.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlInventoryBar.SuspendLayout();
            this.pnlKpiRow.SuspendLayout();
            this.pnlModelBanner.SuspendLayout();
            this.pnlShiftGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(27)))), ((int)(((byte)(51)))));
            this.pnlTopHeader.Controls.Add(this.pnlBreadcrumb);
            this.pnlTopHeader.Controls.Add(this.pnlMonthSelector);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Size = new System.Drawing.Size(1520, 64);
            this.pnlTopHeader.TabIndex = 0;
            // 
            // pnlBreadcrumb
            // 
            this.pnlBreadcrumb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBreadcrumb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(27)))), ((int)(((byte)(51)))));
            this.pnlBreadcrumb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBreadcrumb.Location = new System.Drawing.Point(840, 17);
            this.pnlBreadcrumb.Name = "pnlBreadcrumb";
            this.pnlBreadcrumb.Size = new System.Drawing.Size(222, 30);
            this.pnlBreadcrumb.TabIndex = 0;
            // 
            // pnlMonthSelector
            // 
            this.pnlMonthSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMonthSelector.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(27)))), ((int)(((byte)(51)))));
            this.pnlMonthSelector.Location = new System.Drawing.Point(1078, 15);
            this.pnlMonthSelector.Name = "pnlMonthSelector";
            this.pnlMonthSelector.Size = new System.Drawing.Size(230, 34);
            this.pnlMonthSelector.TabIndex = 1;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlMainContent.Controls.Add(this.pnlLinesHost);
            this.pnlMainContent.Controls.Add(this.pnlSectionHeader);
            this.pnlMainContent.Controls.Add(this.pnlSpacerAfterInv);
            this.pnlMainContent.Controls.Add(this.pnlInventoryBar);
            this.pnlMainContent.Controls.Add(this.pnlSpacerBeforeInv);
            this.pnlMainContent.Controls.Add(this.pnlKpiRow);
            this.pnlMainContent.Controls.Add(this.pnlSpacerMid);
            this.pnlMainContent.Controls.Add(this.pnlModelBanner);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 64);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.pnlMainContent.Size = new System.Drawing.Size(1520, 756);
            this.pnlMainContent.TabIndex = 1;
            // 
            // pnlLinesHost
            // 
            this.pnlLinesHost.AutoScroll = true;
            this.pnlLinesHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlLinesHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLinesHost.Location = new System.Drawing.Point(16, 342);
            this.pnlLinesHost.Name = "pnlLinesHost";
            this.pnlLinesHost.Size = new System.Drawing.Size(1488, 400);
            this.pnlLinesHost.TabIndex = 7;
            // 
            // pnlSectionHeader
            // 
            this.pnlSectionHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlSectionHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSectionHeader.Location = new System.Drawing.Point(16, 304);
            this.pnlSectionHeader.Name = "pnlSectionHeader";
            this.pnlSectionHeader.Size = new System.Drawing.Size(1488, 38);
            this.pnlSectionHeader.TabIndex = 6;
            // 
            // pnlSpacerAfterInv
            // 
            this.pnlSpacerAfterInv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlSpacerAfterInv.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacerAfterInv.Location = new System.Drawing.Point(16, 296);
            this.pnlSpacerAfterInv.Name = "pnlSpacerAfterInv";
            this.pnlSpacerAfterInv.Size = new System.Drawing.Size(1488, 8);
            this.pnlSpacerAfterInv.TabIndex = 5;
            // 
            // pnlInventoryBar
            // 
            this.pnlInventoryBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlInventoryBar.Controls.Add(this.pnlStockLedgerBtn);
            this.pnlInventoryBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInventoryBar.Location = new System.Drawing.Point(16, 214);
            this.pnlInventoryBar.Name = "pnlInventoryBar";
            this.pnlInventoryBar.Size = new System.Drawing.Size(1488, 82);
            this.pnlInventoryBar.TabIndex = 4;
            // 
            // pnlStockLedgerBtn
            // 
            this.pnlStockLedgerBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStockLedgerBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlStockLedgerBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlStockLedgerBtn.Location = new System.Drawing.Point(1352, 22);
            this.pnlStockLedgerBtn.Name = "pnlStockLedgerBtn";
            this.pnlStockLedgerBtn.Size = new System.Drawing.Size(118, 38);
            this.pnlStockLedgerBtn.TabIndex = 0;
            // 
            // pnlSpacerBeforeInv
            // 
            this.pnlSpacerBeforeInv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlSpacerBeforeInv.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacerBeforeInv.Location = new System.Drawing.Point(16, 204);
            this.pnlSpacerBeforeInv.Name = "pnlSpacerBeforeInv";
            this.pnlSpacerBeforeInv.Size = new System.Drawing.Size(1488, 10);
            this.pnlSpacerBeforeInv.TabIndex = 3;
            // 
            // pnlKpiRow
            // 
            this.pnlKpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlKpiRow.Controls.Add(this.pnlKpiPlan);
            this.pnlKpiRow.Controls.Add(this.pnlKpiGross);
            this.pnlKpiRow.Controls.Add(this.pnlKpiNg);
            this.pnlKpiRow.Controls.Add(this.pnlKpiOk);
            this.pnlKpiRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpiRow.Location = new System.Drawing.Point(16, 100);
            this.pnlKpiRow.Name = "pnlKpiRow";
            this.pnlKpiRow.Size = new System.Drawing.Size(1488, 104);
            this.pnlKpiRow.TabIndex = 2;
            // 
            // pnlKpiPlan
            // 
            this.pnlKpiPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlKpiPlan.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiPlan.Name = "pnlKpiPlan";
            this.pnlKpiPlan.Size = new System.Drawing.Size(360, 104);
            this.pnlKpiPlan.TabIndex = 0;
            // 
            // pnlKpiGross
            // 
            this.pnlKpiGross.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlKpiGross.Location = new System.Drawing.Point(376, 0);
            this.pnlKpiGross.Name = "pnlKpiGross";
            this.pnlKpiGross.Size = new System.Drawing.Size(360, 104);
            this.pnlKpiGross.TabIndex = 1;
            // 
            // pnlKpiNg
            // 
            this.pnlKpiNg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlKpiNg.Location = new System.Drawing.Point(752, 0);
            this.pnlKpiNg.Name = "pnlKpiNg";
            this.pnlKpiNg.Size = new System.Drawing.Size(360, 104);
            this.pnlKpiNg.TabIndex = 2;
            // 
            // pnlKpiOk
            // 
            this.pnlKpiOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlKpiOk.Location = new System.Drawing.Point(1128, 0);
            this.pnlKpiOk.Name = "pnlKpiOk";
            this.pnlKpiOk.Size = new System.Drawing.Size(360, 104);
            this.pnlKpiOk.TabIndex = 3;
            // 
            // pnlSpacerMid
            // 
            this.pnlSpacerMid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlSpacerMid.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacerMid.Location = new System.Drawing.Point(16, 88);
            this.pnlSpacerMid.Name = "pnlSpacerMid";
            this.pnlSpacerMid.Size = new System.Drawing.Size(1488, 12);
            this.pnlSpacerMid.TabIndex = 1;
            // 
            // pnlModelBanner
            // 
            this.pnlModelBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlModelBanner.Controls.Add(this.pnlBackBtn);
            this.pnlModelBanner.Controls.Add(this.pnlShiftGroup);
            this.pnlModelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlModelBanner.Location = new System.Drawing.Point(16, 12);
            this.pnlModelBanner.Name = "pnlModelBanner";
            this.pnlModelBanner.Size = new System.Drawing.Size(1488, 76);
            this.pnlModelBanner.TabIndex = 0;
            // 
            // pnlBackBtn
            // 
            this.pnlBackBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlBackBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBackBtn.Location = new System.Drawing.Point(18, 19);
            this.pnlBackBtn.Name = "pnlBackBtn";
            this.pnlBackBtn.Size = new System.Drawing.Size(156, 38);
            this.pnlBackBtn.TabIndex = 0;
            // 
            // pnlShiftGroup
            // 
            this.pnlShiftGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlShiftGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlShiftGroup.Controls.Add(this.pnlShiftAll);
            this.pnlShiftGroup.Controls.Add(this.pnlShiftDay);
            this.pnlShiftGroup.Controls.Add(this.pnlShiftNight);
            this.pnlShiftGroup.Location = new System.Drawing.Point(1046, 17);
            this.pnlShiftGroup.Name = "pnlShiftGroup";
            this.pnlShiftGroup.Size = new System.Drawing.Size(424, 42);
            this.pnlShiftGroup.TabIndex = 1;
            // 
            // pnlShiftAll
            // 
            this.pnlShiftAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlShiftAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlShiftAll.Location = new System.Drawing.Point(78, 5);
            this.pnlShiftAll.Name = "pnlShiftAll";
            this.pnlShiftAll.Size = new System.Drawing.Size(80, 32);
            this.pnlShiftAll.TabIndex = 0;
            // 
            // pnlShiftDay
            // 
            this.pnlShiftDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlShiftDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlShiftDay.Location = new System.Drawing.Point(164, 5);
            this.pnlShiftDay.Name = "pnlShiftDay";
            this.pnlShiftDay.Size = new System.Drawing.Size(134, 32);
            this.pnlShiftDay.TabIndex = 1;
            // 
            // pnlShiftNight
            // 
            this.pnlShiftNight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlShiftNight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlShiftNight.Location = new System.Drawing.Point(304, 5);
            this.pnlShiftNight.Name = "pnlShiftNight";
            this.pnlShiftNight.Size = new System.Drawing.Size(112, 32);
            this.pnlShiftNight.TabIndex = 2;
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            // 
            // frmDemoDashboardDetail
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.ClientSize = new System.Drawing.Size(1520, 820);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlTopHeader);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1120, 660);
            this.Name = "frmDemoDashboardDetail";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOSHI PRODUCTION DX - Chi tiết sản xuất theo Model";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlInventoryBar.ResumeLayout(false);
            this.pnlKpiRow.ResumeLayout(false);
            this.pnlModelBanner.ResumeLayout(false);
            this.pnlShiftGroup.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Panel pnlBreadcrumb;
        private System.Windows.Forms.Panel pnlMonthSelector;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlModelBanner;
        private System.Windows.Forms.Panel pnlBackBtn;
        private System.Windows.Forms.Panel pnlShiftGroup;
        private System.Windows.Forms.Panel pnlShiftAll;
        private System.Windows.Forms.Panel pnlShiftDay;
        private System.Windows.Forms.Panel pnlShiftNight;
        private System.Windows.Forms.Panel pnlSpacerMid;
        private System.Windows.Forms.Panel pnlKpiRow;
        private System.Windows.Forms.Panel pnlKpiPlan;
        private System.Windows.Forms.Panel pnlKpiGross;
        private System.Windows.Forms.Panel pnlKpiNg;
        private System.Windows.Forms.Panel pnlKpiOk;
        private System.Windows.Forms.Panel pnlSpacerBeforeInv;
        private System.Windows.Forms.Panel pnlInventoryBar;
        private System.Windows.Forms.Panel pnlStockLedgerBtn;
        private System.Windows.Forms.Panel pnlSpacerAfterInv;
        private System.Windows.Forms.Panel pnlSectionHeader;
        private System.Windows.Forms.Panel pnlLinesHost;
        private System.Windows.Forms.Timer timerClock;
    }
}
