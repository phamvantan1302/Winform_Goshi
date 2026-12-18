using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using WinformGoshi.Sevices.dashboard;
using static WinformGoshi.Models.dashboard.frmDashboardProduction;

namespace WinformGoshi.Forms.Dashboard
{
    public partial class frmDemoDashboard : Form
    {
        #region Palette & Fonts

        private static readonly Color ColBgOuter = Color.FromArgb(7, 12, 23);
        private static readonly Color ColTopBarLeft = Color.FromArgb(8, 22, 44);
        private static readonly Color ColTopBarMid = Color.FromArgb(12, 33, 66);
        private static readonly Color ColTopBarBorder = Color.FromArgb(22, 44, 78);

        private static readonly Color ColCardBg = Color.FromArgb(13, 22, 40);
        private static readonly Color ColCardBorder = Color.FromArgb(28, 43, 69);
        private static readonly Color ColControlDark = Color.FromArgb(8, 15, 30);
        private static readonly Color ColControlBorder = Color.FromArgb(33, 50, 77);
        private static readonly Color ColModeGroupBorder = Color.FromArgb(26, 78, 108);

        private static readonly Color ColLogoTop = Color.FromArgb(26, 40, 94);
        private static readonly Color ColLogoBottom = Color.FromArgb(16, 25, 60);
        private static readonly Color ColLogoBorder = Color.FromArgb(59, 95, 192);

        private static readonly Color ColSkyText = Color.FromArgb(56, 189, 248);
        private static readonly Color ColCyanText = Color.FromArgb(34, 211, 238);
        private static readonly Color ColSkySolid = Color.FromArgb(2, 132, 199);
        private static readonly Color ColCyanSolid = Color.FromArgb(8, 145, 178);
        private static readonly Color ColSkyAccent = Color.FromArgb(14, 165, 233);

        private static readonly Color ColTvBadgeBg = Color.FromArgb(10, 55, 89);
        private static readonly Color ColTvBadgeBorder = Color.FromArgb(24, 108, 158);
        private static readonly Color ColTvBadgeText = Color.FromArgb(125, 211, 252);

        private static readonly Color ColOnlineBg = Color.FromArgb(11, 46, 43);
        private static readonly Color ColOnlineBorder = Color.FromArgb(22, 111, 95);
        private static readonly Color ColOnlineText = Color.FromArgb(52, 211, 153);
        private static readonly Color ColOnlineDot = Color.FromArgb(16, 185, 129);

        private static readonly Color ColGridHeaderBg = Color.FromArgb(13, 22, 40);
        private static readonly Color ColHeaderBottomLine = Color.FromArgb(30, 49, 77);
        private static readonly Color ColSundayHeaderBg = Color.FromArgb(73, 6, 26);
        private static readonly Color ColSundayHeaderBorder = Color.FromArgb(225, 29, 72);
        private static readonly Color ColSundayHeaderSub = Color.FromArgb(251, 113, 133);
        private static readonly Color ColSundayCellBg = Color.FromArgb(19, 13, 27);

        private static readonly Color ColGroupRowBg = Color.FromArgb(26, 37, 56);
        private static readonly Color ColGroupRowBorder = Color.FromArgb(38, 54, 80);

        private static readonly Color ColRowEven = Color.FromArgb(11, 19, 34);
        private static readonly Color ColRowOdd = Color.FromArgb(14, 23, 41);
        private static readonly Color ColRowHover = Color.FromArgb(18, 30, 52);
        private static readonly Color ColRowTodayBg = Color.FromArgb(13, 32, 57);
        private static readonly Color ColGridLine = Color.FromArgb(22, 35, 57);
        private static readonly Color ColFrozenDivider = Color.FromArgb(32, 49, 76);

        private static readonly Color ColPillGreen = Color.FromArgb(15, 160, 116);
        private static readonly Color ColPillGreenHover = Color.FromArgb(21, 186, 136);
        private static readonly Color ColPillGreenPressed = Color.FromArgb(11, 130, 94);

        private static readonly Color ColPillAmber = Color.FromArgb(245, 158, 11);
        private static readonly Color ColPillAmberHover = Color.FromArgb(251, 191, 36);
        private static readonly Color ColPillAmberPressed = Color.FromArgb(217, 119, 6);
        private static readonly Color ColPillAmberText = Color.FromArgb(15, 23, 42);

        private static readonly Color ColPillRed = Color.FromArgb(225, 29, 72);
        private static readonly Color ColPillRedHover = Color.FromArgb(244, 63, 94);
        private static readonly Color ColPillRedPressed = Color.FromArgb(190, 18, 60);

        private static readonly Color ColPillEmpty = Color.FromArgb(23, 34, 52);
        private static readonly Color ColPillEmptyBorder = Color.FromArgb(35, 50, 74);
        private static readonly Color ColPillEmptyHover = Color.FromArgb(31, 47, 72);
        private static readonly Color ColPillEmptyText = Color.FromArgb(100, 116, 139);

        private static readonly Color ColInvSafeBg = Color.FromArgb(12, 42, 59);
        private static readonly Color ColInvSafeHover = Color.FromArgb(16, 56, 78);
        private static readonly Color ColInvSafeBorder = Color.FromArgb(14, 116, 144);
        private static readonly Color ColInvSafeText = Color.FromArgb(103, 232, 249);

        private static readonly Color ColInvLowBg = Color.FromArgb(62, 14, 30);
        private static readonly Color ColInvLowHover = Color.FromArgb(84, 19, 40);
        private static readonly Color ColInvLowBorder = Color.FromArgb(225, 29, 72);
        private static readonly Color ColInvLowText = Color.FromArgb(253, 164, 175);

        private static readonly Color ColInvHighBg = Color.FromArgb(58, 37, 11);
        private static readonly Color ColInvHighHover = Color.FromArgb(78, 50, 15);
        private static readonly Color ColInvHighBorder = Color.FromArgb(217, 119, 6);
        private static readonly Color ColInvHighText = Color.FromArgb(253, 224, 71);

        private static readonly Color ColFilterAllActive = Color.FromArgb(51, 65, 85);
        private static readonly Color ColAmberText = Color.FromArgb(251, 191, 36);
        private static readonly Color ColRoseText = Color.FromArgb(251, 113, 133);
        private static readonly Color ColEmeraldText = Color.FromArgb(52, 211, 153);
        private static readonly Color ColTextWhite = Color.FromArgb(248, 250, 252);
        private static readonly Color ColTextLight = Color.FromArgb(203, 213, 225);
        private static readonly Color ColTextMuted = Color.FromArgb(148, 163, 184);
        private static readonly Color ColTextSubtle = Color.FromArgb(100, 116, 139);

        // Cached fonts (disposed cleanly on Disposed)
        private readonly Font _fntLogo = new Font("Segoe UI", 16f, FontStyle.Bold);
        private readonly Font _fntAppTitle = new Font("Segoe UI", 13.5f, FontStyle.Bold);
        private readonly Font _fntAppSub = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private readonly Font _fntBadge = new Font("Segoe UI", 7.4f, FontStyle.Bold);
        private readonly Font _fntClock = new Font("Consolas", 15f, FontStyle.Bold);
        private readonly Font _fntClockSub = new Font("Segoe UI", 7.8f, FontStyle.Bold);
        private readonly Font _fntMonthLabel = new Font("Segoe UI", 7.6f, FontStyle.Bold);
        private readonly Font _fntMonthValue = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        private readonly Font _fntToolbarTitle = new Font("Segoe UI", 9.4f, FontStyle.Bold);
        private readonly Font _fntToolbarCount = new Font("Segoe UI", 9.8f, FontStyle.Bold);
        private readonly Font _fntFilter = new Font("Segoe UI", 7.9f, FontStyle.Bold);
        private readonly Font _fntLegend = new Font("Segoe UI", 7.6f, FontStyle.Bold);
        private readonly Font _fntAutoScroll = new Font("Segoe UI", 7.9f, FontStyle.Bold);

        private readonly Font _fntGridHeader = new Font("Segoe UI", 7.9f, FontStyle.Bold);
        private readonly Font _fntDayHeader = new Font("Segoe UI", 8.6f, FontStyle.Bold);
        private readonly Font _fntDaySub = new Font("Segoe UI", 6.8f, FontStyle.Bold);
        private readonly Font _fntTodayBadge = new Font("Segoe UI", 6.2f, FontStyle.Bold);

        private readonly Font _fntGroupTitle = new Font("Segoe UI", 8.2f, FontStyle.Bold);
        private readonly Font _fntGroupCount = new Font("Segoe UI", 7.8f, FontStyle.Regular);

        private readonly Font _fntModelCode = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        private readonly Font _fntModelCt = new Font("Segoe UI", 7.1f, FontStyle.Regular);
        private readonly Font _fntStockVal = new Font("Consolas", 10.6f, FontStyle.Bold);
        private readonly Font _fntStockUnit = new Font("Segoe UI", 7.0f, FontStyle.Regular);
        private readonly Font _fntStockStatus = new Font("Segoe UI", 7.1f, FontStyle.Bold);
        private readonly Font _fntTotalAct = new Font("Consolas", 9.6f, FontStyle.Bold);
        private readonly Font _fntTotalPlan = new Font("Consolas", 7.6f, FontStyle.Regular);
        private readonly Font _fntTotalPct = new Font("Segoe UI", 7.6f, FontStyle.Bold);

        private readonly Font _fntPillPct = new Font("Segoe UI", 7.9f, FontStyle.Bold);
        private readonly Font _fntPillPctSmall = new Font("Segoe UI", 6.9f, FontStyle.Bold);

        #endregion

        #region State & Data

        private enum MatrixDisplayMode
        {
            ProgressPercent = 0,
            DailyInventory = 1
        }

        private enum ModelFilterMode
        {
            All = 0,
            SlowOnly = 1,
            StockWarning = 2
        }

        private const string SearchPlaceholder = "Tìm Model...";

