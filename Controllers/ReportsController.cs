using Microsoft.AspNetCore.Mvc;
using Admin_Panal.Model;

namespace Admin_Panal.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ConfigContext _context;

        public ReportsController(ConfigContext context)
        {
            _context = context;
        }

        // التقرير العام، حسب نوع الفترة
        public IActionResult Summary(string type = "monthly") 
        {
            var year = DateTime.Now.Year;
            var salaries = _context.TbEmployee.Sum(e => e.Price);

            var report = new List<PeriodReportViewModel>();

            if (type == "monthly")
            {
                for (int month = 1; month <= 12; month++)
                {
                    var start = new DateTime(year, month, 1);
                    var end = start.AddMonths(1).AddDays(-1);

                    var revenue = _context.TbCustomers
                        .Where(c => c.StartDate >= start && c.StartDate <= end)
                        .Sum(c => (decimal?)c.Price) ?? 0;

                    var expenses = _context.TbExpenses
                        .Where(e => e.Date >= start && e.Date <= end)
                        .Sum(e => (decimal?)e.Amount) ?? 0;

                    report.Add(new PeriodReportViewModel
                    {
                        PeriodName = $"شهر {month}",
                        TotalRevenue = (int?) revenue,
                        TotalExpenses = (int?)expenses,
                        TotalSalaries = (int?)salaries
                    });
                }
            }
            else if (type == "quarterly")
            {
                var quarters = new List<(string Name, int StartMonth, int EndMonth)>
            {
                ("الربع الأول (يناير - مارس)", 1, 3),
                ("الربع الثاني (أبريل - يونيو)", 4, 6),
                ("الربع الثالث (يوليو - سبتمبر)", 7, 9),
                ("الربع الرابع (أكتوبر - ديسمبر)", 10, 12)
            };

                foreach (var q in quarters)
                {
                    var start = new DateTime(year, q.StartMonth, 1);
                    var end = new DateTime(year, q.EndMonth, DateTime.DaysInMonth(year, q.EndMonth));

                    var revenue = _context.TbCustomers
                        .Where(c => c.StartDate >= start && c.StartDate <= end)
                        .Sum(c => (decimal?)c.Price) ?? 0;

                    var expenses = _context.TbExpenses
                        .Where(e => e.Date >= start && e.Date <= end)
                        .Sum(e => (decimal?)e.Amount) ?? 0;

                    report.Add(new PeriodReportViewModel
                    {
                        PeriodName = q.Name,
                        TotalRevenue = (int?)revenue,
                        TotalExpenses = (int?)expenses,
                        TotalSalaries = (int?)salaries
                    });
                }
            }
            else if (type == "yearly")
            {
                var start = new DateTime(year, 1, 1);
                var end = new DateTime(year, 12, 31);

                var revenue = _context.TbCustomers
                    .Where(c => c.StartDate >= start && c.StartDate <= end)
                    .Sum(c => (decimal?)c.Price) ?? 0;

                var expenses = _context.TbExpenses
                    .Where(e => e.Date >= start && e.Date <= end)
                    .Sum(e => (decimal?)e.Amount) ?? 0;

                report.Add(new PeriodReportViewModel
                {
                    PeriodName = $"السنة {year}",
                    TotalRevenue = (int?)revenue,
                    TotalExpenses = (int?)expenses,
                    TotalSalaries = (int?)salaries
                });
            }

            return View(report);                    
        }
    }
}
