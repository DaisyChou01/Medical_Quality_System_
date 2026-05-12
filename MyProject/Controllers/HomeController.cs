using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using System.Linq;

namespace MyProject.Controllers
{
    public class HomeController(MyProjectContext context) : Controller
    {
        private readonly MyProjectContext _context = context;
        public IActionResult Index(string yearmonth)
        {        
            return View();
        }

        [Permission(Role = "manager")]
        public IActionResult OverallView(string yearmonth, string? deptname = "全部")
        {

            var YMList = _context.Yms
                        .Select(t => t.Yearmonth)
                        .OrderByDescending(t => t)
                        .ToList();
            ViewBag.YMOptions = YMList;

            var DeptList = _context.DeptTables
                           .Where(d=>d.DeptLevel == 1)
                           .Select(d => d.DeptName)
                           .ToList();
            DeptList.Insert(0, "全部");
            ViewBag.DeptOptions = DeptList;

            if (string.IsNullOrEmpty(yearmonth))
            {
                yearmonth = YMList.FirstOrDefault();
            }

            string lastYM = (int.Parse(yearmonth) - 100).ToString();

            var opdRaw = from raw in _context.ViewOpdDoctorMonthlies
                           where raw.YearMonth == yearmonth || raw.YearMonth == lastYM
                           join d in _context.DeptTables on raw.DeptId equals d.DeptId
                           join p in _context.DeptTables on d.ParentId equals p.DeptId into parentGroup
                           from parent in parentGroup.DefaultIfEmpty() //找不到ParentId給空的預設值才不會被丟掉
                           let finalDeptName = parent != null ? parent.DeptName : d.DeptName
                           select new { raw, finalDeptName };

            if (deptname != "全部")
            {
                opdRaw = opdRaw.Where(x => x.finalDeptName == deptname);
            }
            var opdData = opdRaw.GroupBy(x => x.raw.YearMonth)
                               .Select(g => new 
                               {
                               YM = g.Key,
                               TotalVisits = g.Sum(x => (int)x.raw.TotalVisits),
                               FirstVisits = g.Sum(x => (int)x.raw.FirstVisits),
                               FirstVisitRate = g.Sum(x => (int)x.raw.TotalVisits) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.raw.FirstVisits) / g.Sum(x => (int)x.raw.TotalVisits) * 100, 1)
                               })
                               .ToList();

            var opdCurrent = opdData.FirstOrDefault(x => x.YM == yearmonth);
            var opdlast = opdData.FirstOrDefault(x => x.YM == lastYM);

            int currentTotal = opdCurrent?.TotalVisits ?? 0;
            int lastYearTotal = opdlast?.TotalVisits ?? 0;

            int currentFirst = opdCurrent?.FirstVisits ?? 0;
            int lastYearFirst = opdlast?.FirstVisits ?? 0;

            double currentRate = opdCurrent?.FirstVisitRate ?? 0;
            double lastYearRate = opdlast?.FirstVisitRate ?? 0;

            double TotalgrowthRate = lastYearTotal > 0 ?
                                Math.Round(((double)(currentTotal - lastYearTotal) / lastYearTotal) * 100, 1) : 0;
            double FirstgrowthRate = lastYearFirst > 0 ?
                                Math.Round(((double)(currentFirst - lastYearFirst) / lastYearFirst) * 100, 1) : 0;
            double RategrowthRate = lastYearRate > 0 ?
                               Math.Round(((double)(currentRate - lastYearRate) / lastYearRate) * 100, 1) : 0;
            ViewBag.CurrentTotal = currentTotal;
            ViewBag.CurrentFirst = currentFirst;
            ViewBag.CurrentRate = currentRate;

            ViewBag.TotalGrowthRate = TotalgrowthRate;
            ViewBag.FirstGrowthRate = FirstgrowthRate;
            ViewBag.RateGrowthRate = RategrowthRate;

