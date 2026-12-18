namespace WinformGoshi.Forms.Dashboard
{
    partial class frmDemoDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dgvHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.pnlMonthSelector = new System.Windows.Forms.Panel();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlGridContainer = new System.Windows.Forms.Panel();
            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.pnlModeGroup = new System.Windows.Forms.Panel();
            this.pnlModeProgress = new System.Windows.Forms.Panel();
            this.pnlModeInventory = new System.Windows.Forms.Panel();
            this.pnlFilterGroup = new System.Windows.Forms.Panel();
            this.pnlFilterAll = new System.Windows.Forms.Panel();
            this.pnlFilterSlow = new System.Windows.Forms.Panel();
            this.pnlFilterStockWarn = new System.Windows.Forms.Panel();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.pnlSearchBox = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlAutoScroll = new System.Windows.Forms.Panel();
            this.cmsMonths = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.timerAutoScroll = new System.Windows.Forms.Timer(this.components);
            this.pnlTopHeader.SuspendLayout();
            this.pnlMainContent.SuspendLayout();
            this.pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.pnlModeGroup.SuspendLayout();
            this.pnlFilterGroup.SuspendLayout();
            this.pnlSearchBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(27)))), ((int)(((byte)(51)))));
            this.pnlTopHeader.Controls.Add(this.pnlMonthSelector);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Size = new System.Drawing.Size(1520, 64);
            this.pnlTopHeader.TabIndex = 0;
            // 
            // pnlMonthSelector
            // 
            this.pnlMonthSelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMonthSelector.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(27)))), ((int)(((byte)(51)))));
            this.pnlMonthSelector.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMonthSelector.Location = new System.Drawing.Point(1080, 15);
            this.pnlMonthSelector.Name = "pnlMonthSelector";
            this.pnlMonthSelector.Size = new System.Drawing.Size(236, 34);
            this.pnlMonthSelector.TabIndex = 0;
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlMainContent.Controls.Add(this.pnlGridContainer);
            this.pnlMainContent.Controls.Add(this.pnlSpacer);
            this.pnlMainContent.Controls.Add(this.pnlToolbar);
            this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainContent.Location = new System.Drawing.Point(0, 64);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Padding = new System.Windows.Forms.Padding(12, 10, 12, 12);
            this.pnlMainContent.Size = new System.Drawing.Size(1520, 756);
            this.pnlMainContent.TabIndex = 1;
            // 
            // pnlGridContainer
            // 
            this.pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlGridContainer.Controls.Add(this.dgvMatrix);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.Location = new System.Drawing.Point(12, 72);
            this.pnlGridContainer.Name = "pnlGridContainer";
            this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(2);
            this.pnlGridContainer.Size = new System.Drawing.Size(1496, 672);
            this.pnlGridContainer.TabIndex = 2;
            // 
            // dgvMatrix
            // 
            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.AllowUserToResizeColumns = false;
            this.dgvMatrix.AllowUserToResizeRows = false;
            this.dgvMatrix.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(34)))));
            this.dgvMatrix.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMatrix.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvMatrix.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dgvHeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            dgvHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dgvHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dgvHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            dgvHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dgvHeaderStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMatrix.ColumnHeadersDefaultCellStyle = dgvHeaderStyle;
            this.dgvMatrix.ColumnHeadersHeight = 46;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dgvCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(34)))));
            dgvCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dgvCellStyle.ForeColor = System.Drawing.Color.White;
            dgvCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(19)))), ((int)(((byte)(34)))));
            dgvCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMatrix.DefaultCellStyle = dgvCellStyle;
            this.dgvMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMatrix.EnableHeadersVisualStyles = false;
            this.dgvMatrix.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(35)))), ((int)(((byte)(57)))));
            this.dgvMatrix.Location = new System.Drawing.Point(2, 2);
            this.dgvMatrix.MultiSelect = false;
            this.dgvMatrix.Name = "dgvMatrix";
            this.dgvMatrix.ReadOnly = true;
            this.dgvMatrix.RowHeadersVisible = false;
            this.dgvMatrix.RowTemplate.Height = 48;
            this.dgvMatrix.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvMatrix.ShowCellToolTips = false;
            this.dgvMatrix.Size = new System.Drawing.Size(1492, 668);
            this.dgvMatrix.StandardTab = true;
            this.dgvMatrix.TabIndex = 0;
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Location = new System.Drawing.Point(12, 62);
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Size = new System.Drawing.Size(1496, 10);
            this.pnlSpacer.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlToolbar.Controls.Add(this.pnlAutoScroll);
            this.pnlToolbar.Controls.Add(this.pnlSearchBox);
            this.pnlToolbar.Controls.Add(this.pnlLegend);
            this.pnlToolbar.Controls.Add(this.pnlFilterGroup);
            this.pnlToolbar.Controls.Add(this.pnlModeGroup);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(12, 10);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1496, 52);
            this.pnlToolbar.TabIndex = 0;
            // 
            // pnlModeGroup
            // 
            this.pnlModeGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlModeGroup.Controls.Add(this.pnlModeInventory);
            this.pnlModeGroup.Controls.Add(this.pnlModeProgress);
            this.pnlModeGroup.Location = new System.Drawing.Point(312, 9);
            this.pnlModeGroup.Name = "pnlModeGroup";
            this.pnlModeGroup.Size = new System.Drawing.Size(288, 34);
            this.pnlModeGroup.TabIndex = 0;
            // 
            // pnlModeProgress
            // 
            this.pnlModeProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlModeProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlModeProgress.Location = new System.Drawing.Point(4, 4);
            this.pnlModeProgress.Name = "pnlModeProgress";
            this.pnlModeProgress.Size = new System.Drawing.Size(124, 26);
            this.pnlModeProgress.TabIndex = 0;
            // 
            // pnlModeInventory
            // 
            this.pnlModeInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlModeInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlModeInventory.Location = new System.Drawing.Point(132, 4);
            this.pnlModeInventory.Name = "pnlModeInventory";
            this.pnlModeInventory.Size = new System.Drawing.Size(152, 26);
            this.pnlModeInventory.TabIndex = 1;
            // 
            // pnlFilterGroup
            // 
            this.pnlFilterGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlFilterGroup.Controls.Add(this.pnlFilterStockWarn);
            this.pnlFilterGroup.Controls.Add(this.pnlFilterSlow);
            this.pnlFilterGroup.Controls.Add(this.pnlFilterAll);
            this.pnlFilterGroup.Location = new System.Drawing.Point(610, 9);
            this.pnlFilterGroup.Name = "pnlFilterGroup";
            this.pnlFilterGroup.Size = new System.Drawing.Size(272, 34);
            this.pnlFilterGroup.TabIndex = 1;
            // 
            // pnlFilterAll
            // 
            this.pnlFilterAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlFilterAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFilterAll.Location = new System.Drawing.Point(4, 4);
            this.pnlFilterAll.Name = "pnlFilterAll";
            this.pnlFilterAll.Size = new System.Drawing.Size(58, 26);
            this.pnlFilterAll.TabIndex = 0;
            // 
            // pnlFilterSlow
            // 
            this.pnlFilterSlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlFilterSlow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFilterSlow.Location = new System.Drawing.Point(66, 4);
            this.pnlFilterSlow.Name = "pnlFilterSlow";
            this.pnlFilterSlow.Size = new System.Drawing.Size(100, 26);
            this.pnlFilterSlow.TabIndex = 1;
            // 
            // pnlFilterStockWarn
            // 
            this.pnlFilterStockWarn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.pnlFilterStockWarn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFilterStockWarn.Location = new System.Drawing.Point(170, 4);
            this.pnlFilterStockWarn.Name = "pnlFilterStockWarn";
            this.pnlFilterStockWarn.Size = new System.Drawing.Size(98, 26);
            this.pnlFilterStockWarn.TabIndex = 2;
            // 
            // pnlLegend
            // 
            this.pnlLegend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlLegend.Location = new System.Drawing.Point(890, 9);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(372, 34);
            this.pnlLegend.TabIndex = 2;
            // 
            // pnlSearchBox
            // 
            this.pnlSearchBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlSearchBox.Controls.Add(this.txtSearch);
            this.pnlSearchBox.Location = new System.Drawing.Point(1180, 9);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.Size = new System.Drawing.Size(148, 34);
            this.pnlSearchBox.TabIndex = 3;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.txtSearch.Location = new System.Drawing.Point(28, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(112, 16);
            this.txtSearch.TabIndex = 0;
            // 
            // pnlAutoScroll
            // 
            this.pnlAutoScroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlAutoScroll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlAutoScroll.Location = new System.Drawing.Point(1338, 9);
            this.pnlAutoScroll.Name = "pnlAutoScroll";
            this.pnlAutoScroll.Size = new System.Drawing.Size(148, 34);
            this.pnlAutoScroll.TabIndex = 4;
            // 
            // cmsMonths
            // 
            this.cmsMonths.Name = "cmsMonths";
            this.cmsMonths.Size = new System.Drawing.Size(210, 4);
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            // 
            // timerAutoScroll
            // 
            this.timerAutoScroll.Interval = 1200;
            // 
            // frmDemoDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.ClientSize = new System.Drawing.Size(1520, 820);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlTopHeader);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1120, 620);
            this.Name = "frmDemoDashboard";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOSHI PRODUCTION DX - Ma trận tiến độ & tồn kho";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlMainContent.ResumeLayout(false);
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlModeGroup.ResumeLayout(false);
            this.pnlFilterGroup.ResumeLayout(false);
            this.pnlSearchBox.ResumeLayout(false);
            this.pnlSearchBox.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Panel pnlMonthSelector;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlModeGroup;
        private System.Windows.Forms.Panel pnlModeProgress;
        private System.Windows.Forms.Panel pnlModeInventory;
        private System.Windows.Forms.Panel pnlFilterGroup;
        private System.Windows.Forms.Panel pnlFilterAll;
        private System.Windows.Forms.Panel pnlFilterSlow;
        private System.Windows.Forms.Panel pnlFilterStockWarn;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlAutoScroll;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlGridContainer;
        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.ContextMenuStrip cmsMonths;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Timer timerAutoScroll;
    }
}
