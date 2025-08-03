namespace Admin_Panal.Model
{
    public class PeriodReportViewModel
    {
        public string PeriodName { get; set; } = "";
        public int? TotalRevenue { get; set; }
        public int? TotalExpenses { get; set; }
        public int? TotalSalaries { get; set; }
        public int? NetProfit => TotalRevenue - TotalExpenses - TotalSalaries;
    }
}