            var inptRaw = _context.Inpts
                           .Where(x => x.YearMonth == yearmonth || x.YearMonth == lastYM);
            if (deptname != "全部")
                        {
                            inptRaw = inptRaw.Where(x => x.Department == deptname);
                        }
            var inptData = inptRaw.GroupBy(x => x.YearMonth)
                                  .Select(g => new 
                                      {
                                      YM = g.Key,
                                      TotalInVisits = g.Sum(x => (int)x.Visits),
                                      TotalBeddays = g.Sum(x => (int)x.BedDays),
                                      ALOS = g.Sum(x => (int)x.BedDays) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.BedDays) / g.Sum(x => (int)x.Visits), 1),
                                      OccRate = Math.Round(g.Average(x => (double)x.OccRate) * 100, 1)
                                  })
                                  .ToList();
            
            var inptCurrent = inptData.FirstOrDefault(x => x.YM == yearmonth);
            var inptlast = inptData.FirstOrDefault(x => x.YM == lastYM);

            int currentInVisits = inptCurrent?.TotalInVisits ?? 0;
            int lastYearInVisits = inptlast?.TotalInVisits ?? 0;

            int currentBeddays = inptCurrent?.TotalBeddays ?? 0;
            int lastYearBeddays = inptlast?.TotalBeddays ?? 0;

            double currentAlos = inptCurrent?.ALOS ?? 0;
            double lastYearAlos = inptlast?.ALOS ?? 0;

            double currentOccRate = inptCurrent?.OccRate ?? 0;
            double lastYearOccRate = inptlast?.OccRate ?? 0;

            double InVisitsgrowthRate = lastYearInVisits > 0 ?
                                Math.Round(((double)(currentInVisits - lastYearInVisits) / lastYearInVisits) * 100, 1) : 0;
            double BeddaysgrowthRate = lastYearBeddays > 0 ?
                                Math.Round(((double)(currentBeddays - lastYearBeddays) / lastYearBeddays) * 100, 1) : 0;
            double AlosgrowthRate = lastYearAlos > 0 ?
                                Math.Round(((double)(currentAlos - lastYearAlos) / lastYearAlos) * 100, 1) : 0;
            double OccRategrowthRate = lastYearOccRate > 0 ?
                               Math.Round(((double)(currentOccRate - lastYearOccRate) / lastYearOccRate) * 100, 1) : 0;
            ViewBag.CurrentInVisits = currentInVisits;
            ViewBag.CurrentBeddays = currentBeddays;
            ViewBag.CurrentAlos = currentAlos;
            ViewBag.CurrentOccRate = currentOccRate;

            ViewBag.InVisitsGrowthRate = InVisitsgrowthRate;
            ViewBag.BeddaysGrowthRate = BeddaysgrowthRate;
            ViewBag.AlosGrowthRate = AlosgrowthRate;
            ViewBag.OccRateGrowthRate = OccRategrowthRate;

            //ER為全院資料，不分科
            var erRaw = _context.Ers
                           .Where(x => x.YearMonth == yearmonth || x.YearMonth == lastYM);
            var erData = erRaw.GroupBy(x => x.YearMonth)
                                  .Select(g => new
                                  {
                                      YM = g.Key,
                                      TotalERVisits = g.Sum(x => (int)x.TriageVisits),
                                      TotalBordings = g.Sum(x => (int)x.BoardingVisits),
                                      TotalAdmitted = g.Sum(x => (int)x.AdmittedVisits),
                                      AdmissionRate = g.Sum(x => (int)x.TriageVisits) == 0 ? 0 : Math.Round(((double)g.Sum(x => (int)x.AdmittedVisits) / g.Sum(x => (int)x.TriageVisits)) * 100, 1)
                                  })
                                  .ToList();

            var erCurrent = erData.FirstOrDefault(x => x.YM == yearmonth);
            var erlast = erData.FirstOrDefault(x => x.YM == lastYM);

            int currentERVisits = erCurrent?.TotalERVisits ?? 0;
            int lastYearERVisits = erlast?.TotalERVisits ?? 0;

            int currentBordings = erCurrent?.TotalBordings ?? 0;
            int lastYearBordings = erlast?.TotalBordings ?? 0;

            double currentAdmissionRate = erCurrent?.AdmissionRate ?? 0;
            double lastYearAdmissionRate = erlast?.AdmissionRate ?? 0;

            double ERVisitsgrowthRate = lastYearERVisits > 0 ?
                                Math.Round(((double)(currentERVisits - lastYearERVisits) / lastYearERVisits) * 100, 1) : 0;
            double BordingsgrowthRate = lastYearBordings > 0 ?
                                Math.Round(((double)(currentBordings - lastYearBordings) / lastYearBordings) * 100, 1) : 0;
            double AdmissionrategrowthRate = lastYearAdmissionRate > 0 ?
                               Math.Round(((double)(currentAdmissionRate - lastYearAdmissionRate) / lastYearAdmissionRate) * 100, 1) : 0;
            ViewBag.CurrentERVisits = currentERVisits;
            ViewBag.CurrentBordings = currentBordings;
            ViewBag.CurrentAdmissionRate = currentAdmissionRate;

            ViewBag.ERVisitsGrowthRate = ERVisitsgrowthRate;
            ViewBag.BordingsGrowthRate = BordingsgrowthRate;
            ViewBag.AdmussionRateGrowthRate = AdmissionrategrowthRate;

            ViewBag.SelectedYearMonth = yearmonth;
            ViewBag.SelectedDept = deptname;

            return View();
        }

    }
}
