using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyProject.Controllers
{
    [Permission(ExcludeRole = "general")]
    public class CombineController(MyProjectContext context) : Controller
    {
        private readonly MyProjectContext _context = context;

        [Permission(Role = "memberql,manager,Admin")]
        public IActionResult Index()
        {
            return View();
        }

        [Permission(Role = "memberad,manager,Admin")]
        public IActionResult Inpt()
        {
            return View();
        }

        [Permission(Role = "manager,Admin")]
        public IActionResult Multi(string startdate, string enddate, string? deptname = "全部")
        {

            var YMList = _context.Yms
                        .Select(t => t.Yearmonth)
                        .OrderBy(y => y)
                        .ToList();
            ViewBag.YMOptions = YMList;
            if (string.IsNullOrEmpty(startdate)) startdate = YMList.FirstOrDefault();
            if (string.IsNullOrEmpty(enddate)) enddate = YMList.LastOrDefault();

            var DeptList = _context.DeptTables
                           .Where(d => d.DeptLevel == 1)
                           .Select(d => d.DeptName)
                           .ToList();
            DeptList.Insert(0, "全部");
            ViewBag.DeptOptions = DeptList;


            var opdRaw = from raw in _context.ViewOpdDoctorMonthlies
                         where string.Compare(raw.YearMonth, startdate) >= 0 &&
                              string.Compare(raw.YearMonth, enddate) <= 0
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
                               .OrderBy(x => x.YM)
                               .ToList();

            int rangeTotal = opdData.Sum(x => x.TotalVisits);
            int rangeFirst = opdData.Sum(x => x.FirstVisits);
            double rangeFirstVisitRate = rangeTotal == 0 ? 0 : Math.Round((double)rangeFirst / rangeTotal * 100, 1);
            //ViewBag.RangeTotal = rangeTotal;
            //ViewBag.RangeFirst = rangeFirst;
            //ViewBag.RangeFirstRate = rangeFirstVisitRate;


            var inptRaw = from raw in _context.Inpts
                          where string.Compare(raw.YearMonth, startdate) >= 0 &&
                                string.Compare(raw.YearMonth, enddate) <= 0
                          select raw;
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
                                  .OrderBy(x => x.YM)
                                  .ToList();

            int rangeInVisits = inptData.Sum(x => x.TotalInVisits);
            int rangeBeddays = inptData.Sum(x => x.TotalBeddays);
            double rangeAlos = rangeInVisits == 0 ? 0 : Math.Round((double)rangeBeddays / rangeInVisits, 1);
            double rangeOccRate = inptData.Count > 0 ? Math.Round(inptData.Average(x => x.OccRate), 1) : 0;
            //ViewBag.RangeInVisits = rangeInVisits;
            //ViewBag.RangeBedDays = rangeBeddays;
            //ViewBag.RangeAlos = rangeAlos;
            //ViewBag.RangeOccRate = rangeOccRate;

            var erRaw = from raw in _context.Ers
                        where string.Compare(raw.YearMonth, startdate) >= 0 &&
                              string.Compare(raw.YearMonth, enddate) <= 0
                        select raw;
            var erData = erRaw.GroupBy(x => x.YearMonth)
                             .Select(g => new
                             {
                                 YM = g.Key,
                                 RangeERVisits = g.Sum(x => (int)x.TriageVisits),
                                 RangeBordings = g.Sum(x => (int)x.BoardingVisits),
                                 RangeAdmissions = g.Sum(x => (int)x.AdmittedVisits),
                                 RangeAdmissionRate = g.Sum(x => (int)x.TriageVisits) == 0 ? 0 : Math.Round(((double)g.Sum(x => (int)x.AdmittedVisits) / g.Sum(x => (int)x.TriageVisits)) * 100, 1)
                             })
                             .OrderBy(x => x.YM)
                             .ToList();
            int rangeERVisits = erData.Sum(x => x.RangeERVisits);
            int rangeBordings = erData.Sum(x => x.RangeBordings);
            int rangeAdmissions = erData.Sum(x => x.RangeAdmissions);
            double rangeAdmissionRate = rangeERVisits == 0 ? 0 : Math.Round((double)rangeAdmissions / rangeERVisits * 100, 1);

            var viewModel = new MultiDashboardViewModel
            {
                SelectedStart = startdate,
                SelectedEnd = enddate,
                SelectedDept = deptname,

                RangeTotal = rangeTotal,
                RangeFirst = rangeFirst,
                RangeFirstRate = rangeFirstVisitRate,

                RangeInVisits = rangeInVisits,
                RangeBedDays = rangeBeddays,
                RangeAlos = rangeAlos,
                RangeOccRate = rangeOccRate,

                RangeERVisits = rangeERVisits,
                RangeBordings = rangeBordings,
                RangeAdmissionRate = rangeAdmissionRate,

                //將LINQ的匿名物件轉型
                OpdTrend = opdData.Select(x => new OpdTrendItem
                {
                    YM = x.YM,
                    TotalVisits = x.TotalVisits,
                    FirstVisits = x.FirstVisits,
                    FirstVisitRate = x.FirstVisitRate
                }).ToList(),

                InptTrend = inptData.Select(x => new InptTrendItem
                {
                    YM = x.YM,
                    TotalInVisits = x.TotalInVisits,
                    TotalBeddays = x.TotalBeddays,
                    ALOS = x.ALOS,
                    OccRate = x.OccRate
                }).ToList(),

                ERTrend = erData.Select(x => new ERTrendItem
                {
                    YM = x.YM,
                    TotalERVisits = x.RangeERVisits,
                    TotalBordings = x.RangeBordings,
                    AdmissionRate = x.RangeAdmissionRate
                }).ToList()
            };


            ViewBag.SelectedStart = startdate;
            ViewBag.SelectedEnd = enddate;
            ViewBag.SelectedDept = deptname;

            return View(viewModel);

        }
    }
}