        private DateTime CurrentToday => DateTime.Today;
        private DateTime _lastObservedDate = DateTime.Today;
        private int _selectedYear = DateTime.Today.Year;
        private int _selectedMonth = DateTime.Today.Month;

        private MatrixDisplayMode _displayMode = MatrixDisplayMode.ProgressPercent;
        private ModelFilterMode _filterMode = ModelFilterMode.All;
        private bool _autoScrollEnabled = false;
        private int _autoScrollDirection = 1; // 1 = cuộn xuống, -1 = cuộn ngược lên
        private bool _isSearchPlaceholder = true;
        private bool _searchFocused = false;
        private bool _hoverMonth = false;
        private bool _hoverModeProgress = false;
        private bool _hoverModeInventory = false;
        private bool _hoverFilterAll = false;
        private bool _hoverFilterSlow = false;
        private bool _hoverFilterStock = false;
        private bool _hoverAutoScroll = false;

        private int _hoverRow = -1;
        private int _hoverCol = -1;
        private int _pressedRow = -1;
        private int _pressedCol = -1;
        private bool _mouseInsideGrid = false;
        private bool _isClosing = false;
        private bool _fontsDisposed = false;

        private OnlineLineSummary _onlineSummary = new OnlineLineSummary { OnlineCount = 10, TotalCount = 10 };
        private List<ModelProductionRow> _allRows = new List<ModelProductionRow>();
        private List<ModelProductionRow> _filteredRows = new List<ModelProductionRow>();

        #endregion

        public frmDemoDashboard()
        {
            InitializeComponent();

            EnableDoubleBuffering();
            ConfigureMonthDropdown();
            ConfigureSearchBox();
            WireEvents();

            LoadMonthData(_selectedYear, _selectedMonth);
            LayoutHeaderControls();
            LayoutToolbarControls();
            UpdateGridColumnWidths();

            timerClock.Start();
        }

        private void EnableDoubleBuffering()
        {
            SetDoubleBuffered(this);
            SetDoubleBuffered(pnlTopHeader);
            SetDoubleBuffered(pnlMonthSelector);
            SetDoubleBuffered(pnlMainContent);
            SetDoubleBuffered(pnlToolbar);
            SetDoubleBuffered(pnlModeGroup);
            SetDoubleBuffered(pnlModeProgress);
            SetDoubleBuffered(pnlModeInventory);
            SetDoubleBuffered(pnlFilterGroup);
            SetDoubleBuffered(pnlFilterAll);
            SetDoubleBuffered(pnlFilterSlow);
            SetDoubleBuffered(pnlFilterStockWarn);
            SetDoubleBuffered(pnlLegend);
            SetDoubleBuffered(pnlSearchBox);
            SetDoubleBuffered(pnlAutoScroll);
            SetDoubleBuffered(pnlGridContainer);
            SetDoubleBuffered(dgvMatrix);
        }

        private static void SetDoubleBuffered(Control ctrl)
        {
            if (ctrl == null) return;
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                ctrl,
                new object[] { true });
        }

        private void WireEvents()
        {
            // Top header & month selector
            pnlTopHeader.Paint += PnlTopHeader_Paint;
            pnlTopHeader.Resize += (s, e) => { if (!_isClosing && !_fontsDisposed && !this.IsDisposed) { LayoutHeaderControls(); pnlTopHeader.Invalidate(); } };

            pnlMonthSelector.Paint += PnlMonthSelector_Paint;
            pnlMonthSelector.MouseEnter += (s, e) => { _hoverMonth = true; pnlMonthSelector.Invalidate(); };
            pnlMonthSelector.MouseLeave += (s, e) => { _hoverMonth = false; pnlMonthSelector.Invalidate(); };
            pnlMonthSelector.Click += PnlMonthSelector_Click;

            // Toolbar
            pnlToolbar.Paint += PnlToolbar_Paint;
            pnlToolbar.Resize += (s, e) => { if (!_isClosing && !_fontsDisposed && !this.IsDisposed) { LayoutToolbarControls(); pnlToolbar.Invalidate(); } };

            // Mode toggle
            pnlModeGroup.Paint += PnlModeGroup_Paint;

            pnlModeProgress.Paint += PnlModeProgress_Paint;
            pnlModeProgress.MouseEnter += (s, e) => { _hoverModeProgress = true; pnlModeProgress.Invalidate(); };
            pnlModeProgress.MouseLeave += (s, e) => { _hoverModeProgress = false; pnlModeProgress.Invalidate(); };
            pnlModeProgress.Click += (s, e) => SetDisplayMode(MatrixDisplayMode.ProgressPercent);

            pnlModeInventory.Paint += PnlModeInventory_Paint;
            pnlModeInventory.MouseEnter += (s, e) => { _hoverModeInventory = true; pnlModeInventory.Invalidate(); };
            pnlModeInventory.MouseLeave += (s, e) => { _hoverModeInventory = false; pnlModeInventory.Invalidate(); };
            pnlModeInventory.Click += (s, e) => SetDisplayMode(MatrixDisplayMode.DailyInventory);

            // 3-tab Filter group
            pnlFilterGroup.Paint += PnlFilterGroup_Paint;

            pnlFilterAll.Paint += PnlFilterAll_Paint;
            pnlFilterAll.MouseEnter += (s, e) => { _hoverFilterAll = true; pnlFilterAll.Invalidate(); };
            pnlFilterAll.MouseLeave += (s, e) => { _hoverFilterAll = false; pnlFilterAll.Invalidate(); };
            pnlFilterAll.Click += (s, e) => SetFilterMode(ModelFilterMode.All);

            pnlFilterSlow.Paint += PnlFilterSlow_Paint;
            pnlFilterSlow.MouseEnter += (s, e) => { _hoverFilterSlow = true; pnlFilterSlow.Invalidate(); };
            pnlFilterSlow.MouseLeave += (s, e) => { _hoverFilterSlow = false; pnlFilterSlow.Invalidate(); };
            pnlFilterSlow.Click += (s, e) => SetFilterMode(ModelFilterMode.SlowOnly);

            pnlFilterStockWarn.Paint += PnlFilterStockWarn_Paint;
            pnlFilterStockWarn.MouseEnter += (s, e) => { _hoverFilterStock = true; pnlFilterStockWarn.Invalidate(); };
            pnlFilterStockWarn.MouseLeave += (s, e) => { _hoverFilterStock = false; pnlFilterStockWarn.Invalidate(); };
            pnlFilterStockWarn.Click += (s, e) => SetFilterMode(ModelFilterMode.StockWarning);

            pnlLegend.Paint += PnlLegend_Paint;
            pnlSearchBox.Paint += PnlSearchBox_Paint;
            pnlSearchBox.Click += (s, e) => txtSearch.Focus();

            pnlAutoScroll.Paint += PnlAutoScroll_Paint;
            pnlAutoScroll.MouseEnter += (s, e) => { _hoverAutoScroll = true; pnlAutoScroll.Invalidate(); };
            pnlAutoScroll.MouseLeave += (s, e) => { _hoverAutoScroll = false; pnlAutoScroll.Invalidate(); };
            pnlAutoScroll.Click += PnlAutoScroll_Click;

            // Grid container & DataGridView
            pnlGridContainer.Paint += PnlGridContainer_Paint;

            dgvMatrix.CellPainting += DgvMatrix_CellPainting;
            dgvMatrix.CellMouseEnter += DgvMatrix_CellMouseEnter;
            dgvMatrix.CellMouseLeave += DgvMatrix_CellMouseLeave;
            dgvMatrix.CellMouseDown += DgvMatrix_CellMouseDown;
            dgvMatrix.CellMouseUp += DgvMatrix_CellMouseUp;
            dgvMatrix.CellContentClick += DgvMatrix_CellContentClick;
            dgvMatrix.MouseEnter += (s, e) => _mouseInsideGrid = true;
            dgvMatrix.MouseLeave += (s, e) =>
            {
                _mouseInsideGrid = false;
                ClearHoverCell();
            };
            dgvMatrix.SizeChanged += (s, e) => { if (!_isClosing && !this.IsDisposed) UpdateGridColumnWidths(); };
            dgvMatrix.Scroll += (s, e) => dgvMatrix.Invalidate();

            // Timers & lifecycle
            timerClock.Tick += TimerClock_Tick;
            timerAutoScroll.Tick += TimerAutoScroll_Tick;
            this.Load += (s, e) =>
            {
                LayoutHeaderControls();
                LayoutToolbarControls();
                UpdateGridColumnWidths();
            };
            this.Shown += (s, e) =>
            {
                this.ActiveControl = dgvMatrix;
                dgvMatrix.ClearSelection();
                LayoutHeaderControls();
                LayoutToolbarControls();
                UpdateGridColumnWidths();
            };
            this.FormClosing += (s, e) =>
            {
                _isClosing = true;
                timerClock.Stop();
                timerAutoScroll.Stop();
            };
            this.Disposed += (s, e) => DisposeFonts();
        }

        private void SetDisplayMode(MatrixDisplayMode mode)
        {
            if (_displayMode == mode) return;
            _displayMode = mode;

            LayoutToolbarControls();
            pnlModeProgress.Invalidate();
            pnlModeInventory.Invalidate();
            pnlLegend.Invalidate();
            RefreshGridButtonValues();
            dgvMatrix.Invalidate();
        }

        private void SetFilterMode(ModelFilterMode mode)
        {
            if (_filterMode == mode) return;
            _filterMode = mode;

            ApplyFiltersAndBind();
            pnlFilterAll.Invalidate();
            pnlFilterSlow.Invalidate();
            pnlFilterStockWarn.Invalidate();
            pnlToolbar.Invalidate();
        }

