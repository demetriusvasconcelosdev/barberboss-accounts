public static class WeeklyRevenue
{
    public static string Export(DateOnly from, IEnumerable<Payment> payments)
    {
        var days = Enumerable.Range(0,7).Select(offset => from.AddDays(offset));
        var rows = days.Select(day => new { day, total = payments.Where(v => v.Date == day).Sum(v => v.Amount) }).ToList();
        var csv = "day,total\n" + string.Join("\n", rows.Select(r => FormattableString.Invariant($"{r.day:yyyy-MM-dd},{r.total}")));
        return csv + FormattableString.Invariant($"\nWeek,{rows.Sum(r => r.total)}\n");
    }
}
