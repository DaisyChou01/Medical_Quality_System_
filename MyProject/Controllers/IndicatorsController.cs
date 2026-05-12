using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;
using System.Security.AccessControl;

namespace MyProject.Controllers
{
    //[Permission(ExcludeRole = "general")]
    public class IndicatorsController(MyProjectContext context) : Controller

    {
        private readonly MyProjectContext _context = context;
        public IActionResult Index()
        {
            return View();
        }

        [Permission(Role = "memberql,manager,Admin")]
        public IActionResult OPD(string startdate, string enddate)
        {

            var YearMonthList = _context.TimeTables
                                .Select(t => t.YearMonth)
                                .Distinct()
                                .OrderBy(t => t)
                                .ToList();
            ViewBag.YearMonthOptions = YearMonthList;

            if (string.IsNullOrEmpty(startdate)) startdate = YearMonthList.FirstOrDefault();
            if (string.IsNullOrEmpty(enddate)) enddate = YearMonthList.LastOrDefault();

            var data = (from raw in _context.ViewOpdDoctorMonthlies
                        where string.Compare(raw.YearMonth, startdate) >= 0 &&
                              string.Compare(raw.YearMonth, enddate) <= 0
                        group raw by raw.YearMonth into g
                        select new OPDSummary
                        {
                            YearMonth = g.Key,
                            TotalVisits = g.Sum(x => (int)x.TotalVisits),
                            FirstVisits = g.Sum(x => (int)x.FirstVisits),
                            FirstVisitRate = g.Sum(x => (int)x.TotalVisits) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.FirstVisits) / g.Sum(x => (int)x.TotalVisits) * 100, 1)
                        })
                         .OrderBy(x => x.YearMonth)
                         .ToList();
            int rangeTotal = data.Sum(x => x.TotalVisits);
            int rangeFirst = data.Sum(x => x.FirstVisits);
            double rangeFirstVisitRate = rangeTotal == 0 ? 0 : Math.Round((double)rangeFirst / rangeTotal * 100, 1);
            ViewBag.CurrentTotal = rangeTotal;
            ViewBag.CurrentFirst = rangeFirst;
            ViewBag.CurrentTotalRate = rangeFirstVisitRate;
            ViewBag.SelectedStart = startdate;
            ViewBag.SelectedEnd = enddate;

