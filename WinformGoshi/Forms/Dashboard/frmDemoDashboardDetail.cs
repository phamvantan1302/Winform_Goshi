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
    public partial class frmDemoDashboardDetail : Form
    {
        #region Palette & Fonts

        private static readonly Color ColBgOuter = Color.FromArgb(7, 12, 23);
        private static readonly Color ColTopBarLeft = Color.FromArgb(8, 22, 44);
        private static readonly Color ColTopBarMid = Color.FromArgb(12, 33, 66);
        private static readonly Color ColTopBarBorder = Color.FromArgb(22, 44, 78);

        private static readonly Color ColCardBg = Color.FromArgb(15, 23, 42);
        private static readonly Color ColCardBgLine = Color.FromArgb(14, 23, 41);
        private static readonly Color ColCardBorder = Color.FromArgb(30, 44, 70);
        private static readonly Color ColStripDark = Color.FromArgb(7, 13, 29);
        private static readonly Color ColStripBorder = Color.FromArgb(24, 37, 62);
        private static readonly Color ColStripDivider = Color.FromArgb(26, 41, 66);

        private static readonly Color ColControlDark = Color.FromArgb(8, 15, 30);
        private static readonly Color ColControlBorder = Color.FromArgb(33, 50, 77);
        private static readonly Color ColBackBtnBg = Color.FromArgb(20, 31, 53);
        private static readonly Color ColBackBtnHover = Color.FromArgb(28, 43, 71);
        private static readonly Color ColBackBtnBorder = Color.FromArgb(43, 61, 91);

        private static readonly Color ColLogoTop = Color.FromArgb(26, 40, 94);
        private static readonly Color ColLogoBottom = Color.FromArgb(16, 25, 60);
        private static readonly Color ColLogoBorder = Color.FromArgb(59, 95, 192);

        private static readonly Color ColSkyText = Color.FromArgb(56, 189, 248);
        private static readonly Color ColCyanText = Color.FromArgb(34, 211, 238);
        private static readonly Color ColSkySolid = Color.FromArgb(2, 132, 199);
        private static readonly Color ColSkyHover = Color.FromArgb(14, 165, 233);
        private static readonly Color ColSkyPressed = Color.FromArgb(3, 105, 161);

        private static readonly Color ColTvBadgeBg = Color.FromArgb(10, 55, 89);
        private static readonly Color ColTvBadgeBorder = Color.FromArgb(24, 108, 158);
        private static readonly Color ColTvBadgeText = Color.FromArgb(125, 211, 252);

        private static readonly Color ColInvBarBorder = Color.FromArgb(20, 98, 128);
        private static readonly Color ColInvOpenBg = Color.FromArgb(7, 13, 29);
        private static readonly Color ColInvOpenBorder = Color.FromArgb(31, 46, 73);
        private static readonly Color ColInvInBg = Color.FromArgb(5, 22, 27);
        private static readonly Color ColInvInBorder = Color.FromArgb(19, 88, 76);
        private static readonly Color ColInvOutBg = Color.FromArgb(23, 18, 12);
        private static readonly Color ColInvOutBorder = Color.FromArgb(118, 76, 21);
        private static readonly Color ColInvCloseBg = Color.FromArgb(12, 34, 52);
        private static readonly Color ColInvCloseBorder = Color.FromArgb(18, 118, 152);

        private static readonly Color ColIndigo = Color.FromArgb(129, 140, 248);
        private static readonly Color ColEmerald = Color.FromArgb(16, 185, 129);
        private static readonly Color ColEmeraldText = Color.FromArgb(52, 211, 153);
        private static readonly Color ColAmber = Color.FromArgb(245, 158, 11);
        private static readonly Color ColAmberText = Color.FromArgb(251, 191, 36);
        private static readonly Color ColRose = Color.FromArgb(244, 63, 94);
        private static readonly Color ColRoseText = Color.FromArgb(251, 113, 133);

        private static readonly Color ColOnlineBg = Color.FromArgb(11, 46, 43);
        private static readonly Color ColOnlineBorder = Color.FromArgb(22, 111, 95);
        private static readonly Color ColDemoBg = Color.FromArgb(43, 35, 18);
        private static readonly Color ColDemoBorder = Color.FromArgb(143, 108, 29);
        private static readonly Color ColDemoText = Color.FromArgb(245, 183, 49);

        private static readonly Color ColTextWhite = Color.FromArgb(248, 250, 252);
        private static readonly Color ColTextLight = Color.FromArgb(203, 213, 225);
        private static readonly Color ColTextMuted = Color.FromArgb(148, 163, 184);
        private static readonly Color ColTextSubtle = Color.FromArgb(100, 116, 139);

        private readonly Font _fntLogo = new Font("Segoe UI", 16f, FontStyle.Bold);
        private readonly Font _fntAppTitle = new Font("Segoe UI", 13.5f, FontStyle.Bold);
        private readonly Font _fntAppSub = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private readonly Font _fntBadge = new Font("Segoe UI", 7.4f, FontStyle.Bold);
        private readonly Font _fntClock = new Font("Consolas", 15f, FontStyle.Bold);
        private readonly Font _fntClockSub = new Font("Segoe UI", 7.8f, FontStyle.Bold);
        private readonly Font _fntMonthLabel = new Font("Segoe UI", 7.6f, FontStyle.Bold);
        private readonly Font _fntMonthValue = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private readonly Font _fntBreadcrumb = new Font("Segoe UI", 8.2f, FontStyle.Bold);

        private readonly Font _fntBackBtn = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        private readonly Font _fntModelHero = new Font("Segoe UI", 19f, FontStyle.Bold);
        private readonly Font _fntModelDate = new Font("Segoe UI", 8.4f, FontStyle.Bold);
        private readonly Font _fntCtBadge = new Font("Segoe UI", 8.0f, FontStyle.Bold);
        private readonly Font _fntShiftLabel = new Font("Segoe UI", 7.8f, FontStyle.Bold);
        private readonly Font _fntShiftBtn = new Font("Segoe UI", 8.3f, FontStyle.Bold);

        private readonly Font _fntKpiTitle = new Font("Segoe UI", 7.8f, FontStyle.Bold);
        private readonly Font _fntKpiValue = new Font("Consolas", 21f, FontStyle.Bold);
        private readonly Font _fntKpiDiff = new Font("Consolas", 13.5f, FontStyle.Bold);
        private readonly Font _fntKpiSub = new Font("Segoe UI", 7.8f, FontStyle.Regular);

        private readonly Font _fntInvTitle = new Font("Segoe UI", 8.4f, FontStyle.Bold);
        private readonly Font _fntInvSub = new Font("Segoe UI", 7.8f, FontStyle.Regular);
        private readonly Font _fntInvBoxLabel = new Font("Segoe UI", 6.8f, FontStyle.Bold);
        private readonly Font _fntInvBoxVal = new Font("Consolas", 12.2f, FontStyle.Bold);
        private readonly Font _fntInvBoxValBig = new Font("Consolas", 15.0f, FontStyle.Bold);
        private readonly Font _fntInvUnit = new Font("Segoe UI", 7.4f, FontStyle.Regular);
        private readonly Font _fntInvStatus = new Font("Segoe UI", 6.4f, FontStyle.Bold);

        private readonly Font _fntSectionTitle = new Font("Segoe UI", 9.6f, FontStyle.Bold);
        private readonly Font _fntSectionCount = new Font("Segoe UI", 10.0f, FontStyle.Bold);
        private readonly Font _fntSectionHint = new Font("Segoe UI", 7.8f, FontStyle.Regular);

        private readonly Font _fntLineCode = new Font("Consolas", 10.5f, FontStyle.Bold);
        private readonly Font _fntLineName = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        private readonly Font _fntLinePct = new Font("Segoe UI", 7.6f, FontStyle.Bold);
        private readonly Font _fntMetricLabel = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private readonly Font _fntMetricVal = new Font("Consolas", 13.5f, FontStyle.Bold);
        private readonly Font _fntNgBadge = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        private readonly Font _fntActionBtn = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        #endregion

        #region State & Data

        private enum ShiftFilter
        {
            AllDay = 0,
            DayShift = 1,
            NightShift = 2
        }

        private readonly string _modelCode;
        private readonly string _groupName;
        private readonly int _cycleTimeSeconds;
        private readonly DateTime _selectedDate;
        private readonly bool _hasData;
        private readonly int _minStock;
        private readonly int _maxStock;
        private readonly int _openingStock;
        private readonly int _lineInputQty;
        private readonly int _mesOutputQty;
        private readonly int _closingStock;
        private readonly string _exportStaff;
        private readonly List<MonthlyStockLedgerItem> _monthlyLedger;

        private ShiftFilter _activeShift = ShiftFilter.AllDay;
        private bool _hoverBreadcrumb = false;
        private bool _hoverBack = false;
        private bool _pressedBack = false;
        private bool _hoverShiftAll = false;
        private bool _hoverShiftDay = false;
        private bool _hoverShiftNight = false;
        private bool _hoverLedgerBtn = false;
        private bool _pressedLedgerBtn = false;
        private bool _isClosing = false;
        private bool _fontsDisposed = false;

        private OnlineLineSummary _onlineSummary = new OnlineLineSummary { OnlineCount = 10, TotalCount = 10 };
        private readonly List<LineShiftRecord> _lineRecords = new List<LineShiftRecord>();
        private readonly List<Panel> _lineCardPanels = new List<Panel>();
        private int _highlightedLineIndex = 0;

        #endregion

        public frmDemoDashboardDetail()
            : this(frmDashboardProductionServices.getDefaultDayDetailArgs())
        {
        }

        public frmDemoDashboardDetail(DashboardDayDetailArgs args)
        {
            if (args == null) args = frmDashboardProductionServices.getDefaultDayDetailArgs();

            _modelCode = string.IsNullOrWhiteSpace(args.ModelCode) ? "K90" : args.ModelCode;
            _groupName = string.IsNullOrWhiteSpace(args.GroupName) ? "Muffler Cup" : args.GroupName;
            _cycleTimeSeconds = args.CycleTimeSeconds > 0 ? args.CycleTimeSeconds : 32;
            _selectedDate = args.SelectedDate == DateTime.MinValue ? DateTime.Today : args.SelectedDate;
            _hasData = args.HasData;
            _minStock = args.MinStock > 0 ? args.MinStock : 300;
            _maxStock = args.MaxStock > 0 ? args.MaxStock : 900;
            _openingStock = args.OpeningStock;
            _lineInputQty = args.LineInputQty;
            _mesOutputQty = args.MesOutputQty;
            _closingStock = args.ClosingStock;
            _exportStaff = string.IsNullOrWhiteSpace(args.ExportStaff) ? "Nguyễn Văn A (Kho)" : args.ExportStaff;
            _monthlyLedger = (args.MonthlyLedger != null && args.MonthlyLedger.Count > 0)
                ? args.MonthlyLedger
                : frmDashboardProductionServices.getMonthlyStockLedger(_modelCode, _selectedDate.Year, _selectedDate.Month);

            InitializeComponent();
            this.Text = string.Format("GOSHI PRODUCTION DX - Chi tiết {0} ({1:dd/MM/yyyy})", _modelCode, _selectedDate);

            EnableDoubleBuffering();
            _onlineSummary = frmDashboardProductionServices.getOnlineLineSummary();
            LoadLineRecords(args.TargetPercent, args.PlanQty, args.ActualQty);
            WireEvents();
            RebuildLineCards();

            LayoutHeaderControls();
            LayoutBannerControls();
            LayoutKpiCards();
            LayoutInventoryControls();
            LayoutLineCards();

            timerClock.Start();
        }

        private void EnableDoubleBuffering()
        {
            SetDoubleBuffered(this);
            SetDoubleBuffered(pnlTopHeader);
            SetDoubleBuffered(pnlBreadcrumb);
            SetDoubleBuffered(pnlMonthSelector);
            SetDoubleBuffered(pnlMainContent);
            SetDoubleBuffered(pnlModelBanner);
            SetDoubleBuffered(pnlBackBtn);
            SetDoubleBuffered(pnlShiftGroup);
            SetDoubleBuffered(pnlShiftAll);
            SetDoubleBuffered(pnlShiftDay);
            SetDoubleBuffered(pnlShiftNight);
            SetDoubleBuffered(pnlKpiRow);
            SetDoubleBuffered(pnlKpiPlan);
            SetDoubleBuffered(pnlKpiGross);
            SetDoubleBuffered(pnlKpiNg);
            SetDoubleBuffered(pnlKpiOk);
            SetDoubleBuffered(pnlInventoryBar);
            SetDoubleBuffered(pnlStockLedgerBtn);
            SetDoubleBuffered(pnlSectionHeader);
            SetDoubleBuffered(pnlLinesHost);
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
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    NavigateBack();
                }
            };

            this.Load += (s, e) =>
            {
                LayoutHeaderControls();
                LayoutBannerControls();
                LayoutKpiCards();
                LayoutInventoryControls();
                LayoutLineCards();
            };

            this.Shown += (s, e) =>
            {
                LayoutHeaderControls();
                LayoutBannerControls();
                LayoutKpiCards();
                LayoutInventoryControls();
                LayoutLineCards();
            };

            this.FormClosing += (s, e) =>
            {
                _isClosing = true;
                timerClock.Stop();
            };

            this.Disposed += (s, e) => DisposeFonts();

            // Top header
            pnlTopHeader.Paint += PnlTopHeader_Paint;
            pnlTopHeader.Resize += (s, e) =>
            {
                if (_isClosing || _fontsDisposed || this.IsDisposed) return;
                LayoutHeaderControls();
                pnlTopHeader.Invalidate();
            };

            pnlBreadcrumb.Paint += PnlBreadcrumb_Paint;
            pnlBreadcrumb.MouseEnter += (s, e) => { _hoverBreadcrumb = true; pnlBreadcrumb.Invalidate(); };
            pnlBreadcrumb.MouseLeave += (s, e) => { _hoverBreadcrumb = false; pnlBreadcrumb.Invalidate(); };
            pnlBreadcrumb.Click += (s, e) => NavigateBack();

            pnlMonthSelector.Paint += PnlMonthSelector_Paint;

            // Banner & Back button & Shift selector
            pnlModelBanner.Paint += PnlModelBanner_Paint;
            pnlModelBanner.Resize += (s, e) =>
            {
                if (_isClosing || _fontsDisposed || this.IsDisposed) return;
                LayoutBannerControls();
                pnlModelBanner.Invalidate();
            };

            pnlBackBtn.Paint += PnlBackBtn_Paint;
            pnlBackBtn.MouseEnter += (s, e) => { _hoverBack = true; pnlBackBtn.Invalidate(); };
            pnlBackBtn.MouseLeave += (s, e) => { _hoverBack = false; _pressedBack = false; pnlBackBtn.Invalidate(); };
            pnlBackBtn.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _pressedBack = true; pnlBackBtn.Invalidate(); } };
            pnlBackBtn.MouseUp += (s, e) => { if (_pressedBack) { _pressedBack = false; pnlBackBtn.Invalidate(); } };
            pnlBackBtn.Click += (s, e) => NavigateBack();

            pnlShiftGroup.Paint += PnlShiftGroup_Paint;

            pnlShiftAll.Paint += (s, e) => PaintShiftButton(e.Graphics, pnlShiftAll, "Cả ngày", _activeShift == ShiftFilter.AllDay, _hoverShiftAll);
            pnlShiftAll.MouseEnter += (s, e) => { _hoverShiftAll = true; pnlShiftAll.Invalidate(); };
            pnlShiftAll.MouseLeave += (s, e) => { _hoverShiftAll = false; pnlShiftAll.Invalidate(); };
            pnlShiftAll.Click += (s, e) => SelectShift(ShiftFilter.AllDay);

            pnlShiftDay.Paint += (s, e) => PaintShiftButton(e.Graphics, pnlShiftDay, "Ca HC (Hành chính)", _activeShift == ShiftFilter.DayShift, _hoverShiftDay);
            pnlShiftDay.MouseEnter += (s, e) => { _hoverShiftDay = true; pnlShiftDay.Invalidate(); };
            pnlShiftDay.MouseLeave += (s, e) => { _hoverShiftDay = false; pnlShiftDay.Invalidate(); };
            pnlShiftDay.Click += (s, e) => SelectShift(ShiftFilter.DayShift);

            pnlShiftNight.Paint += (s, e) => PaintShiftButton(e.Graphics, pnlShiftNight, "Ca S4 (Ca đêm)", _activeShift == ShiftFilter.NightShift, _hoverShiftNight);
            pnlShiftNight.MouseEnter += (s, e) => { _hoverShiftNight = true; pnlShiftNight.Invalidate(); };
            pnlShiftNight.MouseLeave += (s, e) => { _hoverShiftNight = false; pnlShiftNight.Invalidate(); };
            pnlShiftNight.Click += (s, e) => SelectShift(ShiftFilter.NightShift);

            // KPI Row
            pnlKpiRow.Resize += (s, e) => { if (!_isClosing && !this.IsDisposed) LayoutKpiCards(); };
            pnlKpiPlan.Paint += PnlKpiPlan_Paint;
            pnlKpiGross.Paint += PnlKpiGross_Paint;
            pnlKpiNg.Paint += PnlKpiNg_Paint;
            pnlKpiOk.Paint += PnlKpiOk_Paint;

            // Inventory Bar
            pnlInventoryBar.Paint += PnlInventoryBar_Paint;
            pnlInventoryBar.Resize += (s, e) =>
            {
                if (_isClosing || _fontsDisposed || this.IsDisposed) return;
                LayoutInventoryControls();
                pnlInventoryBar.Invalidate();
            };

            pnlStockLedgerBtn.Paint += PnlStockLedgerBtn_Paint;
            pnlStockLedgerBtn.MouseEnter += (s, e) => { _hoverLedgerBtn = true; pnlStockLedgerBtn.Invalidate(); };
            pnlStockLedgerBtn.MouseLeave += (s, e) => { _hoverLedgerBtn = false; _pressedLedgerBtn = false; pnlStockLedgerBtn.Invalidate(); };
            pnlStockLedgerBtn.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _pressedLedgerBtn = true; pnlStockLedgerBtn.Invalidate(); } };
            pnlStockLedgerBtn.MouseUp += (s, e) => { if (_pressedLedgerBtn) { _pressedLedgerBtn = false; pnlStockLedgerBtn.Invalidate(); } };
            pnlStockLedgerBtn.Click += (s, e) => ShowMonthlyStockLedgerDialog();

            // Section Header & Lines host
            pnlSectionHeader.Paint += PnlSectionHeader_Paint;
            pnlLinesHost.Resize += (s, e) => { if (!_isClosing && !this.IsDisposed) LayoutLineCards(); };

            timerClock.Tick += (s, e) =>
            {
                if (!_isClosing && !this.IsDisposed && pnlTopHeader.IsHandleCreated)
                    pnlTopHeader.Invalidate();
            };
        }

        private void NavigateBack()
        {
            if (_isClosing || this.IsDisposed) return;
            _isClosing = true;
            timerClock.Stop();
            this.Close();
        }

        private void DisposeFonts()
        {
            if (_fontsDisposed) return;
            _fontsDisposed = true;

            timerClock.Stop();

            _fntLogo.Dispose();
            _fntAppTitle.Dispose();
            _fntAppSub.Dispose();
            _fntBadge.Dispose();
            _fntClock.Dispose();
            _fntClockSub.Dispose();
            _fntMonthLabel.Dispose();
            _fntMonthValue.Dispose();
            _fntBreadcrumb.Dispose();
            _fntBackBtn.Dispose();
            _fntModelHero.Dispose();
            _fntModelDate.Dispose();
            _fntCtBadge.Dispose();
            _fntShiftLabel.Dispose();
            _fntShiftBtn.Dispose();
            _fntKpiTitle.Dispose();
            _fntKpiValue.Dispose();
            _fntKpiDiff.Dispose();
            _fntKpiSub.Dispose();
            _fntInvTitle.Dispose();
            _fntInvSub.Dispose();
            _fntInvBoxLabel.Dispose();
            _fntInvBoxVal.Dispose();
            _fntInvBoxValBig.Dispose();
            _fntInvUnit.Dispose();
            _fntInvStatus.Dispose();
            _fntSectionTitle.Dispose();
            _fntSectionCount.Dispose();
            _fntSectionHint.Dispose();
            _fntLineCode.Dispose();
            _fntLineName.Dispose();
            _fntLinePct.Dispose();
            _fntMetricLabel.Dispose();
            _fntMetricVal.Dispose();
            _fntNgBadge.Dispose();
            _fntActionBtn.Dispose();
        }

        #region Data Loading (via Service)

        private void LoadLineRecords(int targetPercent, int totalPlanQty, int totalActualQty)
        {
            _lineRecords.Clear();
            var records = frmDashboardProductionServices.getLineShiftDetails(
                _modelCode,
                _selectedDate,
                targetPercent,
                totalPlanQty,
                totalActualQty,
                _hasData);

            if (records != null && records.Count > 0)
            {
                _lineRecords.AddRange(records);
            }
        }

        private LineMetrics GetMetrics(LineShiftRecord rec)
        {
            int plan, ok, ng;
            if (_activeShift == ShiftFilter.DayShift)
            {
                plan = rec.DayPlan;
                ok = rec.DayOk;
                ng = rec.DayNg;
            }
            else if (_activeShift == ShiftFilter.NightShift)
            {
                plan = rec.NightPlan;
                ok = rec.NightOk;
                ng = rec.NightNg;
            }
            else
            {
                plan = rec.DayPlan + rec.NightPlan;
                ok = rec.DayOk + rec.NightOk;
                ng = rec.DayNg + rec.NightNg;
            }

            return new LineMetrics
            {
                Plan = plan,
                Gross = ok + ng,
                Ng = ng,
                Ok = ok,
                Diff = ok - plan,
                Percent = plan > 0 ? Math.Round(ok * 100.0 / plan, 1) : 0.0
            };
        }

        private LineMetrics GetTotalMetrics()
        {
            int plan = 0, gross = 0, ng = 0, ok = 0;
            foreach (var rec in _lineRecords)
            {
                var m = GetMetrics(rec);
                plan += m.Plan;
                gross += m.Gross;
                ng += m.Ng;
                ok += m.Ok;
            }

            return new LineMetrics
            {
                Plan = plan,
                Gross = gross,
                Ng = ng,
                Ok = ok,
                Diff = ok - plan,
                Percent = plan > 0 ? Math.Round(ok * 100.0 / plan, 1) : 0.0
            };
        }

        private void SelectShift(ShiftFilter shift)
        {
            if (_activeShift == shift) return;
            _activeShift = shift;

            pnlShiftAll.Invalidate();
            pnlShiftDay.Invalidate();
            pnlShiftNight.Invalidate();
            pnlKpiPlan.Invalidate();
            pnlKpiGross.Invalidate();
            pnlKpiNg.Invalidate();
            pnlKpiOk.Invalidate();

            foreach (Panel card in _lineCardPanels)
            {
                card.Invalidate();
            }
        }

        #endregion

        #region Responsive Layout

        private void LayoutHeaderControls()
        {
            if (_isClosing || _fontsDisposed || this.IsDisposed || pnlTopHeader.IsDisposed || pnlBreadcrumb.IsDisposed)
                return;

            int clockBlockWidth = 200;
            int dividerX = pnlTopHeader.Width - clockBlockWidth;

            pnlMonthSelector.Left = Math.Max(700, dividerX - 18 - pnlMonthSelector.Width);
            pnlMonthSelector.Top = (pnlTopHeader.Height - pnlMonthSelector.Height) / 2;

            string bcPart1 = "Tổng quan Tháng";
            string bcPart2 = string.Format(" /  {0} ({1:dd/MM})", _modelCode, _selectedDate);
            using (Graphics g = pnlBreadcrumb.CreateGraphics())
            {
                int w1 = (int)Math.Ceiling(g.MeasureString(bcPart1, _fntBreadcrumb).Width);
                int w2 = (int)Math.Ceiling(g.MeasureString(bcPart2, _fntBreadcrumb).Width);
                pnlBreadcrumb.Width = Math.Max(200, w1 + w2 + 22);
            }

            pnlBreadcrumb.Left = Math.Max(520, pnlMonthSelector.Left - 14 - pnlBreadcrumb.Width);
            pnlBreadcrumb.Top = (pnlTopHeader.Height - pnlBreadcrumb.Height) / 2;
        }

        private void LayoutBannerControls()
        {
            if (_isClosing || this.IsDisposed) return;

            pnlBackBtn.Left = 18;
            pnlBackBtn.Top = (pnlModelBanner.Height - pnlBackBtn.Height) / 2;

            pnlShiftGroup.Left = Math.Max(540, pnlModelBanner.Width - pnlShiftGroup.Width - 18);
            pnlShiftGroup.Top = (pnlModelBanner.Height - pnlShiftGroup.Height) / 2;
        }

        private void LayoutKpiCards()
        {
            if (_isClosing || this.IsDisposed) return;

            int gap = 14;
            int totalW = pnlKpiRow.ClientSize.Width;
            if (totalW <= 0) return;

            int cardW = (totalW - (gap * 3)) / 4;
            int cardH = 104;

            Panel[] cards = { pnlKpiPlan, pnlKpiGross, pnlKpiNg, pnlKpiOk };
            for (int i = 0; i < cards.Length; i++)
            {
                int x = i * (cardW + gap);
                int w = (i == 3) ? (totalW - x) : cardW;
                cards[i].SetBounds(x, 0, w, cardH);
                cards[i].Invalidate();
            }
        }

        private void LayoutInventoryControls()
        {
            if (_isClosing || this.IsDisposed) return;

            pnlStockLedgerBtn.Left = Math.Max(600, pnlInventoryBar.Width - pnlStockLedgerBtn.Width - 18);
            pnlStockLedgerBtn.Top = (pnlInventoryBar.Height - pnlStockLedgerBtn.Height) / 2;
        }

        private void RebuildLineCards()
        {
            pnlLinesHost.SuspendLayout();
            foreach (Panel p in _lineCardPanels)
            {
                pnlLinesHost.Controls.Remove(p);
                p.Dispose();
            }
            _lineCardPanels.Clear();

            if (_lineRecords.Count == 0)
            {
                Panel emptyCard = new Panel
                {
                    BackColor = ColBgOuter,
                    Height = 96
                };
                SetDoubleBuffered(emptyCard);
                emptyCard.Paint += (s, e) =>
                {
                    if (_fontsDisposed || this.IsDisposed) return;
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    Rectangle r = new Rectangle(0, 0, emptyCard.Width - 1, emptyCard.Height - 1);
                    using (GraphicsPath p = CreateRoundedRectPath(r, 8))
                    using (SolidBrush bg = new SolidBrush(ColCardBgLine))
                    using (Pen border = new Pen(ColCardBorder, 1f))
                    using (SolidBrush txt = new SolidBrush(ColTextMuted))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.FillPath(bg, p);
                        g.DrawPath(border, p);
                        string msg = _selectedDate.DayOfWeek == DayOfWeek.Sunday
                            ? string.Format("Chủ Nhật ({0:dd/MM/yyyy}) - Lịch nghỉ sản xuất của Model {1}", _selectedDate, _modelCode)
                            : string.Format("Chưa phát sinh kế hoạch / dữ liệu chạy chuyền cho Model {0} ngày {1:dd/MM/yyyy}", _modelCode, _selectedDate);
                        g.DrawString(msg, _fntSectionTitle, txt, r, sf);
                    }
                };
                _lineCardPanels.Add(emptyCard);
                pnlLinesHost.Controls.Add(emptyCard);
                pnlLinesHost.ResumeLayout(true);
                LayoutLineCards();
                return;
            }

            for (int i = 0; i < _lineRecords.Count; i++)
            {
                int index = i;
                LineShiftRecord record = _lineRecords[i];
                LineCardState state = new LineCardState { Index = index, Record = record };

                Panel card = new Panel
                {
                    BackColor = ColBgOuter,
                    Height = 92,
                    Tag = state
                };
                SetDoubleBuffered(card);

                card.Paint += LineCard_Paint;
                card.MouseMove += (s, e) =>
                {
                    Rectangle btnRect = GetActionButtonRect(card.ClientSize);
                    bool overBtn = btnRect.Contains(e.Location);
                    bool changed = false;

                    if (state.HoverButton != overBtn)
                    {
                        state.HoverButton = overBtn;
                        changed = true;
                    }

                    if (!state.HoverCard)
                    {
                        state.HoverCard = true;
                        changed = true;
                    }

                    if (_highlightedLineIndex != index)
                    {
                        int prev = _highlightedLineIndex;
                        _highlightedLineIndex = index;
                        if (prev >= 0 && prev < _lineCardPanels.Count)
                            _lineCardPanels[prev].Invalidate();
                        changed = true;
                    }

                    card.Cursor = overBtn ? Cursors.Hand : Cursors.Default;
                    if (changed) card.Invalidate();
                };

                card.MouseLeave += (s, e) =>
                {
                    state.HoverCard = false;
                    state.HoverButton = false;
                    state.PressedButton = false;
                    card.Cursor = Cursors.Default;
                    card.Invalidate();
                };

                card.MouseDown += (s, e) =>
                {
                    if (e.Button != MouseButtons.Left) return;
                    if (GetActionButtonRect(card.ClientSize).Contains(e.Location))
                    {
                        state.PressedButton = true;
                        card.Invalidate();
                    }
                };

                card.MouseUp += (s, e) =>
                {
                    if (state.PressedButton)
                    {
                        state.PressedButton = false;
                        card.Invalidate();
                        if (GetActionButtonRect(card.ClientSize).Contains(e.Location))
                        {
                            OpenLineProgressChart(record);
                        }
                    }
                };

                _lineCardPanels.Add(card);
                pnlLinesHost.Controls.Add(card);
            }

            pnlLinesHost.ResumeLayout(true);
            LayoutLineCards();
        }

        private void LayoutLineCards()
        {
            if (_isClosing || this.IsDisposed || _lineCardPanels.Count == 0) return;

            int gap = 14;
            int totalNeededH = _lineCardPanels.Sum(p => p.Height) + Math.Max(0, (_lineCardPanels.Count - 1) * gap);
            int scrollW = totalNeededH > pnlLinesHost.ClientSize.Height ? SystemInformation.VerticalScrollBarWidth + 4 : 0;
            int cardW = Math.Max(600, pnlLinesHost.ClientSize.Width - scrollW);

            pnlLinesHost.SuspendLayout();
            pnlLinesHost.AutoScroll = false;
            int y = 0;
            foreach (Panel card in _lineCardPanels)
            {
                card.SetBounds(0, y, cardW, card.Height);
                card.Invalidate();
                y += card.Height + gap;
            }
            pnlLinesHost.AutoScroll = totalNeededH > pnlLinesHost.ClientSize.Height;
            pnlLinesHost.ResumeLayout(true);
        }

        private static Rectangle GetActionButtonRect(Size cardSize)
        {
            int btnW = 176;
            int btnH = 42;
            return new Rectangle(cardSize.Width - btnW - 18, (cardSize.Height - btnH) / 2, btnW, btnH);
        }

        #endregion

        #region Custom Painting - Header, Banner, KPI & Inventory Bar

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

            // Logo "G"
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

            string titleText = "GOSHI PRODUCTION DX";
            string subText = "HỆ THỐNG GIÁM SÁT TIẾN ĐỘ SẢN XUẤT TẬP TRUNG TOÀN NHÀ MÁY";

            using (SolidBrush titleBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush subBrush = new SolidBrush(ColSkyText))
            {
                g.DrawString(titleText, _fntAppTitle, titleBrush, 62, 11);
                g.DrawString(subText, _fntAppSub, subBrush, 63, 37);
            }

            int titleRight = 62 + (int)Math.Ceiling(g.MeasureString(titleText, _fntAppTitle).Width) + 8;

            // Badge 1: 10/10 LINE ONLINE
            string onlineText = string.Format("{0}/{1} LINE ONLINE", _onlineSummary.OnlineCount, _onlineSummary.TotalCount);
            int onlineW = (int)Math.Ceiling(g.MeasureString(onlineText, _fntBadge).Width) + 24;
            Rectangle onlineRect = new Rectangle(titleRight, 14, onlineW, 21);
            using (GraphicsPath p = CreateRoundedRectPath(onlineRect, 10))
            using (SolidBrush b = new SolidBrush(ColOnlineBg))
            using (Pen pen = new Pen(ColOnlineBorder, 1f))
            using (SolidBrush dotBrush = new SolidBrush(ColEmerald))
            using (SolidBrush txtBrush = new SolidBrush(ColEmeraldText))
            using (StringFormat sfOnline = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
                g.FillEllipse(dotBrush, onlineRect.X + 8, onlineRect.Y + 7, 6, 6);
                g.DrawString(onlineText, _fntBadge, txtBrush, new RectangleF(onlineRect.X + 18, onlineRect.Y, onlineRect.Width - 20, onlineRect.Height), sfOnline);
            }

            //// Badge 2: TV 55" 4K UHD (3840×2160)
            //string tvText = "TV 55\" 4K UHD (3840×2160)";
            //int tvW = (int)Math.Ceiling(g.MeasureString(tvText, _fntBadge).Width) + 18;
            //Rectangle tvRect = new Rectangle(onlineRect.Right + 10, 14, tvW, 21);
            //using (GraphicsPath p = CreateRoundedRectPath(tvRect, 5))
            //using (SolidBrush b = new SolidBrush(ColTvBadgeBg))
            //using (Pen pen = new Pen(ColTvBadgeBorder, 1f))
            //using (SolidBrush txtBrush = new SolidBrush(ColTvBadgeText))
            //using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            //{
            //    g.FillPath(b, p);
            //    g.DrawPath(pen, p);
            //    g.DrawString(tvText, _fntBadge, txtBrush, tvRect, sf);
            //}

            // Right divider & Live Clock
            int dividerX = rect.Width - 200;
            using (Pen divPen = new Pen(Color.FromArgb(29, 48, 77), 1f))
            {
                g.DrawLine(divPen, dividerX, 13, dividerX, rect.Height - 13);
            }

            DateTime now = DateTime.Now;
            string clockStr = now.ToString("HH:mm:ss");
            string shiftName = (now.Hour >= 6 && now.Hour < 18) ? "Ca HC" : "Ca Đêm";
            string dateShiftStr = string.Format("Hôm nay: {0:dd/MM/yyyy} • {1}", DateTime.Today, shiftName);

            using (SolidBrush clockBrush = new SolidBrush(ColTextWhite))
            using (SolidBrush subBrush = new SolidBrush(ColSkyText))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
            {
                g.DrawString(clockStr, _fntClock, clockBrush, new RectangleF(dividerX + 8, 9, rect.Width - dividerX - 24, 28), sfRight);
                g.DrawString(dateShiftStr, _fntClockSub, subBrush, new RectangleF(dividerX + 8, 37, rect.Width - dividerX - 24, 18), sfRight);
            }
        }

        private void PnlBreadcrumb_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlBreadcrumb.Width - 1, pnlBreadcrumb.Height - 1);
            Color bg = _hoverBreadcrumb ? Color.FromArgb(17, 34, 62) : ColControlDark;
            Color border = _hoverBreadcrumb ? ColSkyHover : ColControlBorder;

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen pen = new Pen(border, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            string part1 = "Tổng quan Tháng";
            string sep = "  /  ";
            string part2 = string.Format("{0} ({1:dd/MM})", _modelCode, _selectedDate);

            float x = 11f;
            float centerY = pnlBreadcrumb.Height / 2f;

            using (SolidBrush linkBrush = new SolidBrush(ColSkyText))
            using (SolidBrush sepBrush = new SolidBrush(ColTextSubtle))
            using (SolidBrush curBrush = new SolidBrush(ColTextWhite))
            using (StringFormat sf = StringFormat.GenericTypographic)
            {
                sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

                SizeF s1 = g.MeasureString(part1, _fntBreadcrumb, 300, sf);
                g.DrawString(part1, _fntBreadcrumb, linkBrush, x, centerY - s1.Height / 2f, sf);
                x += s1.Width;

                SizeF sSep = g.MeasureString(sep, _fntBreadcrumb, 100, sf);
                g.DrawString(sep, _fntBreadcrumb, sepBrush, x, centerY - sSep.Height / 2f, sf);
                x += sSep.Width;

                SizeF s2 = g.MeasureString(part2, _fntBreadcrumb, 300, sf);
                g.DrawString(part2, _fntBreadcrumb, curBrush, x, centerY - s2.Height / 2f, sf);
            }
        }

        private void PnlMonthSelector_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlMonthSelector.Width - 1, pnlMonthSelector.Height - 1);
            using (GraphicsPath path = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen p = new Pen(ColControlBorder, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            DateTime today = DateTime.Today;
            bool isCurrentMonth = (_selectedDate.Year == today.Year && _selectedDate.Month == today.Month);
            string value = isCurrentMonth
                ? string.Format("{0:00} / {1} (Hiện tại)", _selectedDate.Month, _selectedDate.Year)
                : string.Format("{0:00} / {1}", _selectedDate.Month, _selectedDate.Year);

            using (SolidBrush lblBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush valBrush = new SolidBrush(ColTextWhite))
            using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("THÁNG:", _fntMonthLabel, lblBrush, new RectangleF(11, 0, 56, pnlMonthSelector.Height), sfLeft);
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

        private void PnlModelBanner_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle card = new Rectangle(0, 0, pnlModelBanner.Width - 1, pnlModelBanner.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(card, 8))
            using (SolidBrush bg = new SolidBrush(ColCardBg))
            using (Pen border = new Pen(ColCardBorder, 1f))
            {
                g.FillPath(bg, p);
                g.DrawPath(border, p);
            }

            int textX = pnlBackBtn.Right + 18;
            using (SolidBrush skyBrush = new SolidBrush(ColSkyText))
            using (SolidBrush subBrush = new SolidBrush(ColTextLight))
            {
                g.DrawString(_modelCode, _fntModelHero, skyBrush, textX, 12);

                int codeW = (int)Math.Ceiling(g.MeasureString(_modelCode, _fntModelHero).Width);
                string ctText = string.Format("{0} • Cycle Time chuẩn: {1}s", _groupName, _cycleTimeSeconds);
                int ctW = (int)Math.Ceiling(g.MeasureString(ctText, _fntCtBadge).Width) + 20;
                Rectangle ctRect = new Rectangle(textX + codeW + 8, 19, ctW, 24);

                using (GraphicsPath ctPath = CreateRoundedRectPath(ctRect, 4))
                using (SolidBrush ctBg = new SolidBrush(Color.FromArgb(22, 33, 54)))
                using (Pen ctBorder = new Pen(Color.FromArgb(43, 61, 92), 1f))
                using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.FillPath(ctBg, ctPath);
                    g.DrawPath(ctBorder, ctPath);
                    g.DrawString(ctText, _fntCtBadge, subBrush, ctRect, sfCenter);
                }

                string detailDateStr = string.Format("CHI TIẾT SẢN XUẤT NGÀY {0:dd/MM/yyyy}", _selectedDate);
                g.DrawString(detailDateStr, _fntModelDate, subBrush, textX + 2, 48);
            }
        }

        private void PnlBackBtn_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, _pressedBack ? 1 : 0, pnlBackBtn.Width - 1, pnlBackBtn.Height - 1 - (_pressedBack ? 1 : 0));
            Color bg = _pressedBack ? Color.FromArgb(14, 24, 42) : (_hoverBack ? ColBackBtnHover : ColBackBtnBg);
            Color border = (_hoverBack || _pressedBack) ? ColSkyHover : ColBackBtnBorder;

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen pen = new Pen(border, 1f))
            using (SolidBrush txt = new SolidBrush(ColTextWhite))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
                g.DrawString("← Quay lại Tổng quan", _fntBackBtn, txt, r, sf);
            }
        }

        private void PnlShiftGroup_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnlShiftGroup.Width - 1, pnlShiftGroup.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 8))
            using (SolidBrush b = new SolidBrush(ColControlDark))
            using (Pen pen = new Pen(ColControlBorder, 1f))
            using (SolidBrush lbl = new SolidBrush(ColTextMuted))
            using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
                g.DrawString("CHỌN CA:", _fntShiftLabel, lbl, new RectangleF(14, 0, 62, pnlShiftGroup.Height), sfLeft);
            }
        }

        private void PaintShiftButton(Graphics g, Panel pnl, string label, bool active, bool hovered)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);
            Color bg = active ? ColSkySolid : (hovered ? Color.FromArgb(20, 33, 56) : ColControlDark);
            Color fg = active ? Color.White : (hovered ? ColTextWhite : ColTextLight);

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (SolidBrush txt = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawString(label, _fntShiftBtn, txt, r, sf);
            }
        }

        private void PnlKpiPlan_Paint(object sender, PaintEventArgs e)
        {
            var m = GetTotalMetrics();
            PaintKpiCard(
                e.Graphics,
                pnlKpiPlan.ClientRectangle,
                "KẾ HOẠCH (PLAN)",
                m.Plan.ToString("N0"),
                null,
                ColSkyText,
                Color.Empty,
                "Tổng chỉ tiêu phân bổ các Line");
        }

        private void PnlKpiGross_Paint(object sender, PaintEventArgs e)
        {
            var m = GetTotalMetrics();
            PaintKpiCard(
                e.Graphics,
                pnlKpiGross.ClientRectangle,
                "PLC ĐẾM (GROSS)",
                m.Gross.ToString("N0"),
                null,
                ColIndigo,
                Color.Empty,
                "Tổng xung đếm từ máy (OK + NG)");
        }

        private void PnlKpiNg_Paint(object sender, PaintEventArgs e)
        {
            var m = GetTotalMetrics();
            PaintKpiCard(
                e.Graphics,
                pnlKpiNg.ClientRectangle,
                "HÀNG NG (NHẬP CUỐI CA)",
                m.Ng.ToString("N0"),
                null,
                ColRose,
                Color.Empty,
                "Trừ trực tiếp khỏi sản lượng PLC");
        }

        private void PnlKpiOk_Paint(object sender, PaintEventArgs e)
        {
            var m = GetTotalMetrics();
            Color valColor = !_hasData ? ColTextSubtle : GetStatusAccentColor(m.Percent);
            string diffText = !_hasData
                ? "(0)"
                : string.Format("({0}{1:N0})", m.Diff >= 0 ? "+" : "", m.Diff);
            Color diffColor = !_hasData ? ColTextSubtle : (m.Diff >= 0 ? ColEmeraldText : ColRoseText);

            PaintKpiCard(
                e.Graphics,
                pnlKpiOk.ClientRectangle,
                "THỰC TẾ ĐẠT (OK) & CHÊNH LỆCH",
                m.Ok.ToString("N0"),
                diffText,
                valColor,
                diffColor,
                "Công thức: Thực tế (OK) = PLC Đếm - Hàng NG");
        }

        private void PaintKpiCard(
            Graphics g,
            Rectangle bounds,
            string title,
            string mainValue,
            string diffSuffix,
            Color valueColor,
            Color diffColor,
            string caption)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(r, 8))
            using (SolidBrush bg = new SolidBrush(ColCardBg))
            using (Pen border = new Pen(ColCardBorder, 1f))
            using (SolidBrush titleBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush valBrush = new SolidBrush(valueColor))
            using (SolidBrush subBrush = new SolidBrush(ColTextSubtle))
            {
                g.FillPath(bg, p);
                g.DrawPath(border, p);

                g.DrawString(title, _fntKpiTitle, titleBrush, 18, 15);
                g.DrawString(mainValue, _fntKpiValue, valBrush, 16, 36);

                if (!string.IsNullOrEmpty(diffSuffix))
                {
                    int valW = (int)Math.Ceiling(g.MeasureString(mainValue, _fntKpiValue).Width);
                    using (SolidBrush dBrush = new SolidBrush(diffColor))
                    {
                        g.DrawString(diffSuffix, _fntKpiDiff, dBrush, 16 + valW + 4, 46);
                    }
                }

                g.DrawString(caption, _fntKpiSub, subBrush, 18, bounds.Height - 26);
            }
        }

        private void PnlInventoryBar_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle card = new Rectangle(0, 0, pnlInventoryBar.Width - 1, pnlInventoryBar.Height - 1);
            using (GraphicsPath p = CreateRoundedRectPath(card, 8))
            using (SolidBrush bg = new SolidBrush(ColCardBg))
            using (Pen border = new Pen(ColInvBarBorder, 1.1f))
            {
                g.FillPath(bg, p);
                g.DrawPath(border, p);
            }

            // Left cyan vertical bar
            Rectangle accent = new Rectangle(16, 26, 4, 28);
            using (GraphicsPath ap = CreateRoundedRectPath(accent, 2))
            using (SolidBrush ab = new SolidBrush(ColCyanText))
            {
                g.FillPath(ab, ap);
            }

            // Right-side 4 inventory boxes positioned cleanly to the left of pnlStockLedgerBtn
            bool compact = pnlInventoryBar.Width < 1340;
            int gap = 10;
            int boxH = 58;
            int boxY = (pnlInventoryBar.Height - boxH) / 2;

            int wClose = compact ? 168 : 196;
            int wOut = compact ? 124 : 148;
            int wIn = compact ? 124 : 148;
            int wOpen = compact ? 104 : 118;

            int rightCursor = pnlStockLedgerBtn.Left - 12;

            Rectangle rectClose = new Rectangle(rightCursor - wClose, boxY, wClose, boxH);
            rightCursor = rectClose.Left - gap;

            Rectangle rectOut = new Rectangle(rightCursor - wOut, boxY, wOut, boxH);
            rightCursor = rectOut.Left - gap;

            Rectangle rectIn = new Rectangle(rightCursor - wIn, boxY, wIn, boxH);
            rightCursor = rectIn.Left - gap;

            Rectangle rectOpen = new Rectangle(rightCursor - wOpen, boxY, wOpen, boxH);

            // Left title & formula (clipped safely before rectOpen)
            int leftTextW = Math.Max(180, rectOpen.Left - 38);
            using (SolidBrush titleBrush = new SolidBrush(ColCyanText))
            using (SolidBrush subBrush = new SolidBrush(ColTextMuted))
            using (StringFormat sfEllipsis = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString("TỒN KHO & NHẬP - XUẤT TRONG NGÀY", _fntInvTitle, titleBrush, new RectangleF(30, 21, leftTextW, 20), sfEllipsis);

                string formula = string.Format(
                    "Tồn cuối ({0:N0}) = Tồn đầu ({1:N0}) + Nhập Line (+{2:N0}) - Xuất MES (-{3:N0}) • Phiếu xuất: {4}",
                    _closingStock, _openingStock, _lineInputQty, _mesOutputQty, _exportStaff);
                g.DrawString(formula, _fntInvSub, subBrush, new RectangleF(30, 42, leftTextW, 18), sfEllipsis);
            }

            // Box 1: TỒN ĐẦU NGÀY
            DrawInventoryMetricBox(
                g, rectOpen, ColInvOpenBg, ColInvOpenBorder,
                "TỒN ĐẦU NGÀY", ColTextMuted,
                _openingStock.ToString("N0"), ColTextWhite);

            // Box 2: + NHẬP KHO (LINE)
            DrawInventoryMetricBox(
                g, rectIn, ColInvInBg, ColInvInBorder,
                "+ NHẬP KHO (LINE)", ColEmeraldText,
                "+" + _lineInputQty.ToString("N0"), ColEmeraldText);

            // Box 3: - XUẤT KHO (MES)
            DrawInventoryMetricBox(
                g, rectOut, ColInvOutBg, ColInvOutBorder,
                "- XUẤT KHO (MES)", ColAmberText,
                "-" + _mesOutputQty.ToString("N0"), ColAmberText);

            // Box 4: TỒN CUỐI NGÀY + Status Badge
            DrawClosingStockBox(g, rectClose);
        }

        private void DrawInventoryMetricBox(
            Graphics g,
            Rectangle rect,
            Color bgColor,
            Color borderColor,
            string title,
            Color titleColor,
            string valueText,
            Color valueColor)
        {
            using (GraphicsPath p = CreateRoundedRectPath(rect, 6))
            using (SolidBrush bg = new SolidBrush(bgColor))
            using (Pen border = new Pen(borderColor, 1f))
            using (SolidBrush tb = new SolidBrush(titleColor))
            using (SolidBrush vb = new SolidBrush(valueColor))
            using (SolidBrush ub = new SolidBrush(ColTextSubtle))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(bg, p);
                g.DrawPath(border, p);

                g.DrawString(title, _fntInvBoxLabel, tb, new RectangleF(rect.X + 8, rect.Y + 7, rect.Width - 18, 15), sfRight);

                string unit = "pcs";
                int unitW = (int)Math.Ceiling(g.MeasureString(unit, _fntInvUnit).Width);
                g.DrawString(unit, _fntInvUnit, ub, new RectangleF(rect.Right - unitW - 10, rect.Y + 29, unitW + 2, 18), sfRight);
                g.DrawString(valueText, _fntInvBoxVal, vb, new RectangleF(rect.X + 6, rect.Y + 24, rect.Width - unitW - 18, 24), sfRight);
            }
        }

        private void DrawClosingStockBox(Graphics g, Rectangle rect)
        {
            using (GraphicsPath p = CreateRoundedRectPath(rect, 6))
            using (SolidBrush bg = new SolidBrush(ColInvCloseBg))
            using (Pen border = new Pen(ColInvCloseBorder, 1.2f))
            {
                g.FillPath(bg, p);
                g.DrawPath(border, p);
            }

            // Status pill on top-right
            bool belowMin = _closingStock < _minStock;
            bool aboveMax = _closingStock > _maxStock;

            string statusText = belowMin
                ? string.Format("DƯỚI MIN ({0:N0})", _minStock)
                : (aboveMax ? string.Format("VƯỢT MAX ({0:N0})", _maxStock) : "AN TOÀN");

            Color stBg = belowMin
                ? Color.FromArgb(66, 15, 34)
                : (aboveMax ? Color.FromArgb(61, 35, 11) : ColOnlineBg);
            Color stBorder = belowMin
                ? Color.FromArgb(190, 35, 76)
                : (aboveMax ? Color.FromArgb(180, 108, 16) : ColOnlineBorder);
            Color stTxt = belowMin
                ? Color.FromArgb(253, 164, 175)
                : (aboveMax ? Color.FromArgb(253, 224, 71) : ColEmeraldText);

            int badgeW = (int)Math.Ceiling(g.MeasureString(statusText, _fntInvStatus).Width) + 10;
            Rectangle badgeRect = new Rectangle(rect.Right - badgeW - 9, rect.Y + 7, badgeW, 16);

            using (GraphicsPath bp = CreateRoundedRectPath(badgeRect, 3))
            using (SolidBrush bBg = new SolidBrush(stBg))
            using (Pen bPen = new Pen(stBorder, 1f))
            using (SolidBrush bTxt = new SolidBrush(stTxt))
            using (SolidBrush lblBrush = new SolidBrush(ColSkyText))
            using (SolidBrush valBrush = new SolidBrush(ColCyanText))
            using (SolidBrush unitBrush = new SolidBrush(ColTextLight))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(bBg, bp);
                g.DrawPath(bPen, bp);
                g.DrawString(statusText, _fntInvStatus, bTxt, badgeRect, sfCenter);

                g.DrawString("TỒN CUỐI NGÀY", _fntInvBoxLabel, lblBrush, new RectangleF(rect.X + 10, rect.Y + 7, Math.Max(40, badgeRect.Left - rect.X - 12), 16), sfLeft);

                string unit = "pcs";
                int unitW = (int)Math.Ceiling(g.MeasureString(unit, _fntInvUnit).Width);
                g.DrawString(unit, _fntInvUnit, unitBrush, new RectangleF(rect.Right - unitW - 10, rect.Y + 32, unitW + 2, 18), sfRight);
                g.DrawString(_closingStock.ToString("N0"), _fntInvBoxValBig, valBrush, new RectangleF(rect.X + 10, rect.Y + 25, rect.Width - unitW - 20, 27), sfRight);
            }
        }

        private void PnlStockLedgerBtn_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle r = new Rectangle(0, _pressedLedgerBtn ? 1 : 0, pnlStockLedgerBtn.Width - 1, pnlStockLedgerBtn.Height - 1 - (_pressedLedgerBtn ? 1 : 0));
            Color bg = _pressedLedgerBtn
                ? Color.FromArgb(14, 24, 42)
                : (_hoverLedgerBtn ? Color.FromArgb(26, 46, 72) : ColBackBtnBg);
            Color border = (_hoverLedgerBtn || _pressedLedgerBtn) ? ColCyanText : Color.FromArgb(46, 68, 99);

            using (GraphicsPath p = CreateRoundedRectPath(r, 6))
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen pen = new Pen(border, 1f))
            using (SolidBrush txt = new SolidBrush(ColTextWhite))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
                g.DrawString("Sổ kho tháng →", _fntActionBtn, txt, r, sf);
            }
        }

        private void PnlSectionHeader_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Green vertical accent pill
            Rectangle bar = new Rectangle(0, 10, 4, 18);
            using (GraphicsPath bp = CreateRoundedRectPath(bar, 2))
            using (SolidBrush bb = new SolidBrush(ColEmerald))
            {
                g.FillPath(bb, bp);
            }

            string part1 = "DANH SÁCH DÂY CHUYỀN THAM GIA SẢN XUẤT ( ";
            string part2 = _lineRecords.Count.ToString();
            string part3 = " LINE)";

            float x = 12f;
            float cy = pnlSectionHeader.Height / 2f;

            using (SolidBrush wb = new SolidBrush(ColTextWhite))
            using (SolidBrush eb = new SolidBrush(ColEmeraldText))
            using (StringFormat sf = StringFormat.GenericTypographic)
            {
                sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

                SizeF s1 = g.MeasureString(part1, _fntSectionTitle, 800, sf);
                g.DrawString(part1, _fntSectionTitle, wb, x, cy - s1.Height / 2f, sf);
                x += s1.Width;

                SizeF s2 = g.MeasureString(part2, _fntSectionCount, 100, sf);
                g.DrawString(part2, _fntSectionCount, eb, x, cy - s2.Height / 2f, sf);
                x += s2.Width;

                SizeF s3 = g.MeasureString(part3, _fntSectionTitle, 200, sf);
                g.DrawString(part3, _fntSectionTitle, wb, x, cy - s3.Height / 2f, sf);
            }

            string hint = "Bấm vào \"Mở Dashboard Dây chuyền →\" để xem chi tiết tiến độ theo giờ của từng ca";
            using (SolidBrush hintBrush = new SolidBrush(ColTextMuted))
            using (StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(hint, _fntSectionHint, hintBrush, new RectangleF(460, 0, pnlSectionHeader.Width - 462, pnlSectionHeader.Height), sfRight);
            }
        }

        #endregion

        #region Custom Painting - Line Cards

        private void LineCard_Paint(object sender, PaintEventArgs e)
        {
            if (_fontsDisposed || this.IsDisposed) return;

            Panel card = sender as Panel;
            if (card == null) return;

            LineCardState state = card.Tag as LineCardState;
            if (state == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            LineMetrics m = GetMetrics(state.Record);
            bool highlighted = (state.Index == _highlightedLineIndex) || state.HoverCard;

            // 1. Outer rounded Line Card
            Rectangle outerRect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            Color borderColor = highlighted ? ColSkyHover : ColCardBorder;
            float borderWidth = highlighted ? 1.3f : 1f;

            using (GraphicsPath outerPath = CreateRoundedRectPath(outerRect, 8))
            using (SolidBrush outerBg = new SolidBrush(ColCardBgLine))
            using (Pen outerPen = new Pen(borderColor, borderWidth))
            {
                g.FillPath(outerBg, outerPath);
                g.DrawPath(outerPen, outerPath);
            }

            // 2. Left Line Badge Box ("L02" / "L04")
            Rectangle codeBox = new Rectangle(18, (card.Height - 44) / 2, 44, 44);
            using (GraphicsPath cbPath = CreateRoundedRectPath(codeBox, 8))
            using (SolidBrush cbBg = new SolidBrush(Color.FromArgb(21, 32, 54)))
            using (Pen cbPen = new Pen(Color.FromArgb(39, 58, 89), 1f))
            using (SolidBrush codeBrush = new SolidBrush(ColSkyText))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(cbBg, cbPath);
                g.DrawPath(cbPen, cbPath);
                g.DrawString(state.Record.ShortCode, _fntLineCode, codeBrush, codeBox, sfCenter);
            }

            // 3. Line Name & Status Pill ("LINE 02" + "Đạt 101.5%")
            using (SolidBrush nameBrush = new SolidBrush(ColTextWhite))
            {
                g.DrawString(state.Record.LineName, _fntLineName, nameBrush, 74, 21);
            }

            Color pctAccent = GetStatusAccentColor(m.Percent);
            Color pctBg = m.Percent >= 100.0
                ? ColOnlineBg
                : (m.Percent >= 90.0 ? ColDemoBg : Color.FromArgb(52, 16, 28));
            Color pctBorder = m.Percent >= 100.0
                ? ColOnlineBorder
                : (m.Percent >= 90.0 ? ColDemoBorder : Color.FromArgb(148, 30, 62));

            string pctBadgeText = string.Format("Đạt {0:0.0}%", m.Percent);
            int pctBadgeW = (int)Math.Ceiling(g.MeasureString(pctBadgeText, _fntLinePct).Width) + 16;
            Rectangle pctRect = new Rectangle(74, 46, pctBadgeW, 21);
            using (GraphicsPath pp = CreateRoundedRectPath(pctRect, 10))
            using (SolidBrush pb = new SolidBrush(pctBg))
            using (Pen ppen = new Pen(pctBorder, 1f))
            using (SolidBrush pt = new SolidBrush(pctAccent))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(pb, pp);
                g.DrawPath(ppen, pp);
                g.DrawString(pctBadgeText, _fntLinePct, pt, pctRect, sfCenter);
            }

            // 4. Right Action Button ("Xem biểu đồ tiến độ →")
            Rectangle btnRect = GetActionButtonRect(card.ClientSize);
            if (state.PressedButton) btnRect.Offset(0, 1);

            Color btnFill = state.PressedButton ? ColSkyPressed : (state.HoverButton ? ColSkyHover : ColSkySolid);
            using (GraphicsPath bp = CreateRoundedRectPath(btnRect, 6))
            using (SolidBrush bb = new SolidBrush(btnFill))
            using (SolidBrush bt = new SolidBrush(Color.White))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(bb, bp);
                g.DrawString("Xem biểu đồ tiến độ →", _fntActionBtn, bt, btnRect, sfCenter);
            }

            // 5. Center Dark Metric Strip (5 equal columns)
            int stripX = 216;
            int stripRight = btnRect.Left - 18;
            int stripW = Math.Max(320, stripRight - stripX);
            Rectangle stripRect = new Rectangle(stripX, 14, stripW, card.Height - 28);

            using (GraphicsPath sp = CreateRoundedRectPath(stripRect, 7))
            using (SolidBrush sb = new SolidBrush(ColStripDark))
            using (Pen spen = new Pen(ColStripBorder, 1f))
            {
                g.FillPath(sb, sp);
                g.DrawPath(spen, sp);
            }

            int colW = stripRect.Width / 5;
            using (Pen divPen = new Pen(ColStripDivider, 1f))
            {
                for (int c = 1; c < 5; c++)
                {
                    int dx = stripRect.X + (c * colW);
                    g.DrawLine(divPen, dx, stripRect.Y + 12, dx, stripRect.Bottom - 12);
                }
            }

            DrawMetricColumn(g, new Rectangle(stripRect.X, stripRect.Y, colW, stripRect.Height),
                "KHSX (PLAN)", m.Plan.ToString("N0"), ColSkyText);

            DrawMetricColumn(g, new Rectangle(stripRect.X + colW, stripRect.Y, colW, stripRect.Height),
                "PLC ĐẾM (GROSS)", m.Gross.ToString("N0"), ColIndigo);

            DrawNgMetricColumn(g, new Rectangle(stripRect.X + colW * 2, stripRect.Y, colW, stripRect.Height),
                m.Ng, state.Record.IsNgFinalized);

            DrawMetricColumn(g, new Rectangle(stripRect.X + colW * 3, stripRect.Y, colW, stripRect.Height),
                "THỰC TẾ ĐẠT (OK)", m.Ok.ToString("N0"), pctAccent);

            string difStr = (m.Diff >= 0 ? "+" : "") + m.Diff.ToString("N0");
            Color difCol = m.Diff >= 0 ? ColEmeraldText : ColRoseText;
            DrawMetricColumn(g, new Rectangle(stripRect.X + colW * 4, stripRect.Y, stripRect.Width - colW * 4, stripRect.Height),
                "CHÊNH LỆCH (DIF)", difStr, difCol);
        }

        private void DrawMetricColumn(Graphics g, Rectangle cell, string label, string value, Color valueColor)
        {
            using (SolidBrush lblBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush valBrush = new SolidBrush(valueColor))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(label, _fntMetricLabel, lblBrush, new RectangleF(cell.X, cell.Y + 8, cell.Width, 16), sfCenter);
                g.DrawString(value, _fntMetricVal, valBrush, new RectangleF(cell.X, cell.Y + 26, cell.Width, 28), sfCenter);
            }
        }

        private void DrawNgMetricColumn(Graphics g, Rectangle cell, int ngValue, bool finalized)
        {
            using (SolidBrush lblBrush = new SolidBrush(ColTextMuted))
            using (SolidBrush valBrush = new SolidBrush(ColRose))
            using (StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString("HÀNG NG", _fntMetricLabel, lblBrush, new RectangleF(cell.X, cell.Y + 8, cell.Width, 16), sfCenter);

                string ngStr = ngValue.ToString("N0");
                int valW = (int)Math.Ceiling(g.MeasureString(ngStr, _fntMetricVal).Width);
                string badgeText = finalized ? "Đã chốt NG" : "Chưa chốt";
                int badgeW = (int)Math.Ceiling(g.MeasureString(badgeText, _fntNgBadge).Width) + 12;
                int totalW = valW + 6 + badgeW;

                int startX = cell.X + Math.Max(4, (cell.Width - totalW) / 2);
                g.DrawString(ngStr, _fntMetricVal, valBrush, startX, cell.Y + 29);

                Rectangle bRect = new Rectangle(startX + valW + 5, cell.Y + 30, badgeW, 20);
                using (GraphicsPath bp = CreateRoundedRectPath(bRect, 4))
                using (SolidBrush bBg = new SolidBrush(finalized ? ColOnlineBg : ColDemoBg))
                using (Pen bPen = new Pen(finalized ? ColOnlineBorder : ColDemoBorder, 1f))
                using (SolidBrush bTxt = new SolidBrush(finalized ? ColEmeraldText : ColDemoText))
                {
                    g.FillPath(bBg, bp);
                    g.DrawPath(bPen, bp);
                    g.DrawString(badgeText, _fntNgBadge, bTxt, bRect, sfCenter);
                }
            }
        }

        #endregion

        #region Dialogs (Sổ kho tháng & Line Progress Chart)

        private void ShowMonthlyStockLedgerDialog()
        {
            using (Form dlg = new Form())
            {
                dlg.FormBorderStyle = FormBorderStyle.None;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Size = new Size(880, 560);
                dlg.BackColor = ColCardBg;
                dlg.ShowInTaskbar = false;
                dlg.KeyPreview = true;
                SetDoubleBuffered(dlg);

                dlg.Paint += (s, pe) =>
                {
                    Graphics g = pe.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    using (Pen pen = new Pen(ColInvBarBorder, 1.5f))
                        g.DrawRectangle(pen, 0, 0, dlg.Width - 1, dlg.Height - 1);

                    using (SolidBrush topBar = new SolidBrush(ColCyanText))
                        g.FillRectangle(topBar, 1, 1, dlg.Width - 2, 4);

                    using (SolidBrush wb = new SolidBrush(ColTextWhite))
                    using (SolidBrush cb = new SolidBrush(ColCyanText))
                    using (SolidBrush mb = new SolidBrush(ColTextMuted))
                    {
                        g.DrawString(string.Format("SỔ KHO THÁNG {0:00}/{1}  •  MODEL {2}", _selectedDate.Month, _selectedDate.Year, _modelCode),
                            _fntAppTitle, wb, 20, 18);
                        g.DrawString(string.Format("Nhóm: {0}  •  Định mức tồn: Min {1:N0} pcs — Max {2:N0} pcs", _groupName, _minStock, _maxStock),
                            _fntModelDate, cb, 21, 46);
                        g.DrawString("Công thức: Tồn cuối = Tồn đầu + Nhập Line (OK) - Xuất kho MES", _fntInvSub, mb, 21, 66);
                    }
                };

                DataGridView dgvLedger = new DataGridView
                {
                    Location = new Point(20, 92),
                    Size = new Size(dlg.Width - 40, dlg.Height - 152),
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    BorderStyle = BorderStyle.None,
                    BackgroundColor = ColStripDark,
                    GridColor = ColStripDivider,
                    EnableHeadersVisualStyles = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    ColumnHeadersHeight = 36,
                    ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
                };
                SetDoubleBuffered(dgvLedger);

                dgvLedger.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(17, 27, 46),
                    ForeColor = ColSkyText,
                    Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                };
                dgvLedger.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = ColStripDark,
                    ForeColor = ColTextWhite,
                    SelectionBackColor = Color.FromArgb(20, 46, 74),
                    SelectionForeColor = ColTextWhite,
                    Font = new Font("Consolas", 9.0f, FontStyle.Regular),
                    Alignment = DataGridViewContentAlignment.MiddleRight
                };

                dgvLedger.Columns.Add("colDate", "NGÀY");
                dgvLedger.Columns.Add("colOpen", "TỒN ĐẦU");
                dgvLedger.Columns.Add("colIn", "+ NHẬP LINE");
                dgvLedger.Columns.Add("colOut", "- XUẤT MES");
                dgvLedger.Columns.Add("colClose", "TỒN CUỐI");
                dgvLedger.Columns.Add("colStatus", "TRẠNG THÁI");
                dgvLedger.Columns.Add("colStaff", "PHIẾU XUẤT");

                dgvLedger.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLedger.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvLedger.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvLedger.Columns[6].FillWeight = 135;

                var items = _monthlyLedger.Count > 0
                    ? _monthlyLedger
                    : new List<MonthlyStockLedgerItem>
                    {
                        new MonthlyStockLedgerItem
                        {
                            Date = _selectedDate,
                            HasProduction = _hasData,
                            OpeningStock = _openingStock,
                            LineInputQty = _lineInputQty,
                            MesOutputQty = _mesOutputQty,
                            ClosingStock = _closingStock,
                            ExportStaff = _exportStaff
                        }
                    };

                foreach (var it in items)
                {
                    string status = it.IsSunday
                        ? "Chủ Nhật (Nghỉ)"
                        : (it.ClosingStock < _minStock
                            ? string.Format("<Min ({0:N0})", _minStock)
                            : (it.ClosingStock > _maxStock ? string.Format(">Max ({0:N0})", _maxStock) : "An toàn"));

                    int idx = dgvLedger.Rows.Add(
                        it.Date.ToString("dd/MM/yyyy"),
                        it.OpeningStock.ToString("N0"),
                        it.LineInputQty > 0 ? "+" + it.LineInputQty.ToString("N0") : "0",
                        it.MesOutputQty > 0 ? "-" + it.MesOutputQty.ToString("N0") : "0",
                        it.ClosingStock.ToString("N0"),
                        status,
                        string.IsNullOrEmpty(it.ExportStaff) ? "-" : it.ExportStaff);

                    var row = dgvLedger.Rows[idx];
                    row.Height = 30;
                    row.Cells[2].Style.ForeColor = ColEmeraldText;
                    row.Cells[3].Style.ForeColor = ColAmberText;
                    row.Cells[4].Style.ForeColor = it.ClosingStock < _minStock ? ColRoseText : (it.ClosingStock > _maxStock ? ColAmberText : ColCyanText);
                    row.Cells[5].Style.ForeColor = it.IsSunday ? ColRoseText : (it.ClosingStock < _minStock ? ColRoseText : (it.ClosingStock > _maxStock ? ColAmberText : ColEmeraldText));

                    if (it.Date.Date == _selectedDate.Date)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(14, 42, 68);
                    }
                    else if (it.IsSunday)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(30, 12, 24);
                    }
                }

                dlg.Controls.Add(dgvLedger);

                Button btnClose = new Button
                {
                    Text = "Đóng",
                    Size = new Size(96, 32),
                    Location = new Point(dlg.Width - 116, dlg.Height - 46),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColSkySolid,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, ev) => dlg.Close();
                dlg.Controls.Add(btnClose);
                dlg.CancelButton = btnClose;

                dlg.ShowDialog(this);
            }
        }

        private void OpenLineProgressChart(LineShiftRecord line)
        {
            var m = GetMetrics(line);
            string shiftLabel = _activeShift == ShiftFilter.AllDay
                ? "Cả ngày"
                : (_activeShift == ShiftFilter.DayShift ? "Ca HC (Hành chính)" : "Ca S4 (Ca đêm)");

            using (Form dlg = new Form())
            {
                dlg.FormBorderStyle = FormBorderStyle.None;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Size = new Size(440, 230);
                dlg.BackColor = ColCardBg;
                dlg.ShowInTaskbar = false;
                SetDoubleBuffered(dlg);

                dlg.Paint += (s, pe) =>
                {
                    Graphics g = pe.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    using (Pen pen = new Pen(ColSkyHover, 1.4f))
                        g.DrawRectangle(pen, 0, 0, dlg.Width - 1, dlg.Height - 1);

                    using (SolidBrush topBar = new SolidBrush(ColSkySolid))
                        g.FillRectangle(topBar, 1, 1, dlg.Width - 2, 4);

                    using (SolidBrush wb = new SolidBrush(ColTextWhite))
                    using (SolidBrush sb = new SolidBrush(ColSkyText))
                    using (SolidBrush mb = new SolidBrush(ColTextLight))
                    using (SolidBrush sub = new SolidBrush(ColTextSubtle))
                    {
                        g.DrawString(string.Format("{0}  •  MODEL {1}", line.LineName, _modelCode), _fntAppTitle, wb, 20, 20);
                        g.DrawString(string.Format("{0}  •  Ngày {1:dd/MM/yyyy}  •  {2}  •  CT: {3}s", _groupName, _selectedDate, shiftLabel, _cycleTimeSeconds), _fntModelDate, sb, 21, 48);

                        string summary = string.Format(
                            "KHSX (Plan): {0:N0}   |   PLC Đếm: {1:N0}   |   Hàng NG: {2:N0}\nThực tế đạt (OK): {3:N0} ({4:0.0}%)   |   Chênh lệch: {5}{6:N0}",
                            m.Plan, m.Gross, m.Ng, m.Ok, m.Percent, m.Diff >= 0 ? "+" : "", m.Diff);
                        g.DrawString(summary, _fntBackBtn, mb, new RectangleF(20, 86, dlg.Width - 40, 56));
                        g.DrawString("Sẵn sàng kết nối biểu đồ tiến độ chi tiết theo giờ (frmDashboardTTSX).", _fntKpiSub, sub, 20, 148);
                    }
                };

                Button btnClose = new Button
                {
                    Text = "Đóng",
                    Size = new Size(92, 32),
                    Location = new Point(dlg.Width - 112, dlg.Height - 46),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ColSkySolid,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, ev) => dlg.Close();
                dlg.Controls.Add(btnClose);
                dlg.CancelButton = btnClose;

                dlg.ShowDialog(this);
            }
        }

        #endregion

        #region Helpers & Nested Models

        private static Color GetStatusAccentColor(double percent)
        {
            if (percent >= 100.0) return ColEmerald;
            if (percent >= 90.0) return ColAmber;
            return ColRose;
        }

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

        private sealed class LineCardState
        {
            public int Index { get; set; }
            public LineShiftRecord Record { get; set; }
            public bool HoverCard { get; set; }
            public bool HoverButton { get; set; }
            public bool PressedButton { get; set; }
        }

        #endregion
    }
}
