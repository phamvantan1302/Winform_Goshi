using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using static WinformGoshi.Models.dashboard.frmDashboardProduction;

namespace WinformGoshi.Sevices.dashboard
{
    public class frmDashboardProductionServices
    {
        /// <summary>
        /// Lấy số lượng dây chuyền đang Online trên tổng số dây chuyền.
        /// TODO: Thay thế bằng truy vấn PostgreSQL (Globals.NpgsqlConnection) khi kết nối DB thật.
        /// </summary>
        public static OnlineLineSummary getOnlineLineSummary()
        {
            return new OnlineLineSummary
            {
                OnlineCount = 10,
                TotalCount = 10
            };
        }

        /// <summary>
        /// Lấy ma trận tiến độ KHSX & tồn kho theo từng ngày trong tháng cho tất cả Model.
        /// TODO: Thay phần sinh dữ liệu mẫu bên dưới bằng câu lệnh SELECT từ database MES.
        /// </summary>
        public static List<ModelProductionRow> getMonthlyProductionMatrix(int year, int month)
        {
            DateTime today = DateTime.Today;
            int daysInMonth = DateTime.DaysInMonth(year, month);
            bool isCurrentMonth = (year == today.Year && month == today.Month);
            int maxActiveDay = isCurrentMonth ? today.Day : daysInMonth;

            var rows = new List<ModelProductionRow>();

            // Dữ liệu mô phỏng 17 Model chia theo 3 nhóm (Muffler Cup, Rim Forming, Muffler Scooter)
            var seedModels = new[]
            {
                // Nhóm 1: MUFFLER CUP (3 mã)
                new { Group = "Muffler Cup", Code = "K89", Ct = 35, Min = 250, Max = 800, Stock = 395, PlanTot = 33450, ActTot = 33471, Cum = 100.1,
                      Pcts = new int?[] { 95, 102, 102, 102, 95, null, 102, 102, 95, 102, 101, 102, null, 102, 102, 101 } },
                new { Group = "Muffler Cup", Code = "K90", Ct = 32, Min = 300, Max = 900, Stock = 60, PlanTot = 22400, ActTot = 22299, Cum = 99.5,
                      Pcts = new int?[] { 102, 102, 101, 95, 102, null, 102, 94, 102, 102, 102, 95, null, 102, 102, 95 } },
                new { Group = "Muffler Cup", Code = "K73", Ct = 40, Min = 250, Max = 900, Stock = 569, PlanTot = 22450, ActTot = 21428, Cum = 95.4,
                      Pcts = new int?[] { 102, 102, 84, 102, 101, null, 95, 102, 84, 101, 95, 84, null, 102, 83, 102 } },

                // Nhóm 2: RIM FORMING (6 mã)
                new { Group = "Rim Forming", Code = "Vành 17*1.6 HVN", Ct = 28, Min = 300, Max = 950, Stock = 656, PlanTot = 22250, ActTot = 22253, Cum = 100.0,
                      Pcts = new int?[] { 102, 94, 102, 102, 102, null, 101, 102, 102, 95, 102, 101, null, 95, 102, 102 } },
                new { Group = "Rim Forming", Code = "Vành 17*1.6 TPN", Ct = 28, Min = 250, Max = 875, Stock = 1768, PlanTot = 22550, ActTot = 22543, Cum = 100.0,
                      Pcts = new int?[] { 95, 102, 102, 101, 95, null, 102, 102, 94, 102, 102, 102, null, 101, 102, 102 } },
                new { Group = "Rim Forming", Code = "Vành 17*1.2 HVN", Ct = 26, Min = 250, Max = 900, Stock = 630, PlanTot = 22350, ActTot = 22231, Cum = 99.5,
                      Pcts = new int?[] { 101, 102, 102, 95, 102, null, 102, 95, 102, 102, 101, 95, null, 102, 102, 94 } },
                new { Group = "Rim Forming", Code = "Vành 17*1.2 TPN", Ct = 26, Min = 250, Max = 900, Stock = 717, PlanTot = 22400, ActTot = 22306, Cum = 99.6,
                      Pcts = new int?[] { 102, 102, 94, 102, 102, null, 95, 101, 102, 102, 95, 102, null, 102, 95, 102 } },
                new { Group = "Rim Forming", Code = "Vành 16 F", Ct = 30, Min = 250, Max = 900, Stock = 554, PlanTot = 22450, ActTot = 22463, Cum = 100.1,
                      Pcts = new int?[] { 102, 95, 102, 102, 101, null, 102, 102, 102, 94, 102, 102, null, 95, 101, 102 } },
                new { Group = "Rim Forming", Code = "Vành 16 R", Ct = 30, Min = 250, Max = 850, Stock = 60, PlanTot = 22250, ActTot = 21201, Cum = 95.3,
                      Pcts = new int?[] { 95, 101, 84, 102, 95, null, 101, 102, 84, 102, 102, 83, null, 102, 84, 102 } },

                // Nhóm 3: MUFFLER SCOOTER (8 mã)
                new { Group = "Muffler Scooter", Code = "K2C", Ct = 38, Min = 250, Max = 950, Stock = 528, PlanTot = 22550, ActTot = 22457, Cum = 99.6,
                      Pcts = new int?[] { 102, 102, 102, 94, 102, null, 102, 95, 101, 102, 102, 95, null, 101, 102, 95 } },
                new { Group = "Muffler Scooter", Code = "K3A", Ct = 34, Min = 250, Max = 950, Stock = 615, PlanTot = 22350, ActTot = 22238, Cum = 99.5,
                      Pcts = new int?[] { 101, 102, 95, 102, 102, null, 95, 102, 102, 102, 94, 102, null, 102, 95, 101 } },
                new { Group = "Muffler Scooter", Code = "K1Y", Ct = 38, Min = 350, Max = 1400, Stock = 1927, PlanTot = 22400, ActTot = 22403, Cum = 100.0,
                      Pcts = new int?[] { 102, 95, 101, 102, 102, null, 102, 101, 102, 95, 102, 102, null, 95, 102, 102 } },
                new { Group = "Muffler Scooter", Code = "K1Z", Ct = 35, Min = 250, Max = 900, Stock = 485, PlanTot = 22300, ActTot = 22245, Cum = 99.8,
                      Pcts = new int?[] { 102, 101, 102, 95, 102, null, 102, 102, 95, 102, 101, 102, null, 102, 101, 102 } },
                new { Group = "Muffler Scooter", Code = "K0J", Ct = 32, Min = 300, Max = 950, Stock = 112, PlanTot = 22150, ActTot = 21164, Cum = 95.5,
                      Pcts = new int?[] { 95, 102, 85, 102, 94, null, 101, 102, 84, 102, 95, 86, null, 102, 95, 101 } },
                new { Group = "Muffler Scooter", Code = "K2S", Ct = 36, Min = 250, Max = 900, Stock = 640, PlanTot = 22400, ActTot = 22448, Cum = 100.2,
                      Pcts = new int?[] { 102, 102, 101, 102, 95, null, 102, 95, 102, 102, 101, 102, null, 102, 102, 95 } },
                new { Group = "Muffler Scooter", Code = "K1N", Ct = 34, Min = 250, Max = 900, Stock = 592, PlanTot = 22250, ActTot = 22139, Cum = 99.5,
                      Pcts = new int?[] { 101, 95, 102, 102, 101, null, 95, 102, 102, 94, 102, 102, null, 95, 102, 102 } },
                new { Group = "Muffler Scooter", Code = "K01", Ct = 31, Min = 250, Max = 900, Stock = 510, PlanTot = 22350, ActTot = 22380, Cum = 100.1,
                      Pcts = new int?[] { 102, 101, 95, 102, 102, null, 102, 102, 95, 101, 102, 102, null, 102, 101, 102 } }
            };

            string[] staffNames = { "Nguyễn Văn A (Kho)", "Trần Thị B (Kho)", "Lê Minh C (Kho)", "Phạm Quốc D (Kho)" };

            for (int m = 0; m < seedModels.Length; m++)
            {
                var seed = seedModels[m];
                var row = new ModelProductionRow
                {
                    GroupName = seed.Group,
                    ModelCode = seed.Code,
                    CycleTimeSeconds = seed.Ct,
                    MinStock = seed.Min,
                    MaxStock = seed.Max,
                    Days = new List<DayProductionCell>(daysInMonth)
                };

                Random rng = new Random((year * 10000) + (month * 100) + m * 37 + 11);
                long sumPlan = 0;
                long sumActual = 0;
                bool hasSlow = false;

                int activeWorkDays = 0;
                for (int d = 1; d <= maxActiveDay; d++)
                {
                    if (new DateTime(year, month, d).DayOfWeek != DayOfWeek.Sunday)
                        activeWorkDays++;
                }
                int avgDayPlan = activeWorkDays > 0
                    ? Math.Max(1200, (int)Math.Round((double)seed.PlanTot / Math.Max(activeWorkDays, 12) / 50.0) * 50)
                    : 1650;

                int runningStock = Math.Max(40, seed.Stock + rng.Next(-60, 80));

                for (int d = 1; d <= daysInMonth; d++)
                {
                    DateTime date = new DateTime(year, month, d);
                    bool isSunday = date.DayOfWeek == DayOfWeek.Sunday;
                    bool isFuture = d > maxActiveDay;

                    int? pct = null;
                    if (!isFuture && !isSunday)
                    {
                        if (d <= seed.Pcts.Length && seed.Pcts[d - 1].HasValue)
                        {
                            pct = seed.Pcts[d - 1];
                        }
                        else
                        {
                            int roll = rng.Next(100);
                            if (roll < 10 && (m == 2 || m == 8 || m == 13))
                                pct = rng.Next(82, 87);
                            else if (roll < 26)
                                pct = rng.Next(93, 98);
                            else
                                pct = rng.Next(100, 104);
                        }
                    }

                    int planQty = pct.HasValue ? avgDayPlan : 0;
                    int actualQty = pct.HasValue ? (int)Math.Round(planQty * pct.Value / 100.0) : 0;

                    if (seed.Code == "K90" && d == 5 && !isFuture && !isSunday)
                    {
                        planQty = 1650;
                        actualQty = 1676;
                        pct = 102;
                    }

                    int openingStock = runningStock;
                    int lineInput = actualQty;
                    int mesOutput = 0;
                    int closingStock = openingStock;
                    string staff = string.Empty;

                    if (!isFuture)
                    {
                        if (!isSunday && pct.HasValue)
                        {
                            staff = staffNames[(m + d) % staffNames.Length];

                            if (seed.Code == "K90" && d == 5)
                            {
                                openingStock = 137;
                                lineInput = 1676;
                                mesOutput = 1753;
                                closingStock = 60;
                                staff = "Nguyễn Văn A (Kho)";
                            }
                            else if (d == maxActiveDay)
                            {
                                closingStock = seed.Stock;
                                mesOutput = Math.Max(0, openingStock + lineInput - closingStock);
                                if (openingStock + lineInput < closingStock)
                                {
                                    openingStock = Math.Max(0, closingStock - lineInput + 40);
                                    mesOutput = openingStock + lineInput - closingStock;
                                }
                            }
                            else
                            {
                                int drift = rng.Next(-45, 50);
                                mesOutput = Math.Max(0, lineInput + drift);
                                closingStock = Math.Max(25, openingStock + lineInput - mesOutput);
                                mesOutput = openingStock + lineInput - closingStock;
                            }
                        }
                        runningStock = closingStock;
                    }

                    if (pct.HasValue)
                    {
                        sumPlan += planQty;
                        sumActual += actualQty;
                        if (pct.Value < 90) hasSlow = true;
                    }

                    row.Days.Add(new DayProductionCell
                    {
                        GroupName = seed.Group,
                        ModelCode = seed.Code,
                        CycleTimeSeconds = seed.Ct,
                        Date = date,
                        Day = d,
                        IsSunday = isSunday,
                        IsFutureDay = isFuture,
                        HasData = pct.HasValue,
                        Percent = pct ?? 0,
                        PlanQty = planQty,
                        ActualQty = actualQty,
                        MinStock = seed.Min,
                        MaxStock = seed.Max,
                        OpeningStock = openingStock,
                        LineInputQty = lineInput,
                        MesOutputQty = mesOutput,
                        ClosingStock = closingStock,
                        ExportStaff = staff
                    });
                }

                row.CurrentStock = isCurrentMonth ? seed.Stock : runningStock;
                row.TotalPlanMonth = isCurrentMonth ? seed.PlanTot : (int)sumPlan;
                row.TotalActualMonth = isCurrentMonth ? seed.ActTot : (int)sumActual;
                row.CumulativePercent = isCurrentMonth
                    ? seed.Cum
                    : (sumPlan > 0 ? Math.Round(sumActual * 100.0 / sumPlan, 1) : 0.0);
                row.HasSlowDay = hasSlow || row.CumulativePercent < 90.0;
                row.HasStockWarning = (row.CurrentStock < row.MinStock) || (row.CurrentStock > row.MaxStock);

                rows.Add(row);
            }

            return rows;
        }

