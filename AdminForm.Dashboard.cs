﻿namespace KioskSystem;

// Dashboard page: all numbers come from non-cancelled orders stored in MongoDB.
public partial class AdminForm {
    const int LowStock = 10;

    static (double[] income, double[] orders) Series(IEnumerable<Order> os, int n, Func<Order, int> idx) {
        var inc = new double[n]; var cnt = new double[n];
        foreach (var o in os) { int i = idx(o); if (i >= 0 && i < n) { inc[i] += (double)o.Total; cnt[i]++; } }
        return (inc, cnt);
    }

    void LoadDash() {
        var today = DateTime.Today; var ws = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); var ms = new DateTime(today.Year, today.Month, 1);
        var first = ms.AddMonths(-5); var six = Db.Between(first, ms.AddMonths(1));
        List<Order> In(DateTime a, DateTime b) => six.Where(o => o.Time >= a && o.Time < b).ToList();
        var td = In(today, today.AddDays(1)); var wk = In(ws, ws.AddDays(7)); var mo = In(ms, ms.AddMonths(1));

        lblTodayIncome.Text = $"₱{td.Sum(o => o.Total):N2}"; lblTodaySales.Text = td.Count.ToString();
        lblWeekIncome.Text = $"₱{wk.Sum(o => o.Total):N2}"; lblWeekSales.Text = wk.Count.ToString();
        lblMonthIncome.Text = $"₱{mo.Sum(o => o.Total):N2}"; lblMonthSales.Text = mo.Count.ToString();
        lblLowStock.Text = Db.LowStockCount(LowStock).ToString();

        var h = Series(td, 24, o => o.Time.Hour);
        chartDaily.Title = $"Today – {td.Count} orders, ₱{td.Sum(o => o.Total):N0}";
        chartDaily.SetData(Enumerable.Range(0, 24).Select(i => i.ToString()).ToArray(), h.income, h.orders);

        var w = Series(wk, 7, o => (o.Time.Date - ws).Days);
        chartWeekly.Title = $"This week – {wk.Count} orders, ₱{wk.Sum(o => o.Total):N0}";
        chartWeekly.SetData(Enumerable.Range(0, 7).Select(i => ws.AddDays(i).ToString("ddd d")).ToArray(), w.income, w.orders);

        var sm = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1); var sel = Db.Between(sm, sm.AddMonths(1)); int days = DateTime.DaysInMonth(sm.Year, sm.Month);
        var m = Series(sel, days, o => o.Time.Day - 1);
        chartMonthly.Title = $"{sm:MMMM yyyy} – {sel.Count} orders, ₱{sel.Sum(o => o.Total):N0}";
        chartMonthly.SetData(Enumerable.Range(1, days).Select(i => i.ToString()).ToArray(), m.income, m.orders);

        var p = Series(six, 6, o => (o.Time.Year - first.Year) * 12 + o.Time.Month - first.Month);
        chartPerf.Title = "Sales performance – last 6 months";
        chartPerf.SetData(Enumerable.Range(0, 6).Select(i => first.AddMonths(i).ToString("MMM yy")).ToArray(), p.income, p.orders);
        lblUpdated.Text = $"Updated {DateTime.Now:HH:mm:ss} (auto-refresh every 5s)";
    }

    private void dtpMonth_ValueChanged(object? sender, EventArgs e) => Run(LoadDash);
    private void btnRefreshDash_Click(object? sender, EventArgs e) => Run(RefreshAll);
    private void timerDash_Tick(object? sender, EventArgs e) { if (tabs.SelectedIndex == 0) Run(LoadDash); }
}