        private void DisposeFonts()
        {
            if (_fontsDisposed) return;
            _fontsDisposed = true;

            timerClock.Stop();
            timerAutoScroll.Stop();

            _fntLogo.Dispose();
            _fntAppTitle.Dispose();
            _fntAppSub.Dispose();
            _fntBadge.Dispose();
            _fntClock.Dispose();
            _fntClockSub.Dispose();
            _fntMonthLabel.Dispose();
            _fntMonthValue.Dispose();
            _fntToolbarTitle.Dispose();
            _fntToolbarCount.Dispose();
            _fntFilter.Dispose();
            _fntLegend.Dispose();
            _fntAutoScroll.Dispose();
            _fntGridHeader.Dispose();
            _fntDayHeader.Dispose();
            _fntDaySub.Dispose();
            _fntTodayBadge.Dispose();
            _fntGroupTitle.Dispose();
            _fntGroupCount.Dispose();
            _fntModelCode.Dispose();
            _fntModelCt.Dispose();
            _fntStockVal.Dispose();
            _fntStockUnit.Dispose();
            _fntStockStatus.Dispose();
            _fntTotalAct.Dispose();
            _fntTotalPlan.Dispose();
            _fntTotalPct.Dispose();
            _fntPillPct.Dispose();
            _fntPillPctSmall.Dispose();
        }

        #region Month Selector & Search Setup

        private void ConfigureMonthDropdown()
        {
            cmsMonths.Renderer = new DarkMenuRenderer();
            cmsMonths.BackColor = ColCardBg;
            cmsMonths.ForeColor = ColTextWhite;
            cmsMonths.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
            cmsMonths.ShowImageMargin = false;
            cmsMonths.Items.Clear();

            DateTime currentMonthStart = new DateTime(CurrentToday.Year, CurrentToday.Month, 1);
            for (int offset = 0; offset < 6; offset++)
            {
                DateTime dt = currentMonthStart.AddMonths(-offset);
                string label = offset == 0
                    ? string.Format("{0:00} / {1} (Hiện tại)", dt.Month, dt.Year)
                    : string.Format("{0:00} / {1}", dt.Month, dt.Year);

                ToolStripMenuItem item = new ToolStripMenuItem(label)
                {
                    Tag = dt,
                    ForeColor = ColTextWhite,
                    Padding = new Padding(10, 5, 14, 5)
                };
                item.Click += MonthMenuItem_Click;
                cmsMonths.Items.Add(item);
            }
        }

        private void TimerClock_Tick(object sender, EventArgs e)
        {
            if (_isClosing || _fontsDisposed || this.IsDisposed) return;

            DateTime today = CurrentToday;
            if (today != _lastObservedDate)
            {
                bool wasViewingCurrentMonth = (_selectedYear == _lastObservedDate.Year && _selectedMonth == _lastObservedDate.Month);
                _lastObservedDate = today;

                ConfigureMonthDropdown();
                if (wasViewingCurrentMonth)
                {
                    _selectedYear = today.Year;
                    _selectedMonth = today.Month;
                    LoadMonthData(_selectedYear, _selectedMonth);
                }
                else
                {
                    dgvMatrix.Invalidate();
                }
                pnlMonthSelector.Invalidate();
            }

            if (pnlTopHeader.IsHandleCreated)
                pnlTopHeader.Invalidate();
        }