        /// <summary>
        /// Tạo gói dữ liệu chi tiết ngày khi click từ lưới Ma trận (kèm sổ kho tháng).
        /// </summary>
        public static DashboardDayDetailArgs getDayDetailArgs(ModelProductionRow model, DayProductionCell data)
        {
            if (model == null || data == null)
                return getDefaultDayDetailArgs();

            List<MonthlyStockLedgerItem> ledger = getMonthlyStockLedger(model.ModelCode, data.Date.Year, data.Date.Month, model);

            return new DashboardDayDetailArgs
            {
                ModelCode = data.ModelCode,
                GroupName = data.GroupName,
                CycleTimeSeconds = data.CycleTimeSeconds,
                SelectedDate = data.Date,
                TargetPercent = data.Percent,
                PlanQty = data.PlanQty,
                ActualQty = data.ActualQty,
                HasData = data.HasData,
                MinStock = data.MinStock,
                MaxStock = data.MaxStock,
                OpeningStock = data.OpeningStock,
                LineInputQty = data.LineInputQty,
                MesOutputQty = data.MesOutputQty,
                ClosingStock = data.ClosingStock,
                ExportStaff = data.ExportStaff,
                MonthlyLedger = ledger
            };
        }

        /// <summary>
        /// Dữ liệu chi tiết mặc định khi mở trực tiếp frmDemoDashboardDetail không truyền tham số.
        /// </summary>
        public static DashboardDayDetailArgs getDefaultDayDetailArgs()
        {
            DateTime today = DateTime.Today;
            DateTime defaultDate = new DateTime(today.Year, today.Month, Math.Min(5, today.Day));
            return new DashboardDayDetailArgs
            {
                ModelCode = "K90",
                GroupName = "Muffler Cup",
                CycleTimeSeconds = 32,
                SelectedDate = defaultDate,
                TargetPercent = 102,
                PlanQty = 1650,
                ActualQty = 1676,
                HasData = true,
                MinStock = 300,
                MaxStock = 900,
                OpeningStock = 137,
                LineInputQty = 1676,
                MesOutputQty = 1753,
                ClosingStock = 60,
                ExportStaff = "Nguyễn Văn A (Kho)",
                MonthlyLedger = getMonthlyStockLedger("K90", defaultDate.Year, defaultDate.Month)
            };
        }

