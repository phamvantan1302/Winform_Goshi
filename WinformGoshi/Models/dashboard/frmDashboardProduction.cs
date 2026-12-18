using System;
using System.Collections.Generic;

namespace WinformGoshi.Models.dashboard
{
    public class frmDashboardProduction
    {
        public class OnlineLineSummary
        {
            public int OnlineCount { get; set; }
            public int TotalCount { get; set; }
        }

        public class GroupHeaderRow
        {
            public string GroupName { get; set; }
            public int ModelCount { get; set; }
        }

        public class ModelProductionRow
        {
            public string GroupName { get; set; }
            public string ModelCode { get; set; }
            public int CycleTimeSeconds { get; set; }
            public int MinStock { get; set; }
            public int MaxStock { get; set; }
            public int CurrentStock { get; set; }
            public int TotalPlanMonth { get; set; }
            public int TotalActualMonth { get; set; }
            public double CumulativePercent { get; set; }
            public bool HasSlowDay { get; set; }
            public bool HasStockWarning { get; set; }
            public List<DayProductionCell> Days { get; set; } = new List<DayProductionCell>();
        }

        public class DayProductionCell
        {
            public string GroupName { get; set; }
            public string ModelCode { get; set; }
            public int CycleTimeSeconds { get; set; }
            public DateTime Date { get; set; }
            public int Day { get; set; }
            public bool IsSunday { get; set; }
            public bool IsFutureDay { get; set; }
            public bool HasData { get; set; }
            public int Percent { get; set; }
            public int PlanQty { get; set; }
            public int ActualQty { get; set; }
            public int MinStock { get; set; }
            public int MaxStock { get; set; }
            public int OpeningStock { get; set; }
            public int LineInputQty { get; set; }
            public int MesOutputQty { get; set; }
            public int ClosingStock { get; set; }
            public string ExportStaff { get; set; }
        }

        public class MonthlyStockLedgerItem
        {
            public DateTime Date { get; set; }
            public bool IsSunday { get; set; }
            public bool HasProduction { get; set; }
            public int OpeningStock { get; set; }
            public int LineInputQty { get; set; }
            public int MesOutputQty { get; set; }
            public int ClosingStock { get; set; }
            public string ExportStaff { get; set; }
        }

        public class DashboardDayDetailArgs
        {
            public string ModelCode { get; set; }
            public string GroupName { get; set; }
            public int CycleTimeSeconds { get; set; }
            public DateTime SelectedDate { get; set; }
            public int TargetPercent { get; set; }
            public int PlanQty { get; set; }
            public int ActualQty { get; set; }
            public bool HasData { get; set; }
            public int MinStock { get; set; }
            public int MaxStock { get; set; }
            public int OpeningStock { get; set; }
            public int LineInputQty { get; set; }
            public int MesOutputQty { get; set; }
            public int ClosingStock { get; set; }
            public string ExportStaff { get; set; }
            public List<MonthlyStockLedgerItem> MonthlyLedger { get; set; } = new List<MonthlyStockLedgerItem>();
        }

        public class LineShiftRecord
        {
            public string ShortCode { get; set; }
            public string LineName { get; set; }
            public int DayPlan { get; set; }
            public int DayOk { get; set; }
            public int DayNg { get; set; }
            public int NightPlan { get; set; }
            public int NightOk { get; set; }
            public int NightNg { get; set; }
            public bool IsNgFinalized { get; set; }
        }

        public class LineMetrics
        {
            public int Plan { get; set; }
            public int Gross { get; set; }
            public int Ng { get; set; }
            public int Ok { get; set; }
            public int Diff { get; set; }
            public double Percent { get; set; }
        }
    }
}