        private void MonthMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item == null || !(item.Tag is DateTime)) return;

            DateTime dt = (DateTime)item.Tag;
            _selectedYear = dt.Year;
            _selectedMonth = dt.Month;

            LoadMonthData(_selectedYear, _selectedMonth);
            pnlMonthSelector.Invalidate();
            pnlTopHeader.Invalidate();
        }

        private void PnlMonthSelector_Click(object sender, EventArgs e)
        {
            cmsMonths.Width = pnlMonthSelector.Width;
            cmsMonths.Show(pnlMonthSelector, new Point(0, pnlMonthSelector.Height + 3));
        }

        private void ConfigureSearchBox()
        {
            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = ColTextSubtle;
            _isSearchPlaceholder = true;

            txtSearch.GotFocus += (s, e) =>
            {
                _searchFocused = true;
                if (_isSearchPlaceholder)
                {
                    _isSearchPlaceholder = false;
                    txtSearch.Text = string.Empty;
                    txtSearch.ForeColor = ColTextWhite;
                }
                pnlSearchBox.Invalidate();
            };

            txtSearch.LostFocus += (s, e) =>
            {
                _searchFocused = false;
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    _isSearchPlaceholder = true;
                    txtSearch.Text = SearchPlaceholder;
                    txtSearch.ForeColor = ColTextSubtle;
                }
                pnlSearchBox.Invalidate();
            };

            txtSearch.TextChanged += (s, e) =>
            {
                if (_isSearchPlaceholder) return;
                ApplyFiltersAndBind();
                pnlToolbar.Invalidate();
            };
        }

        #endregion

        #region Responsive Layout

        private void LayoutHeaderControls()
        {
            if (_isClosing || this.IsDisposed) return;

            int clockBlockWidth = 200;
            int dividerX = pnlTopHeader.Width - clockBlockWidth;
            pnlMonthSelector.Left = Math.Max(640, dividerX - 18 - pnlMonthSelector.Width);
            pnlMonthSelector.Top = (pnlTopHeader.Height - pnlMonthSelector.Height) / 2;
        }

        private void LayoutToolbarControls()
        {
            if (_isClosing || _fontsDisposed || this.IsDisposed || pnlToolbar.IsDisposed)
                return;

            int h = pnlToolbar.Height;
            int w = pnlToolbar.Width;

            // Measure title width dynamically
            string prefix = "MA TRẬN TIẾN ĐỘ & TỒN KHO ( ";
            string countText = _filteredRows.Count.ToString();
            string suffix = " MODEL)";

            int titleWidth;
            using (Graphics g = pnlToolbar.CreateGraphics())
            using (StringFormat sf = StringFormat.GenericTypographic)
            {
                sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                SizeF s1 = g.MeasureString(prefix, _fntToolbarTitle, 1000, sf);
                SizeF s2 = g.MeasureString(countText, _fntToolbarCount, 100, sf);
                SizeF s3 = g.MeasureString(suffix, _fntToolbarTitle, 200, sf);
                titleWidth = (int)Math.Ceiling(s1.Width + s2.Width + s3.Width);
            }

            pnlModeGroup.Left = 24 + titleWidth + 12;
            pnlModeGroup.Top = (h - pnlModeGroup.Height) / 2;

            pnlFilterGroup.Left = pnlModeGroup.Right + 10;
            pnlFilterGroup.Top = (h - pnlFilterGroup.Height) / 2;

            // Right-aligned controls: AutoScroll -> SearchBox -> Legend
            int rightCursor = w - 12;

            pnlAutoScroll.Top = (h - pnlAutoScroll.Height) / 2;
            pnlAutoScroll.Left = rightCursor - pnlAutoScroll.Width;
            rightCursor = pnlAutoScroll.Left - 8;

            int remainingBeforeSearch = rightCursor - (pnlFilterGroup.Right + 12);
            int targetSearchW = remainingBeforeSearch >= 540 ? 152 : Math.Max(118, remainingBeforeSearch - 384);
            pnlSearchBox.Width = Math.Min(164, Math.Max(118, targetSearchW));
            pnlSearchBox.Top = (h - pnlSearchBox.Height) / 2;
            pnlSearchBox.Left = rightCursor - pnlSearchBox.Width;
            txtSearch.Width = Math.Max(70, pnlSearchBox.Width - 34);
            txtSearch.Top = (pnlSearchBox.Height - txtSearch.Height) / 2;
            rightCursor = pnlSearchBox.Left - 8;

            pnlLegend.Width = _displayMode == MatrixDisplayMode.ProgressPercent ? 378 : 332;
            pnlLegend.Top = (h - pnlLegend.Height) / 2;
            pnlLegend.Left = rightCursor - pnlLegend.Width;
            pnlLegend.Visible = pnlLegend.Left >= pnlFilterGroup.Right + 8;
        }

        private void UpdateGridColumnWidths()
        {
            if (_isClosing || this.IsDisposed || dgvMatrix.Columns.Count < 4 || dgvMatrix.ClientSize.Width <= 0)
                return;

            int daysInMonth = dgvMatrix.Columns.Count - 3;
            int colModelW = 144;
            int colTonW = 112;
            int colTotalW = 124;

            dgvMatrix.Columns[0].Width = colModelW;
            dgvMatrix.Columns[1].Width = colTonW;
            dgvMatrix.Columns[dgvMatrix.Columns.Count - 1].Width = colTotalW;

            int totalRowsHeight = dgvMatrix.ColumnHeadersHeight;
            for (int r = 0; r < dgvMatrix.Rows.Count; r++)
                totalRowsHeight += dgvMatrix.Rows[r].Height;

            int vScrollW = totalRowsHeight > dgvMatrix.ClientSize.Height ? SystemInformation.VerticalScrollBarWidth : 0;
            int available = dgvMatrix.ClientSize.Width - colModelW - colTonW - colTotalW - vScrollW - 1;

            int minDayW = 42;
            bool needsHScroll = available < (minDayW * daysInMonth);
            ScrollBars desiredScrollBars = needsHScroll ? ScrollBars.Both : ScrollBars.Vertical;
            if (dgvMatrix.ScrollBars != desiredScrollBars)
            {
                dgvMatrix.ScrollBars = desiredScrollBars;
                available = dgvMatrix.ClientSize.Width - colModelW - colTonW - colTotalW - vScrollW - 1;
            }

            int baseDayW = Math.Max(minDayW, available / daysInMonth);
            int extra = !needsHScroll ? Math.Max(0, available - (baseDayW * daysInMonth)) : 0;

            dgvMatrix.SuspendLayout();
            for (int i = 0; i < daysInMonth; i++)
            {
                int w = baseDayW + (i < extra ? 1 : 0);
                dgvMatrix.Columns[2 + i].Width = w;
            }
            dgvMatrix.ResumeLayout(false);
        }

        #endregion

        #region Demo Data & Grid Binding

        private bool IsCurrentSelectedMonth()
        {
            DateTime today = CurrentToday;
            return _selectedYear == today.Year && _selectedMonth == today.Month;
        }

        private int GetTodayHighlightDay()
        {
            return IsCurrentSelectedMonth() ? CurrentToday.Day : -1;
        }

        private void LoadMonthData(int year, int month)
        {
            _onlineSummary = frmDashboardProductionServices.getOnlineLineSummary();
            _allRows = frmDashboardProductionServices.getMonthlyProductionMatrix(year, month);
            BuildGridColumns(DateTime.DaysInMonth(year, month));
            ApplyFiltersAndBind();
            LayoutToolbarControls();
            pnlToolbar.Invalidate();
            pnlTopHeader.Invalidate();
        }

        private void BuildGridColumns(int daysInMonth)
        {
            dgvMatrix.SuspendLayout();
            dgvMatrix.Columns.Clear();

            DataGridViewTextBoxColumn colModel = new DataGridViewTextBoxColumn
            {
                Name = "colModel",
                HeaderText = "MODEL",
                ReadOnly = true,
                Frozen = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = 144
            };
            dgvMatrix.Columns.Add(colModel);

            DataGridViewTextBoxColumn colTon = new DataGridViewTextBoxColumn
            {
                Name = "colTonHienTai",
                HeaderText = "TỒN HIỆN TẠI",
                ReadOnly = true,
                Frozen = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = 112
            };
            dgvMatrix.Columns.Add(colTon);

            // Percentage / Daily inventory cells use DataGridViewButtonColumn so every day cell is clickable
            for (int day = 1; day <= daysInMonth; day++)
            {
                DataGridViewButtonColumn colDay = new DataGridViewButtonColumn
                {
                    Name = "colDay_" + day,
                    HeaderText = day.ToString(),
                    FlatStyle = FlatStyle.Flat,
                    UseColumnTextForButtonValue = false,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    Width = 48
                };
                dgvMatrix.Columns.Add(colDay);
            }

            DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "TOTAL CẢ THÁNG",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = 124
            };
            dgvMatrix.Columns.Add(colTotal);

            dgvMatrix.ResumeLayout(true);
        }

        private void ApplyFiltersAndBind()
        {
            string query = _isSearchPlaceholder ? string.Empty : (txtSearch.Text ?? string.Empty).Trim();

            _filteredRows = _allRows.Where(r =>
            {
                if (_filterMode == ModelFilterMode.SlowOnly && !r.HasSlowDay)
                    return false;

                if (_filterMode == ModelFilterMode.StockWarning && !r.HasStockWarning)
                    return false;

                if (!string.IsNullOrEmpty(query) &&
                    r.ModelCode.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0 &&
                    r.GroupName.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0)
                    return false;

                return true;
            }).ToList();

            int daysInMonth = DateTime.DaysInMonth(_selectedYear, _selectedMonth);
            int totalColIdx = 2 + daysInMonth;

            dgvMatrix.SuspendLayout();
            dgvMatrix.Rows.Clear();
            ClearHoverCell();

            // Group rows while preserving group order
            var groups = _filteredRows
                .GroupBy(r => r.GroupName)
                .ToList();

            foreach (var grp in groups)
            {
                // 1. Group header band row
                int grpRowIdx = dgvMatrix.Rows.Add();
                DataGridViewRow grpRow = dgvMatrix.Rows[grpRowIdx];
                grpRow.Height = 32;
                grpRow.Tag = new GroupHeaderRow
                {
                    GroupName = grp.Key,
                    ModelCount = grp.Count()
                };
                grpRow.Cells[0].Value = grp.Key.ToUpperInvariant();
                grpRow.Cells[1].Value = grp.Count() + " mã";

                // 2. Model rows inside this group
                foreach (ModelProductionRow model in grp)
                {
                    int rowIdx = dgvMatrix.Rows.Add();
                    DataGridViewRow gridRow = dgvMatrix.Rows[rowIdx];
                    gridRow.Height = 48;
                    gridRow.Tag = model;

                    gridRow.Cells[0].Value = model.ModelCode;
                    gridRow.Cells[1].Value = model.CurrentStock.ToString("N0") + " pcs";

                    for (int d = 1; d <= daysInMonth; d++)
                    {
                        DayProductionCell cellData = model.Days[d - 1];
                        DataGridViewButtonCell btnCell = gridRow.Cells[1 + d] as DataGridViewButtonCell;
                        if (btnCell != null)
                        {
                            btnCell.Value = FormatDayCellText(cellData);
                            btnCell.Tag = cellData;
                        }
                    }

                    gridRow.Cells[totalColIdx].Value = model.CumulativePercent.ToString("0.0") + "%";
                }
            }

            if (dgvMatrix.Rows.Count > 0)
            {
                dgvMatrix.ClearSelection();
            }

            _autoScrollDirection = 1;
            dgvMatrix.ResumeLayout(true);
            UpdateGridColumnWidths();
            LayoutToolbarControls();
            dgvMatrix.Invalidate();
        }

        private void RefreshGridButtonValues()
        {
            int totalColIdx = dgvMatrix.Columns.Count - 1;
            foreach (DataGridViewRow row in dgvMatrix.Rows)
            {
                if (!(row.Tag is ModelProductionRow)) continue;
                for (int c = 2; c < totalColIdx; c++)
                {
                    DayProductionCell cellData = row.Cells[c].Tag as DayProductionCell;
                    if (cellData != null)
                        row.Cells[c].Value = FormatDayCellText(cellData);
                }
            }
        }

        private string FormatDayCellText(DayProductionCell cell)
        {
            if (cell == null) return "-";
            if (_displayMode == MatrixDisplayMode.ProgressPercent)
            {
                return cell.HasData ? (cell.Percent + "%") : "-";
            }
            else
            {
                if (cell.IsFutureDay || cell.IsSunday) return "-";
                return cell.ClosingStock.ToString("N0");
            }
        }

        private static string GetVietnameseWeekdayShort(DayOfWeek dow)
        {
            switch (dow)
            {
                case DayOfWeek.Monday: return "T2";
                case DayOfWeek.Tuesday: return "T3";
                case DayOfWeek.Wednesday: return "T4";
                case DayOfWeek.Thursday: return "T5";
                case DayOfWeek.Friday: return "T6";
                case DayOfWeek.Saturday: return "T7";
                default: return "CN";
            }
        }

        #endregion

        #region Custom Painting - Top Header & Toolbar

        private void PnlTopHeader_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = pnlTopHeader.ClientRectangle;

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(rect, ColTopBarLeft, ColTopBarMid, LinearGradientMode.Horizontal))
            {
                ColorBlend blend = new ColorBlend
                {
                    Colors = new[] { ColTopBarLeft, ColTopBarMid, ColTopBarLeft },
                    Positions = new[] { 0f, 0.45f, 1f }
                };
                bgBrush.InterpolationColors = blend;
                g.FillRectangle(bgBrush, rect);
            }

            using (Pen borderPen = new Pen(ColTopBarBorder, 1f))
            {
                g.DrawLine(borderPen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
            }

            // 1. Logo square box "G"
            Rectangle logoRect = new Rectangle(14, 13, 38, 38);
            using (GraphicsPath logoPath = CreateRoundedRectPath(logoRect, 8))
            using (LinearGradientBrush logoBg = new LinearGradientBrush(logoRect, ColLogoTop, ColLogoBottom, LinearGradientMode.Vertical))
            using (Pen logoPen = new Pen(ColLogoBorder, 1.3f))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(logoBg, logoPath);
                g.DrawPath(logoPen, logoPath);
                g.DrawString("G", _fntLogo, whiteBrush, logoRect, sfCenter);
            }

            // 2. Title & subtitle
            string titleText = "GOSHI PRODUCTION DX";
            string subText = "HỆ THỐNG GIÁM SÁT TIẾN ĐỘ SẢN XUẤT TẬP TRUNG TOÀN NHÀ MÁY";

            using (SolidBrush titleBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush subBrush = new SolidBrush(ColSkyText))
            {
                g.DrawString(titleText, _fntAppTitle, titleBrush, 62, 11);
                g.DrawString(subText, _fntAppSub, subBrush, 63, 37);
            }

            // 3. Status badges next to title
            int titleRight = 62 + (int)Math.Ceiling(g.MeasureString(titleText, _fntAppTitle).Width) + 8;

            // Badge 1: 10/10 LINE ONLINE
            string onlineText = string.Format("{0}/{1} LINE ONLINE", _onlineSummary.OnlineCount, _onlineSummary.TotalCount);
            int onlineW = (int)Math.Ceiling(g.MeasureString(onlineText, _fntBadge).Width) + 24;
            Rectangle onlineRect = new Rectangle(titleRight, 14, onlineW, 21);
            using (GraphicsPath p = CreateRoundedRectPath(onlineRect, 10))
            using (SolidBrush b = new SolidBrush(ColOnlineBg))
            using (Pen pen = new Pen(ColOnlineBorder, 1f))
            using (SolidBrush dotBrush = new SolidBrush(ColOnlineDot))
            using (SolidBrush txtBrush = new SolidBrush(ColOnlineText))
            using (StringFormat sfOnline = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
                g.FillEllipse(dotBrush, onlineRect.X + 8, onlineRect.Y + 7, 6, 6);
                g.DrawString(onlineText, _fntBadge, txtBrush, new RectangleF(onlineRect.X + 18, onlineRect.Y, onlineRect.Width - 20, onlineRect.Height), sfOnline);
            }

            // 4. Right vertical divider + Live Clock + Date/Shift
            int dividerX = rect.Width - 200;
            using (Pen divPen = new Pen(Color.FromArgb(29, 48, 77), 1f))
            {
                g.DrawLine(divPen, dividerX, 13, dividerX, rect.Height - 13);
            }

            DateTime now = DateTime.Now;
            string clockStr = now.ToString("HH:mm:ss");
            string shiftName = (now.Hour >= 6 && now.Hour < 18) ? "Ca HC" : "Ca Đêm";
            string dateShiftStr = string.Format("Hôm nay: {0:dd/MM/yyyy} • {1}", CurrentToday, shiftName);

            using (SolidBrush clockBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush subBrush = new SolidBrush(ColSkyText))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
            {
                g.DrawString(clockStr, _fntClock, clockBrush, new RectangleF(dividerX + 8, 9, rect.Width - dividerX - 24, 28), sfRight);
                g.DrawString(dateShiftStr, _fntClockSub, subBrush, new RectangleF(dividerX + 8, 37, rect.Width - dividerX - 24, 18), sfRight);
            }
        }

        private void PnlMonthSelector_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlMonthSelector.Width - 1, pnlMonthSelector.Height - 1);
            Color bg = _hoverMonth ? Color.FromArgb(17, 34, 62) : ColControlDark;
            Color border = _hoverMonth ? ColSkyAccent : ColControlBorder;

            using (GraphicsPath path = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen p = new Pen(border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            string prefix = "THÁNG:";
            string value = IsCurrentSelectedMonth()
                ? string.Format("{0:00} / {1} (Hiện tại)", _selectedMonth, _selectedYear)
                : string.Format("{0:00} / {1}", _selectedMonth, _selectedYear);

            using (SolidBrush lblBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush valBrush = new SolidBrush(ColTextWhite))
            using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(prefix, _fntMonthLabel, lblBrush, new RectangleF(11, 0, 56, pnlMonthSelector.Height), sfLeft);
                g.DrawString(value, _fntMonthValue, valBrush, new RectangleF(64, 0, pnlMonthSelector.Width - 88, pnlMonthSelector.Height), sfLeft);
            }

            int cx = pnlMonthSelector.Width - 18;
            int cy = pnlMonthSelector.Height / 2 - 2;
            using (Pen arrowPen = new Pen(ColTextLight, 1.6f))
            {
                arrowPen.StartCap = LineCap.Round;
                arrowPen.EndCap = LineCap.Round;
                g.DrawLine(arrowPen, cx - 4, cy, cx, cy + 4);
                g.DrawLine(arrowPen, cx, cy + 4, cx + 4, cy);
            }
        }

        private void PnlToolbar_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle cardRect = new Rectangle(0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            using (GraphicsPath path = CreateRoundedRectPath(cardRect, 8))
            using (SolidBrush b = new SolidBrush(ColCardBg))
            using (Pen p = new Pen(ColCardBorder, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            // Vertical cyan accent pill on left
            Rectangle barRect = new Rectangle(12, 14, 4, 24);
            using (GraphicsPath barPath = CreateRoundedRectPath(barRect, 2))
            using (SolidBrush barBrush = new SolidBrush(ColSkyAccent))
            {
                g.FillPath(barBrush, barPath);
            }

            string part1 = "MA TRẬN TIẾN ĐỘ & TỒN KHO ( ";
            string part2 = _filteredRows.Count.ToString();
            string part3 = " MODEL)";

            float x = 24f;
            float centerY = pnlToolbar.Height / 2f;

            using (SolidBrush whiteBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush skyBrush = new SolidBrush(ColSkyText))
            using (StringFormat sf = StringFormat.GenericTypographic)
            {
                sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

                SizeF s1 = g.MeasureString(part1, _fntToolbarTitle, 1000, sf);
                g.DrawString(part1, _fntToolbarTitle, whiteBrush, x, centerY - s1.Height / 2f, sf);
                x += s1.Width;

                SizeF s2 = g.MeasureString(part2, _fntToolbarCount, 1000, sf);
                g.DrawString(part2, _fntToolbarCount, skyBrush, x, centerY - s2.Height / 2f, sf);
                x += s2.Width;

                SizeF s3 = g.MeasureString(part3, _fntToolbarTitle, 1000, sf);
                g.DrawString(part3, _fntToolbarTitle, whiteBrush, x, centerY - s3.Height / 2f, sf);
            }
        }

        private void PnlModeGroup_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, pnlModeGroup.Width - 1, pnlModeGroup.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen pen = new Pen(ColModeGroupBorder, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
        }

        private void PnlModeProgress_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool active = _displayMode == MatrixDisplayMode.ProgressPercent;
            Rectangle r = new Rectangle(0, 0, pnlModeProgress.Width - 1, pnlModeProgress.Height - 1);

            Color bg = active ? ColSkySolid : (_hoverModeProgress ? Color.FromArgb(20, 32, 56) : ColControlDark);
            Color fg = active ? Color.White : ColTextLight;

            using (GraphicsPath p = CreateRoundedRectPath(r, 5))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawString("Tiến độ KHSX (%)", _fntFilter, txt, r, sf);
            }
        }

        private void PnlModeInventory_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool active = _displayMode == MatrixDisplayMode.DailyInventory;
            Rectangle r = new Rectangle(0, 0, pnlModeInventory.Width - 1, pnlModeInventory.Height - 1);

            Color bg = active ? ColCyanSolid : (_hoverModeInventory ? Color.FromArgb(20, 32, 56) : ColControlDark);
            Color fg = active ? Color.White : ColTextLight;
            Color dotColor = active ? Color.White : ColCyanText;

            using (GraphicsPath p = CreateRoundedRectPath(r, 5))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush dot = new SolidBrush(dotColor))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.FillEllipse(dot, 8, (pnlModeInventory.Height - 6) / 2, 6, 6);
                g.DrawString("Tồn kho Theo Ngày (pcs)", _fntFilter, txt, new RectangleF(19, 0, pnlModeInventory.Width - 20, pnlModeInventory.Height), sf);
            }
        }

        private void PnlFilterGroup_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, pnlFilterGroup.Width - 1, pnlFilterGroup.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen pen = new Pen(ColControlBorder, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
        }

        private void PnlFilterAll_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool active = _filterMode == ModelFilterMode.All;
            Rectangle r = new Rectangle(0, 0, pnlFilterAll.Width - 1, pnlFilterAll.Height - 1);

            Color bg = active ? ColFilterAllActive : (_hoverFilterAll ? Color.FromArgb(20, 32, 56) : ColControlDark);
            Color fg = active ? Color.White : ColTextMuted;

            using (GraphicsPath p = CreateRoundedRectPath(r, 5))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawString("Tất cả", _fntFilter, txt, r, sf);
            }
        }

        private void PnlFilterSlow_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool active = _filterMode == ModelFilterMode.SlowOnly;
            Rectangle r = new Rectangle(0, 0, pnlFilterSlow.Width - 1, pnlFilterSlow.Height - 1);

            Color bg = active ? ColPillRed : (_hoverFilterSlow ? Color.FromArgb(20, 32, 56) : ColControlDark);
            Color fg = active ? Color.White : ColTextMuted;
            Color dotColor = active ? Color.White : ColPillRedHover;

            using (GraphicsPath p = CreateRoundedRectPath(r, 5))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush dot = new SolidBrush(dotColor))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.FillEllipse(dot, 8, (pnlFilterSlow.Height - 6) / 2, 6, 6);
                g.DrawString("Chậm (<90%)", _fntFilter, txt, new RectangleF(18, 0, pnlFilterSlow.Width - 18, pnlFilterSlow.Height), sf);
            }
        }

        private void PnlFilterStockWarn_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool active = _filterMode == ModelFilterMode.StockWarning;
            Rectangle r = new Rectangle(0, 0, pnlFilterStockWarn.Width - 1, pnlFilterStockWarn.Height - 1);

            Color bg = active ? Color.FromArgb(180, 83, 9) : (_hoverFilterStock ? Color.FromArgb(20, 32, 56) : ColControlDark);
            Color fg = active ? Color.White : ColTextMuted;
            Color dotColor = active ? Color.White : ColPillAmber;

            using (GraphicsPath p = CreateRoundedRectPath(r, 5))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush dot = new SolidBrush(dotColor))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.FillEllipse(dot, 8, (pnlFilterStockWarn.Height - 6) / 2, 6, 6);
                g.DrawString("Cảnh báo Tồn", _fntFilter, txt, new RectangleF(18, 0, pnlFilterStockWarn.Width - 18, pnlFilterStockWarn.Height), sf);
            }
        }

        private void PnlLegend_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlLegend.Width - 1, pnlLegend.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen pen = new Pen(ColControlBorder, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            int x = 10;
            int boxSize = 10;
            int boxY = (pnlLegend.Height - boxSize) / 2;

            if (_displayMode == MatrixDisplayMode.ProgressPercent)
            {
                x = DrawLegendItem(g, x, boxY, boxSize, ColPillGreen, Color.Empty, "≥ 100%");
                x = DrawLegendItem(g, x, boxY, boxSize, ColPillAmber, Color.Empty, "90-99%");
                x = DrawLegendItem(g, x, boxY, boxSize, ColPillRed, Color.Empty, "< 90%");
                x = DrawLegendItem(g, x, boxY, boxSize, ColSundayHeaderBg, ColSundayHeaderBorder, "Chủ Nhật (Nghỉ)");
                DrawLegendItem(g, x, boxY, boxSize, Color.FromArgb(10, 30, 56), ColSkyAccent, "Hôm nay");
            }
            else
            {
                x = DrawLegendItem(g, x, boxY, boxSize, ColInvSafeBg, ColInvSafeBorder, "An toàn");
                x = DrawLegendItem(g, x, boxY, boxSize, ColInvLowBg, ColInvLowBorder, "< Min");
                x = DrawLegendItem(g, x, boxY, boxSize, ColInvHighBg, ColInvHighBorder, "> Max");
                x = DrawLegendItem(g, x, boxY, boxSize, ColSundayHeaderBg, ColSundayHeaderBorder, "Chủ Nhật (Nghỉ)");
                DrawLegendItem(g, x, boxY, boxSize, Color.FromArgb(10, 30, 56), ColSkyAccent, "Hôm nay");
            }
        }

        private int DrawLegendItem(Graphics g, int x, int boxY, int boxSize, Color fill, Color border, string label)
        {
            Rectangle box = new Rectangle(x, boxY, boxSize, boxSize);
            using (GraphicsPath bp = CreateRoundedRectPath(box, 2))
            using (SolidBrush fb = new SolidBrush(fill))
            {
                g.FillPath(fb, bp);
                if (!border.IsEmpty)
                {
                    using (Pen pen = new Pen(border, 1.2f))
                        g.DrawPath(pen, bp);
                }
            }

            int textX = x + boxSize + 4;
            using (SolidBrush tb = new SolidBrush(ColTextLight))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(label, _fntLegend, tb, new RectangleF(textX, 0, 110, pnlLegend.Height), sf);
                int labelW = (int)Math.Ceiling(g.MeasureString(label, _fntLegend).Width);
                return textX + labelW + 7;
            }
        }

        private void PnlSearchBox_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, pnlSearchBox.Width - 1, pnlSearchBox.Height - 1);
            Color border = _searchFocused ? ColSkyAccent : ColControlBorder;

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen pen = new Pen(border, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            using (Pen iconPen = new Pen(_searchFocused ? ColSkyText : ColTextSubtle, 1.5f))
            {
                iconPen.StartCap = LineCap.Round;
                iconPen.EndCap = LineCap.Round;
                g.DrawEllipse(iconPen, 10, 11, 9, 9);
                g.DrawLine(iconPen, 18, 19, 22, 23);
            }
        }

        private void PnlAutoScroll_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlAutoScroll.Width - 1, pnlAutoScroll.Height - 1);

            Color bg = _autoScrollEnabled
                ? (_hoverAutoScroll ? Color.FromArgb(16, 62, 56) : ColOnlineBg)
                : (_hoverAutoScroll ? Color.FromArgb(24, 38, 62) : Color.FromArgb(17, 28, 48));
            Color border = _autoScrollEnabled ? ColOnlineDot : (_hoverAutoScroll ? ColSkyAccent : Color.FromArgb(40, 57, 82));
            Color dotColor = _autoScrollEnabled ? ColOnlineDot : ColTextSubtle;
            Color txtColor = _autoScrollEnabled ? ColOnlineText : ColTextLight;

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen pen = new Pen(border, 1f))
            using (SolidBrush dot = new SolidBrush(dotColor))
            using (SolidBrush txt = new SolidBrush(txtColor))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);

                g.FillEllipse(dot, 11, (pnlAutoScroll.Height - 7) / 2, 7, 7);
                string text = _autoScrollEnabled ? "Tự động cuộn: BẬT" : "Tự động cuộn: TẮT";
                g.DrawString(text, _fntAutoScroll, txt, new RectangleF(23, 0, pnlAutoScroll.Width - 26, pnlAutoScroll.Height), sf);
            }
        }

        private void PnlAutoScroll_Click(object sender, EventArgs e)
        {
            _autoScrollEnabled = !_autoScrollEnabled;
            if (_autoScrollEnabled)
                _autoScrollDirection = 1;
            timerAutoScroll.Enabled = _autoScrollEnabled;
            pnlAutoScroll.Invalidate();
        }

        private int GetMaxFirstDisplayedRowIndex()
        {
            if (dgvMatrix.Rows.Count == 0) return 0;

            int hScrollH = dgvMatrix.ScrollBars == ScrollBars.Both ? SystemInformation.HorizontalScrollBarHeight : 0;
            int viewportH = dgvMatrix.ClientSize.Height - dgvMatrix.ColumnHeadersHeight - hScrollH;
            if (viewportH <= 0) return 0;

            int sumH = 0;
            int maxFirst = dgvMatrix.Rows.Count - 1;
            for (int r = dgvMatrix.Rows.Count - 1; r >= 0; r--)
            {
                int rowH = dgvMatrix.Rows[r].Height;
                if (sumH + rowH > viewportH)
                {
                    break;
                }
                sumH += rowH;
                maxFirst = r;
            }

            return Math.Max(0, maxFirst);
        }

        private void TimerAutoScroll_Tick(object sender, EventArgs e)
        {
            if (_isClosing || _mouseInsideGrid || dgvMatrix.Rows.Count == 0) return;

            int maxFirst = GetMaxFirstDisplayedRowIndex();
            if (maxFirst <= 0) return;

            int currentFirst = dgvMatrix.FirstDisplayedScrollingRowIndex;
            if (currentFirst < 0) currentFirst = 0;

            int nextFirst;
            if (_autoScrollDirection >= 0)
            {
                if (currentFirst >= maxFirst)
                {
                    _autoScrollDirection = -1;
                    nextFirst = Math.Max(0, currentFirst - 1);
                }
                else
                {
                    nextFirst = Math.Min(maxFirst, currentFirst + 1);
                }
            }
            else
            {
                if (currentFirst <= 0)
                {
                    _autoScrollDirection = 1;
                    nextFirst = Math.Min(maxFirst, currentFirst + 1);
                }
                else
                {
                    nextFirst = Math.Max(0, currentFirst - 1);
                }
            }

            try
            {
                dgvMatrix.FirstDisplayedScrollingRowIndex = nextFirst;
            }
            catch
            {
                // Ignore transient scroll boundary issues
            }
        }

        private void PnlGridContainer_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(0, 0, pnlGridContainer.Width - 1, pnlGridContainer.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 8))
            using (SolidBrush b = new SolidBrush(ColCardBg))
            using (Pen pen = new Pen(ColCardBorder, 1.2f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
        }

        #endregion

        #region DataGridView Custom Painting & Button Interaction

        private int TotalColIndex => dgvMatrix.Columns.Count - 1;

        private bool IsDayButtonColumn(int colIndex)
        {
            return colIndex >= 2 && colIndex < TotalColIndex && dgvMatrix.Columns[colIndex] is DataGridViewButtonColumn;
        }

        private void DgvMatrix_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed || e.ColumnIndex < 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle bounds = e.CellBounds;
            int todayDay = GetTodayHighlightDay();

            // 1. Column Header Row
            if (e.RowIndex == -1)
            {
                PaintHeaderCell(g, bounds, e.ColumnIndex, todayDay);
                e.Handled = true;
                return;
            }

            object rowTag = dgvMatrix.Rows[e.RowIndex].Tag;

            // 2. Group Header Band Row
            GroupHeaderRow grpRow = rowTag as GroupHeaderRow;
            if (grpRow != null)
            {
                PaintGroupRowCell(g, bounds, e.ColumnIndex, grpRow);
                e.Handled = true;
                return;
            }

            // 3. Model Data Row
            ModelProductionRow model = rowTag as ModelProductionRow;
            if (model == null) return;

            bool isDayCol = IsDayButtonColumn(e.ColumnIndex);
            int dayNum = isDayCol ? (e.ColumnIndex - 1) : -1;
            bool isTodayCol = isDayCol && (dayNum == todayDay);
            bool isSundayCol = isDayCol && new DateTime(_selectedYear, _selectedMonth, dayNum).DayOfWeek == DayOfWeek.Sunday;
            bool isRowHovered = (e.RowIndex == _hoverRow);

            Color rowBg = isTodayCol
                ? ColRowTodayBg
                : (isSundayCol
                    ? ColSundayCellBg
                    : (isRowHovered ? ColRowHover : (e.RowIndex % 2 == 0 ? ColRowEven : ColRowOdd)));

            using (SolidBrush bgBrush = new SolidBrush(rowBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            // Grid borders
            using (Pen gridPen = new Pen(ColGridLine, 1f))
            {
                g.DrawLine(gridPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                if (e.ColumnIndex == 1 || e.ColumnIndex == TotalColIndex - 1)
                {
                    using (Pen divPen = new Pen(ColFrozenDivider, 1f))
                        g.DrawLine(divPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                }
                else
                {
                    g.DrawLine(gridPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                }
            }

            if (e.ColumnIndex == 0)
            {
                PaintModelCell(g, bounds, model);
            }
            else if (e.ColumnIndex == 1)
            {
                PaintCurrentStockCell(g, bounds, model);
            }
            else if (e.ColumnIndex == TotalColIndex)
            {
                PaintMonthlyTotalCell(g, bounds, model);
            }
            else
            {
                DayProductionCell dayCell = dgvMatrix.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DayProductionCell;
                PaintDayButtonCell(g, bounds, e.RowIndex, e.ColumnIndex, dayCell, isTodayCol);
            }

            e.Handled = true;
        }

        private void PaintHeaderCell(Graphics g, Rectangle bounds, int colIndex, int todayDay)
        {
            if (IsDayButtonColumn(colIndex))
            {
                int dayNum = colIndex - 1;
                DateTime date = new DateTime(_selectedYear, _selectedMonth, dayNum);
                bool isTodayCol = (dayNum == todayDay);
                bool isSundayCol = date.DayOfWeek == DayOfWeek.Sunday;

                if (isTodayCol)
                {
                    using (LinearGradientBrush bg = new LinearGradientBrush(bounds, ColSkyAccent, ColSkySolid, LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(bg, bounds);
                    }

                    RectangleF numRect = new RectangleF(bounds.X, bounds.Y + 4, bounds.Width, 19);
                    using (SolidBrush wb = new SolidBrush(Color.White))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString(dayNum.ToString(), _fntDayHeader, wb, numRect, sf);
                    }

                    int pillPad = bounds.Width >= 50 ? 5 : 3;
                    Rectangle badgeRect = new Rectangle(bounds.X + pillPad, bounds.Bottom - 18, Math.Max(22, bounds.Width - pillPad * 2), 13);
                    using (GraphicsPath bp = CreateRoundedRectPath(badgeRect, 3))
                    using (SolidBrush whiteBg = new SolidBrush(Color.White))
                    {
                        g.FillPath(whiteBg, bp);
                    }

                    TextRenderer.DrawText(
                        g,
                        "NAY",
                        _fntTodayBadge,
                        badgeRect,
                        ColSkySolid,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

                    using (Pen hiPen = new Pen(ColSkyText, 1.5f))
                    {
                        g.DrawLine(hiPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                    }
                    return;
                }

                if (isSundayCol)
                {
                    using (SolidBrush bg = new SolidBrush(ColSundayHeaderBg))
                        g.FillRectangle(bg, bounds);

                    using (Pen vPen = new Pen(Color.FromArgb(95, 16, 40), 1f))
                    using (Pen bPen = new Pen(ColSundayHeaderBorder, 2f))
                    {
                        g.DrawLine(vPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                        g.DrawLine(bPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                    }

                    using (SolidBrush numBrush = new SolidBrush(Color.White))
                    using (SolidBrush subBrush = new SolidBrush(ColSundayHeaderSub))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString(dayNum.ToString(), _fntDayHeader, numBrush, new RectangleF(bounds.X, bounds.Y + 5, bounds.Width, 18), sf);
                        g.DrawString("CN", _fntDaySub, subBrush, new RectangleF(bounds.X, bounds.Bottom - 19, bounds.Width, 14), sf);
                    }
                    return;
                }

                // Regular weekday header (day number + T2..T7)
                using (SolidBrush bg = new SolidBrush(ColGridHeaderBg))
                    g.FillRectangle(bg, bounds);

                using (Pen vPen = new Pen(ColGridLine, 1f))
                using (Pen bPen = new Pen(ColHeaderBottomLine, 1f))
                {
                    g.DrawLine(vPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                    g.DrawLine(bPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                }

                string dowShort = GetVietnameseWeekdayShort(date.DayOfWeek);
                using (SolidBrush numBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
                using (SolidBrush subBrush = new SolidBrush(ColTextMuted))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(dayNum.ToString(), _fntDayHeader, numBrush, new RectangleF(bounds.X, bounds.Y + 5, bounds.Width, 18), sf);
                    g.DrawString(dowShort, _fntDaySub, subBrush, new RectangleF(bounds.X, bounds.Bottom - 19, bounds.Width, 14), sf);
                }
                return;
            }

            // Static text headers: MODEL, TỒN HIỆN TẠI, TOTAL CẢ THÁNG
            using (SolidBrush bg = new SolidBrush(ColGridHeaderBg))
                g.FillRectangle(bg, bounds);

            using (Pen vPen = new Pen(colIndex == 1 ? ColFrozenDivider : ColGridLine, 1f))
            using (Pen bPen = new Pen(ColHeaderBottomLine, 1f))
            {
                g.DrawLine(vPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                g.DrawLine(bPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }

            string headerText = dgvMatrix.Columns[colIndex].HeaderText;
            if (colIndex == 0)
            {
                RectangleF textRect = new RectangleF(bounds.X + 10, bounds.Y, bounds.Width - 14, bounds.Height);
                using (SolidBrush skyBrush = new SolidBrush(ColSkyText))
                using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(headerText, _fntGridHeader, skyBrush, textRect, sfLeft);
                }
            }
            else if (colIndex == 1)
            {
                RectangleF textRect = new RectangleF(bounds.X + 6, bounds.Y, bounds.Width - 16, bounds.Height);
                using (SolidBrush cyanBrush = new SolidBrush(ColCyanText))
                using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(headerText, _fntGridHeader, cyanBrush, textRect, sfRight);
                }
            }
            else
            {
                RectangleF textRect = new RectangleF(bounds.X + 6, bounds.Y, bounds.Width - 16, bounds.Height);
                using (SolidBrush amberBrush = new SolidBrush(ColAmberText))
                using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(headerText, _fntGridHeader, amberBrush, textRect, sfRight);
                }
            }
        }

        private void PaintGroupRowCell(Graphics g, Rectangle bounds, int colIndex, GroupHeaderRow grp)
        {
            using (SolidBrush bg = new SolidBrush(ColGroupRowBg))
                g.FillRectangle(bg, bounds);

            using (Pen bPen = new Pen(ColGroupRowBorder, 1f))
            {
                g.DrawLine(bPen, bounds.Left, bounds.Top, bounds.Right, bounds.Top);
                g.DrawLine(bPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }

            if (colIndex == 0)
            {
                using (Pen vPen = new Pen(ColGridLine, 1f))
                    g.DrawLine(vPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);

                using (SolidBrush dotBrush = new SolidBrush(ColSkyText))
                using (SolidBrush txtBrush = new SolidBrush(ColSkyText))
                using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                {
                    g.FillEllipse(dotBrush, bounds.X + 10, bounds.Y + (bounds.Height - 6) / 2, 6, 6);
                    g.DrawString(grp.GroupName.ToUpperInvariant(), _fntGroupTitle, txtBrush,
                        new RectangleF(bounds.X + 20, bounds.Y, bounds.Width - 22, bounds.Height), sfLeft);
                }
            }
            else if (colIndex == 1)
            {
                using (Pen divPen = new Pen(ColFrozenDivider, 1f))
                    g.DrawLine(divPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);

                using (SolidBrush cntBrush = new SolidBrush(ColTextMuted))
                using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(grp.ModelCount + " mã", _fntGroupCount, cntBrush,
                        new RectangleF(bounds.X + 4, bounds.Y, bounds.Width - 14, bounds.Height), sfRight);
                }
            }
            else if (colIndex == TotalColIndex - 1)
            {
                using (Pen divPen = new Pen(ColFrozenDivider, 1f))
                    g.DrawLine(divPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
            }
        }

        private void PaintModelCell(Graphics g, Rectangle bounds, ModelProductionRow model)
        {
            using (SolidBrush codeBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush ctBrush = new SolidBrush(ColTextSubtle))
            using (StringFormat sfClip = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString(model.ModelCode, _fntModelCode, codeBrush, new RectangleF(bounds.X + 10, bounds.Y + 7, bounds.Width - 14, 19), sfClip);
                g.DrawString("CT: " + model.CycleTimeSeconds + "s", _fntModelCt, ctBrush, bounds.X + 10, bounds.Y + 27);
            }
        }

        private void PaintCurrentStockCell(Graphics g, Rectangle bounds, ModelProductionRow model)
        {
            bool belowMin = model.CurrentStock < model.MinStock;
            bool aboveMax = model.CurrentStock > model.MaxStock;

            Color valColor = belowMin ? ColRoseText : (aboveMax ? ColAmberText : ColCyanText);
            Color statusColor = belowMin ? ColRoseText : (aboveMax ? ColAmberText : ColEmeraldText);

            string stockStr = model.CurrentStock.ToString("N0");
            string unitStr = "pcs";

            using (SolidBrush valBrush = new SolidBrush(valColor))
            using (SolidBrush unitBrush = new SolidBrush(ColTextSubtle))
            using (SolidBrush statusBrush = new SolidBrush(statusColor))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                int unitW = (int)Math.Ceiling(g.MeasureString(unitStr, _fntStockUnit).Width);
                g.DrawString(unitStr, _fntStockUnit, unitBrush, new RectangleF(bounds.Right - unitW - 9, bounds.Y + 10, unitW + 2, 16), sfRight);
                g.DrawString(stockStr, _fntStockVal, valBrush, new RectangleF(bounds.X + 4, bounds.Y + 6, bounds.Width - unitW - 15, 20), sfRight);

                if (belowMin || aboveMax)
                {
                    string warnText = belowMin
                        ? string.Format("<Min ({0:N0})", model.MinStock)
                        : string.Format(">Max ({0:N0})", model.MaxStock);

                    int txtW = (int)Math.Ceiling(g.MeasureString(warnText, _fntStockStatus).Width);
                    int textRight = bounds.Right - 9;
                    int triX = Math.Max(bounds.X + 6, textRight - txtW - 11);
                    int triY = bounds.Y + 30;

                    PointF[] tri =
                    {
                        new PointF(triX + 4.5f, triY),
                        new PointF(triX + 9f, triY + 7.5f),
                        new PointF(triX, triY + 7.5f)
                    };
                    g.FillPolygon(statusBrush, tri);

                    g.DrawString(warnText, _fntStockStatus, statusBrush,
                        new RectangleF(bounds.X + 4, bounds.Y + 26, bounds.Width - 13, 16), sfRight);
                }
                else
                {
                    g.DrawString("An toàn", _fntStockStatus, statusBrush,
                        new RectangleF(bounds.X + 4, bounds.Y + 26, bounds.Width - 13, 16), sfRight);
                }
            }
        }

        private void PaintMonthlyTotalCell(Graphics g, Rectangle bounds, ModelProductionRow model)
        {
            string actStr = model.TotalActualMonth.ToString("N0");
            string planStr = " / " + model.TotalPlanMonth.ToString("N0");
            string pctStr = string.Format("Đạt {0:0.0}%", model.CumulativePercent);

            Color pctColor = model.CumulativePercent >= 100.0
                ? ColEmeraldText
                : (model.CumulativePercent >= 90.0 ? ColAmberText : ColRoseText);

            using (SolidBrush actBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush planBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush pctBrush = new SolidBrush(pctColor))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                int planW = (int)Math.Ceiling(g.MeasureString(planStr, _fntTotalPlan).Width);
                g.DrawString(planStr, _fntTotalPlan, planBrush,
                    new RectangleF(bounds.Right - planW - 9, bounds.Y + 9, planW + 2, 16), sfRight);
                g.DrawString(actStr, _fntTotalAct, actBrush,
                    new RectangleF(bounds.X + 4, bounds.Y + 7, bounds.Width - planW - 11, 19), sfRight);

                g.DrawString(pctStr, _fntTotalPct, pctBrush,
                    new RectangleF(bounds.X + 4, bounds.Y + 26, bounds.Width - 13, 16), sfRight);
            }
        }

        private void PaintDayButtonCell(Graphics g, Rectangle bounds, int rowIdx, int colIdx, DayProductionCell cell, bool isTodayCol)
        {
            if (isTodayCol)
            {
                using (Pen leftPen = new Pen(Color.FromArgb(14, 116, 168), 1f))
                using (Pen rightPen = new Pen(ColSkyAccent, 1.5f))
                {
                    g.DrawLine(leftPen, bounds.Left, bounds.Top, bounds.Left, bounds.Bottom);
                    g.DrawLine(rightPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
                }
            }

            bool isHovered = (rowIdx == _hoverRow && colIdx == _hoverCol);
            bool isPressed = (rowIdx == _pressedRow && colIdx == _pressedCol);

            int padX = bounds.Width >= 48 ? 4 : 3;
            int padY = 8;
            Rectangle btnRect = new Rectangle(
                bounds.X + padX,
                bounds.Y + padY + (isPressed ? 1 : 0),
                Math.Max(14, bounds.Width - (padX * 2) - (isTodayCol ? 1 : 0)),
                Math.Max(18, bounds.Height - (padY * 2) - 1));

            Color fillColor;
            Color textColor;
            Color borderColor = Color.Empty;
            string displayText;

            if (_displayMode == MatrixDisplayMode.ProgressPercent)
            {
                if (cell == null || !cell.HasData)
                {
                    fillColor = isHovered ? ColPillEmptyHover : ColPillEmpty;
                    textColor = isHovered ? ColTextMuted : ColPillEmptyText;
                    borderColor = isHovered ? ColSkyAccent : ColPillEmptyBorder;
                    displayText = "-";
                }
                else if (cell.Percent >= 100)
                {
                    fillColor = isPressed ? ColPillGreenPressed : (isHovered ? ColPillGreenHover : ColPillGreen);
                    textColor = Color.White;
                    displayText = cell.Percent + "%";
                }
                else if (cell.Percent >= 90)
                {
                    fillColor = isPressed ? ColPillAmberPressed : (isHovered ? ColPillAmberHover : ColPillAmber);
                    textColor = ColPillAmberText;
                    displayText = cell.Percent + "%";
                }
                else
                {
                    fillColor = isPressed ? ColPillRedPressed : (isHovered ? ColPillRedHover : ColPillRed);
                    textColor = Color.White;
                    displayText = cell.Percent + "%";
                }
            }
            else
            {
                if (cell == null || cell.IsFutureDay || cell.IsSunday)
                {
                    fillColor = isHovered ? ColPillEmptyHover : ColPillEmpty;
                    textColor = isHovered ? ColTextMuted : ColPillEmptyText;
                    borderColor = isHovered ? ColSkyAccent : ColPillEmptyBorder;
                    displayText = "-";
                }
                else if (cell.ClosingStock < cell.MinStock)
                {
                    fillColor = isHovered ? ColInvLowHover : ColInvLowBg;
                    borderColor = ColInvLowBorder;
                    textColor = ColInvLowText;
                    displayText = cell.ClosingStock.ToString("N0");
                }
                else if (cell.ClosingStock > cell.MaxStock)
                {
                    fillColor = isHovered ? ColInvHighHover : ColInvHighBg;
                    borderColor = ColInvHighBorder;
                    textColor = ColInvHighText;
                    displayText = cell.ClosingStock.ToString("N0");
                }
                else
                {
                    fillColor = isHovered ? ColInvSafeHover : ColInvSafeBg;
                    borderColor = ColInvSafeBorder;
                    textColor = ColInvSafeText;
                    displayText = cell.ClosingStock.ToString("N0");
                }
            }

            using (GraphicsPath btnPath = CreateRoundedRectPath(btnRect, 4))
            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            {
                g.FillPath(fillBrush, btnPath);

                if (!borderColor.IsEmpty)
                {
                    using (Pen pen = new Pen(isHovered ? Color.FromArgb(220, 255, 255, 255) : borderColor, isHovered ? 1.3f : 1f))
                        g.DrawPath(pen, btnPath);
                }
                else if (isHovered)
                {
                    using (Pen hoverPen = new Pen(Color.FromArgb(215, 255, 255, 255), 1.4f))
                        g.DrawPath(hoverPen, btnPath);
                }
            }

            Font btnFont = (btnRect.Width >= 42 && displayText.Length <= 4) ? _fntPillPct : _fntPillPctSmall;
            using (SolidBrush textBrush = new SolidBrush(textColor))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(displayText, btnFont, textBrush, btnRect, sfCenter);
            }
        }

        private void DgvMatrix_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            int prevRow = _hoverRow;
            int prevCol = _hoverCol;

            bool isModelRow = (e.RowIndex >= 0 && e.RowIndex < dgvMatrix.Rows.Count && dgvMatrix.Rows[e.RowIndex].Tag is ModelProductionRow);
            _hoverRow = isModelRow ? e.RowIndex : -1;
            _hoverCol = isModelRow ? e.ColumnIndex : -1;

            bool isDayBtn = isModelRow && IsDayButtonColumn(e.ColumnIndex);
            dgvMatrix.Cursor = isDayBtn ? Cursors.Hand : Cursors.Default;

            if (prevRow != _hoverRow)
            {
                InvalidateRowSafe(prevRow);
                InvalidateRowSafe(_hoverRow);
            }
            else
            {
                InvalidateCellSafe(prevRow, prevCol);
                InvalidateCellSafe(_hoverRow, _hoverCol);
            }
        }

        private void DgvMatrix_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == _hoverRow && e.ColumnIndex == _hoverCol)
            {
                int oldRow = _hoverRow;
                int oldCol = _hoverCol;
                _hoverRow = -1;
                _hoverCol = -1;
                dgvMatrix.Cursor = Cursors.Default;
                InvalidateCellSafe(oldRow, oldCol);
                InvalidateRowSafe(oldRow);
            }
        }

        private void DgvMatrix_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (e.RowIndex >= 0 && dgvMatrix.Rows[e.RowIndex].Tag is ModelProductionRow && IsDayButtonColumn(e.ColumnIndex))
            {
                _pressedRow = e.RowIndex;
                _pressedCol = e.ColumnIndex;
                InvalidateCellSafe(_pressedRow, _pressedCol);
            }
        }

        private void DgvMatrix_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (_pressedRow >= 0 && _pressedCol >= 0)
            {
                int r = _pressedRow;
                int c = _pressedCol;
                _pressedRow = -1;
                _pressedCol = -1;
                InvalidateCellSafe(r, c);
            }
        }

        private void DgvMatrix_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !IsDayButtonColumn(e.ColumnIndex)) return;

            ModelProductionRow model = dgvMatrix.Rows[e.RowIndex].Tag as ModelProductionRow;
            if (model == null) return;

            DayProductionCell cellData = dgvMatrix.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DayProductionCell;
            if (cellData == null) return;

            OpenDayDetailForm(model, cellData);
        }

        private void ClearHoverCell()
        {
            int oldRow = _hoverRow;
            int oldCol = _hoverCol;
            _hoverRow = -1;
            _hoverCol = -1;
            _pressedRow = -1;
            _pressedCol = -1;
            dgvMatrix.Cursor = Cursors.Default;
            InvalidateCellSafe(oldRow, oldCol);
            InvalidateRowSafe(oldRow);
        }

        private void InvalidateCellSafe(int row, int col)
        {
            if (row >= 0 && row < dgvMatrix.Rows.Count && col >= 0 && col < dgvMatrix.Columns.Count)
            {
                dgvMatrix.InvalidateCell(col, row);
            }
        }

        private void InvalidateRowSafe(int row)
        {
            if (row >= 0 && row < dgvMatrix.Rows.Count)
            {
                dgvMatrix.InvalidateRow(row);
            }
        }

        #endregion

        #region Open Detail Form On Day Button Click

        private void OpenDayDetailForm(ModelProductionRow model, DayProductionCell data)
        {
            bool wasAutoScrolling = timerAutoScroll.Enabled;
            if (wasAutoScrolling) timerAutoScroll.Stop();

            DashboardDayDetailArgs detailArgs = frmDashboardProductionServices.getDayDetailArgs(model, data);

            if (this.MdiParent != null)
            {
                frmDemoDashboardDetail frmDetail = new frmDemoDashboardDetail(detailArgs);
                frmDetail.MdiParent = this.MdiParent;
                frmDetail.WindowState = FormWindowState.Maximized;
                frmDetail.FormClosed += (s, ev) =>
                {
                    if (!this.IsDisposed)
                    {
                        this.WindowState = FormWindowState.Maximized;
                        this.Activate();
                        this.BringToFront();
                        if (wasAutoScrolling && _autoScrollEnabled)
                            timerAutoScroll.Start();
                    }
                };
                frmDetail.Show();
                return;
            }

            try
            {
                using (frmDemoDashboardDetail frmDetail = new frmDemoDashboardDetail(detailArgs))
                {
                    frmDetail.StartPosition = FormStartPosition.Manual;
                    frmDetail.Bounds = this.Bounds;
                    frmDetail.WindowState = this.WindowState;
                    frmDetail.ShowDialog(this);
                }
            }
            finally
            {
                if (wasAutoScrolling && _autoScrollEnabled)
                    timerAutoScroll.Start();
            }
        }

        #endregion

        #region Helpers

        private static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                Rectangle r = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
                Color bg = e.Item.Selected ? ColSkySolid : ColCardBg;
                using (SolidBrush b = new SolidBrush(bg))
                {
                    e.Graphics.FillRectangle(b, r);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                Rectangle r = new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
                using (Pen p = new Pen(ColControlBorder, 1f))
                {
                    e.Graphics.DrawRectangle(p, r);
                }
            }
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => ColCardBg;
            public override Color MenuBorder => ColControlBorder;
            public override Color MenuItemBorder => ColSkySolid;
            public override Color MenuItemSelected => ColSkySolid;
            public override Color ImageMarginGradientBegin => ColCardBg;
            public override Color ImageMarginGradientMiddle => ColCardBg;
            public override Color ImageMarginGradientEnd => ColCardBg;
        }

        #endregion
    }
}