        /// <summary>
        /// Lấy Sổ kho tháng (Nhập - Xuất - Tồn từng ngày) cho một Model.
        /// TODO: Thay bằng câu lệnh SELECT bảng sổ kho từ DB khi tích hợp thật.
        /// </summary>
        public static List<MonthlyStockLedgerItem> getMonthlyStockLedger(
            string modelCode,
            int year,
            int month,
            ModelProductionRow cachedModel = null)
        {
            ModelProductionRow target = cachedModel;
            if (target == null)
            {
                List<ModelProductionRow> matrix = getMonthlyProductionMatrix(year, month);
                target = matrix.FirstOrDefault(x => string.Equals(x.ModelCode, modelCode, StringComparison.OrdinalIgnoreCase));
            }

            if (target == null || target.Days == null)
                return new List<MonthlyStockLedgerItem>();

            return target.Days
                .Where(d => !d.IsFutureDay)
                .Select(d => new MonthlyStockLedgerItem
                {
                    Date = d.Date,
                    IsSunday = d.IsSunday,
                    HasProduction = d.HasData,
                    OpeningStock = d.OpeningStock,
                    LineInputQty = d.LineInputQty,
                    MesOutputQty = d.MesOutputQty,
                    ClosingStock = d.ClosingStock,
                    ExportStaff = d.ExportStaff
                })
                .ToList();
        }