            return View(data);
        }

        [HttpPost]
        public IActionResult GetDeptData(string yearmonth)
        {
            var deptList = _context.DeptTables.ToList();
            var deptData = from raw in _context.ViewOpdDoctorMonthlies
                           where raw.YearMonth == yearmonth
                           join d in _context.DeptTables on raw.DeptId equals d.DeptId
                           join p in _context.DeptTables on d.ParentId equals p.DeptId into parentGroup
                           from parent in parentGroup.DefaultIfEmpty() //找不到ParentId給空的預設值才不會被丟掉
                           let finalDeptName = parent != null ? parent.DeptName : d.DeptName
                           group raw by finalDeptName into g
                           orderby g.Sum(x => x.TotalVisits) descending
                           select new
                           {
                               DeptName = g.Key,
                               TotalVisits = g.Sum(x => (int)x.TotalVisits),
                               FirstVisits = g.Sum(x => (int)x.FirstVisits),
                               FirstVisitRate = g.Sum(x => (int)x.TotalVisits) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.FirstVisits) / g.Sum(x => (int)x.TotalVisits) * 100, 1)
                           };
            var result = deptData.ToList();

            var xAry = result.Select(g => g.DeptName).ToArray();
            var yAryTotal = result.Select(g => g.TotalVisits).ToArray();
            var yAryFirst = result.Select(g => g.FirstVisits).ToArray();
            var yAryRate = result.Select(g => g.FirstVisitRate).ToArray();


            return Json(new { xAry, yAryTotal, yAryFirst, yAryRate });
        }

        [Permission(Role = "memberad,manager,Admin")]
        public IActionResult INPT(string startdate, string enddate)
        {
            var YearMonthList = _context.Yms
                               .Select(t => t.Yearmonth)
                               .OrderBy(t => t)
                               .ToList();
            ViewBag.YearMonthOptions = YearMonthList;
            if (string.IsNullOrEmpty(startdate)) startdate = YearMonthList.FirstOrDefault();
            if (string.IsNullOrEmpty(enddate)) enddate = YearMonthList.LastOrDefault();

            var data = (from raw in _context.Inpts
                        where string.Compare(raw.YearMonth, startdate) >= 0 &&
                              string.Compare(raw.YearMonth, enddate) <= 0
                        group raw by raw.YearMonth into g
                        select new INPTSummary
                        {
                            YearMonth = g.Key,
                            TotalInVisits = g.Sum(x => (int)x.Visits),
                            TotalBedDays = g.Sum(x => (int)x.BedDays),
                            OccRate = Math.Round(g.Average(x => (double)x.OccRate) * 100, 1),
                            ALOS = g.Sum(x => (int)x.BedDays) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.BedDays) / g.Sum(x => (int)x.Visits), 1)
                        })
                         .OrderBy(x => x.YearMonth)
                         .ToList();
            ViewBag.CurrentInTotal = data.Sum(x => x.TotalInVisits);
            ViewBag.CurrentBedDays = data.Sum(x => x.TotalBedDays);
            ViewBag.CurrentOccRate = data.Count > 0 ? Math.Round(data.Average(x => x.OccRate), 1) : 0;
            ViewBag.CurrentALOS = data.Sum(x => x.TotalInVisits) == 0 ? 0 : Math.Round((double)data.Sum(x => x.TotalBedDays) / data.Sum(x => x.TotalInVisits), 1);
            ViewBag.SelectedStart = startdate;
            ViewBag.SelectedEnd = enddate;
            return View(data);
        }

        [HttpPost]
        public IActionResult GetInDeptData(string yearmonth)
        {
            var deptData = (from raw in _context.Inpts
                            where raw.YearMonth == yearmonth
                            group raw by raw.Department into g
                            orderby g.Sum(x => x.Visits) descending
                            select new
                            {
                                DeptName = g.Key,
                                TotalInVisits = g.Sum(x => (int)x.Visits),
                                TotalBedDays = g.Sum(x => (int)x.BedDays),
                                OccRate = Math.Round(g.Average(x => (double)x.OccRate) * 100, 1),
                                ALOS = g.Sum(x => (int)x.Visits) == 0 ? 0 : Math.Round((double)g.Sum(x => (int)x.BedDays) / g.Sum(x => (int)x.Visits), 1)
                            }).ToList();
            var xAry = deptData.Select(g => g.DeptName).ToArray();
            var yAryInVisits = deptData.Select(g => g.TotalInVisits).ToArray();
            var yAryBedDays = deptData.Select(g => g.TotalBedDays).ToArray();
            var yAryOccRate = deptData.Select(g => g.OccRate).ToArray();
            var yAryALOS = deptData.Select(g => g.ALOS).ToArray();

            return Json(new { xAry, yAryInVisits, yAryBedDays, yAryOccRate, yAryALOS });
        }


        [Permission(Role = "memberer,manager,Admin")]
        public IActionResult ER(string startdate, string enddate)
        {
            var YearMonthList = _context.Yms
                               .Select(t => t.Yearmonth)
                               .OrderBy(t => t)
                               .ToList();
            ViewBag.YearMonthOptions = YearMonthList;
            if (string.IsNullOrEmpty(startdate)) startdate = YearMonthList.FirstOrDefault();
            if (string.IsNullOrEmpty(enddate)) enddate = YearMonthList.LastOrDefault();

            var data = (from raw in _context.Ers
                        where string.Compare(raw.YearMonth, startdate) >= 0 &&
                              string.Compare(raw.YearMonth, enddate) <= 0
                        group raw by raw.YearMonth into g
                        select new ERSummary
                        {
                            YearMonth = g.Key,
                            TotalERVisits = g.Sum(x=>x.TriageVisits),
                            TotalBordings = g.Sum(x => (int)x.BoardingVisits),
                            TotalAdmitted = g.Sum(x => (int)x.AdmittedVisits),
                            AdmissionRate = g.Sum(x => (int)x.TriageVisits) == 0 ? 0 : Math.Round(((double)g.Sum(x => (int)x.AdmittedVisits) / g.Sum(x => (int)x.TriageVisits)) * 100, 1)
                        })
                          .OrderBy(x => x.YearMonth)
                          .ToList();
            ViewBag.CurrentERTotal = data.Sum(x => x.TotalERVisits);
            ViewBag.CurrentBordings = data.Sum(x => x.TotalBordings);
            ViewBag.CurrentAdmissionRate = data.Sum(x => x.TotalERVisits) == 0 ? 0 : Math.Round(((double)data.Sum(x => x.TotalAdmitted) / data.Sum(x => x.TotalERVisits))*100, 1);
            ViewBag.SelectedStart = startdate;
            ViewBag.SelectedEnd = enddate;
            return View(data);
        }

        [HttpPost]
        public IActionResult GetERTriageData(string yearmonth)
        {
            var triageData = (from raw in _context.Ers
                              where raw.YearMonth == yearmonth
                              group raw by raw.Triage into g
                               select new
                            {
                                Triage = g.Key,
                                TotalERVisits = g.Sum(x => (int)x.TriageVisits),
                                TotalBordings = g.Sum(x => (int)x.BoardingVisits),
                                TotalAdmitted = g.Sum(x => (int)x.AdmittedVisits),
                                AdmissionRate = g.Sum(x => (int)x.TriageVisits) == 0 ? 0 : Math.Round(((double)g.Sum(x => (int)x.AdmittedVisits) / g.Sum(x => (int)x.TriageVisits)) * 100, 1)
                            }).ToList();
            var xAry = triageData.Select(g => g.Triage).ToArray();
            var yAryERVisits = triageData.Select(g => g.TotalERVisits).ToArray();
            var yAryBordings = triageData.Select(g => g.TotalBordings).ToArray();
            var yAryAdmissionRate = triageData.Select(g => g.AdmissionRate).ToArray();

            return Json(new { xAry, yAryERVisits, yAryBordings, yAryAdmissionRate });
        }

    }
}