        /// <summary>
        /// Lấy danh sách các dây chuyền (Line) tham gia sản xuất cho Model trong ngày (tách theo Ca HC và Ca S4).
        /// TODO: Thay bằng câu lệnh SELECT từ orders_order / counter_info / ng_report theo Model + Ngày.
        /// </summary>
        public static List<LineShiftRecord> getLineShiftDetails(
            string modelCode,
            DateTime selectedDate,
            int targetPercent,
            int totalPlanQty,
            int totalActualQty,
            bool hasData)
        {
            var result = new List<LineShiftRecord>();
            if (!hasData) return result;

            // Dữ liệu khớp mẫu đối chiếu cho K90 ngày 05
            if (string.Equals(modelCode, "K90", StringComparison.OrdinalIgnoreCase) && selectedDate.Day == 5)
            {
                result.Add(new LineShiftRecord
                {
                    ShortCode = "L02",
                    LineName = "LINE 02",
                    DayPlan = 440,
                    DayOk = 447,
                    DayNg = 2,
                    NightPlan = 360,
                    NightOk = 365,
                    NightNg = 2,
                    IsNgFinalized = true
                });
                result.Add(new LineShiftRecord
                {
                    ShortCode = "L04",
                    LineName = "LINE 04",
                    DayPlan = 470,
                    DayOk = 478,
                    DayNg = 5,
                    NightPlan = 380,
                    NightOk = 386,
                    NightNg = 3,
                    IsNgFinalized = true
                });
                return result;
            }

            int seed = Math.Abs((modelCode ?? "").GetHashCode()) ^ (selectedDate.Day * 397) ^ (selectedDate.Month * 31);
            Random rng = new Random(seed);

            int lineCount = (Math.Abs((modelCode ?? "").GetHashCode()) % 5 == 0) ? 3 : 2;
            int totalPlan = totalPlanQty > 0 ? totalPlanQty : 1650;
            int totalOk = totalActualQty > 0
                ? totalActualQty
                : (int)Math.Round(totalPlan * (targetPercent > 0 ? targetPercent / 100.0 : 1.0));

            var usedNums = new HashSet<int>();
            int remPlan = totalPlan;
            int remOk = totalOk;

            for (int i = 0; i < lineCount; i++)
            {
                int lineNo;
                do
                {
                    lineNo = rng.Next(1, 11);
                } while (usedNums.Contains(lineNo));
                usedNums.Add(lineNo);

                int linePlan;
                int lineOk;
                if (i == lineCount - 1)
                {
                    linePlan = remPlan;
                    lineOk = remOk;
                }
                else
                {
                    int avgP = remPlan / (lineCount - i);
                    linePlan = ((avgP + rng.Next(-40, 45)) / 10) * 10;
                    linePlan = Math.Max(200, Math.Min(remPlan - 200, linePlan));
                    remPlan -= linePlan;

                    double share = totalPlan > 0 ? (double)linePlan / totalPlan : (1.0 / lineCount);
                    lineOk = (int)Math.Round(totalOk * share);
                    lineOk = Math.Max(0, Math.Min(remOk, lineOk));
                    remOk -= lineOk;
                }

                int lineNg = Math.Max(3, (int)Math.Round(linePlan * (0.005 + rng.NextDouble() * 0.006)));

                int dayPlan = ((int)Math.Round(linePlan * 0.55) / 10) * 10;
                int nightPlan = linePlan - dayPlan;

                int dayOk = (int)Math.Round(lineOk * 0.55);
                int nightOk = lineOk - dayOk;

                int dayNg = (int)Math.Round(lineNg * 0.58);
                int nightNg = Math.Max(1, lineNg - dayNg);

                result.Add(new LineShiftRecord
                {
                    ShortCode = "L" + lineNo.ToString("00"),
                    LineName = "LINE " + lineNo.ToString("00"),
                    DayPlan = dayPlan,
                    DayOk = dayOk,
                    DayNg = dayNg,
                    NightPlan = nightPlan,
                    NightOk = nightOk,
                    NightNg = nightNg,
                    IsNgFinalized = true
                });
            }

            result.Sort((a, b) => string.Compare(a.ShortCode, b.ShortCode, StringComparison.Ordinal));
            return result;
        }
    }
}
