using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MyProject.Models;
using Org.BouncyCastle.Crypto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyProject.Controllers
{
    [Permission(ExcludeRole = "general")]
    public class EventController(MyProjectContext context) : Controller
    {
        private readonly MyProjectContext _context = context;

        [Permission(Role = "Admin")]
        public IActionResult Index()
        {
            string YM = _context.Yms.Max(y => y.Yearmonth);
            string lastYM = (int.Parse(YM) - 100).ToString();

            var result = _context.Opds.ToList();

            int currentTotal = result.Count(o => o.OpdDate.Substring(0, 6) == YM);
            int lastYearTotal = result.Count(o => o.OpdDate.Substring(0, 6) == lastYM);
            double totalgrowthRate = lastYearTotal > 0 ?
                             (int)Math.Round(((double)(currentTotal - lastYearTotal) / lastYearTotal) * 100, 1) : 0;
            int currentFirst = result.Count(o => o.OpdDate.Substring(0, 6) == YM && o.IsFirstTime == "Y");
            int lastYearFirst = result.Count(o => o.OpdDate.Substring(0, 6) == lastYM && o.IsFirstTime == "Y");
            double firstgrowthRate = lastYearFirst > 0 ?
                                Math.Round(((double)(currentFirst - lastYearFirst) / lastYearFirst) * 100, 1) : 0;
            double firstVisitRate = currentTotal > 0 ? Math.Round((double)currentFirst / currentTotal * 100, 1) : 0;
            double lastYearFirstVisitRate = lastYearTotal > 0 ? Math.Round((double)lastYearFirst / lastYearTotal * 100, 1) : 0;
            double rategrowthRate = lastYearFirstVisitRate > 0 ?
                                Math.Round(((double)(firstVisitRate - lastYearFirstVisitRate) / lastYearFirstVisitRate) * 100, 1) : 0;

            //string newYM = _context.Yms.Max(y => y.Yearmonth);
            //string newLastYM = (int.Parse(newYM) - 100).ToString();
            
            var Inresult = _context.Inpts.ToList();
            int currentInTotal = Inresult.Where(i => i.YearMonth == YM).Sum(i => i.Visits);
            int lastYearInTotal = Inresult.Where(i => i.YearMonth == lastYM).Sum(i => i.Visits);
            double InTotalGrowthRate = lastYearInTotal > 0 ?
                             (int)Math.Round(((double)(currentInTotal - lastYearInTotal) / lastYearInTotal) * 100, 1) : 0;
            int currentBeddays = Inresult.Where(i => i.YearMonth == YM).Sum(i => i.BedDays);
            int lastYearBeddays = Inresult.Where(i => i.YearMonth == lastYM).Sum(i => i.BedDays);
            double BeddaysGrowthRate = lastYearBeddays > 0 ?
                                Math.Round(((double)(currentBeddays - lastYearBeddays) / lastYearBeddays) * 100, 1) : 0;   
            int currentAlos = lastYearInTotal > 0 ? (int)Math.Round((double)currentBeddays / currentInTotal, 1) : 0;
            int lastYearAlos = lastYearInTotal > 0 ? (int)Math.Round((double)lastYearBeddays / lastYearInTotal, 1) : 0;
            double AlosGrowthRate = lastYearAlos > 0 ?
                                Math.Round(((double)(currentAlos - lastYearAlos) / lastYearAlos) * 100, 1) : 0; 
            double currentOccrate = Math.Round(Inresult.Where(i => i.YearMonth == YM).Average(i => (double)i.OccRate) * 100, 1);
            double lastYearOccrate = Math.Round(Inresult.Where(i => i.YearMonth == lastYM).Average(i => (double)i.OccRate) * 100, 1);
            double OccrateGrowthRate = lastYearOccrate > 0 ?
                                Math.Round(((double)(currentOccrate - lastYearOccrate) / lastYearOccrate) * 100, 1) : 0;   
            
            var ERresult = _context.Ers.ToList();
            int currentERTotal = ERresult.Where(e => e.YearMonth == YM).Sum(e => e.TriageVisits);
            int lastYearERTotal = ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.TriageVisits);
            double ERTotalGrowthRate = lastYearERTotal > 0 ?
                             (int)Math.Round(((double)(currentERTotal - lastYearERTotal) / lastYearERTotal) * 100, 1) : 0;
            int currentBordings = ERresult.Where(e => e.YearMonth == YM).Sum(e => e.BoardingVisits);
            int lastYearBordings = ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.BoardingVisits);
            double BordingsGrowthRate = lastYearBordings > 0 ?
                                Math.Round(((double)(currentBordings - lastYearBordings) / lastYearBordings) * 100, 1) : 0;
            double currentAdmissionRate = lastYearERTotal > 0 ? Math.Round((double)(ERresult.Where(e => e.YearMonth == YM).Sum(e => e.AdmittedVisits)) / currentERTotal * 100, 1) : 0;
            double lastYearAdmissionRate = lastYearERTotal > 0 ? Math.Round((double)(ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.AdmittedVisits)) / lastYearERTotal * 100, 1) : 0;
            double AdmissionRateGrowthRate = lastYearAdmissionRate > 0 ?
                                Math.Round(((double)(currentAdmissionRate - lastYearAdmissionRate) / lastYearAdmissionRate) * 100, 1) : 0;

            if (totalgrowthRate < -10.0 ||
                firstgrowthRate < -10.0 ||
                rategrowthRate < -10.0  ||
                InTotalGrowthRate < -10.0 ||
                BeddaysGrowthRate <-10.0 ||
                AlosGrowthRate > 10.0 ||
                OccrateGrowthRate <-10.0 ||
                ERTotalGrowthRate < -10.0 ||
                BordingsGrowthRate > 10.0 ||
                AdmissionRateGrowthRate < -10.0)
            {
                SendMail(totalgrowthRate,firstgrowthRate,rategrowthRate, InTotalGrowthRate, BeddaysGrowthRate, AlosGrowthRate, OccrateGrowthRate, ERTotalGrowthRate, BordingsGrowthRate, AdmissionRateGrowthRate,YM);
            }

            ViewBag.CurrentTotal = currentTotal;
            ViewBag.CurrentFirst = currentFirst;
            ViewBag.CurrentRate = firstVisitRate;
            ViewBag.TotalGrowthRate = totalgrowthRate;
            ViewBag.FirstGrowthRate = firstgrowthRate;
            ViewBag.RateGrowthRate = rategrowthRate;
            ViewBag.CurrentInTotal = currentInTotal;
            ViewBag.CurrentBeddays = currentBeddays;
            ViewBag.CurrentAlos = currentAlos;
            ViewBag.CurrentOccrate = currentOccrate;
            ViewBag.InTotalGrowthRate = InTotalGrowthRate;
            ViewBag.BeddaysGrowthRate = BeddaysGrowthRate;
            ViewBag.AlosGrowthRate = AlosGrowthRate;
            ViewBag.OccrateGrowthRate = OccrateGrowthRate;
            ViewBag.CurrentERTotal = currentERTotal;
            ViewBag.CurrentBordings = currentBordings;
            ViewBag.CurrentAdmissionRate = currentAdmissionRate;
            ViewBag.ERTotalGrowthRate = ERTotalGrowthRate;
            ViewBag.BordingsGrowthRate = BordingsGrowthRate;
            ViewBag.AdmissionRateGrowthRate = AdmissionRateGrowthRate;
            ViewBag.YearMonth = YM;
            return View();
        }
        private async void SendMail(double totalgRate, double firstgRate,double rategRate,double intotalgRate, double beddaysgRate,double alosgRate,double occgRate,double ergRate, double bordingsgRate, double admissiongRate,string ym)
        {
            string tableHeaders = "";
            string tableData = "";

            if (totalgRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>門診人次成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{totalgRate}%</td>";
            }

            if (firstgRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>初診人次成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{firstgRate}%</td>";
            }

            if (rategRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>初診率成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{rategRate}%</td>";
            }
            if (intotalgRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>住院人次成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{intotalgRate}%</td>";
            }
            if (beddaysgRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>住院人日成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{beddaysgRate}%</td>";
            }
            if (alosgRate > 10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>一般病房平均住院日成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{alosgRate}%</td>";
            }
            if (occgRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>一般病房佔床率成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{occgRate}%</td>";
            }
            if (ergRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>急診人次成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{ergRate}%</td>";
            }
            if (bordingsgRate > 10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>急診暫留人次成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{bordingsgRate}%</td>";
            }
            if (admissiongRate < -10.0)
            {
                tableHeaders += "<th style='border: 1px solid black; background-color: #bdc2bb;font-size:1.25em;'>急診轉一般病房比率成長率</th>";
                tableData += $"<td style='border: 1px solid black; border-top: none;text-align: center;font-size:1.25em;'>{admissiongRate}%</td>";
            }

            //建立信件
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("展星醫院", "yuyumy2004@gmail.com"));
            email.To.Add(MailboxAddress.Parse("yuyumy2004@gmail.com"));
            email.Subject = "[展星醫院品管中心]品質指標異常通知";
            string myUrl = "https://localhost:7274/Event/EventResult";

            email.Body = new TextPart("html")
            {
                Text = $@"
                <h2> 您好: <br />本月{ym} 指標較去年同期<strong style='color: #b97687;'>變動超過 10%</strong>，如下表：</h2>
                <table>
                    <thead>
                        <tr>{tableHeaders}</tr>
                    </thead>
                    <tbody>
                        <tr>{tableData}</tr>
                    </tbody>
                </table>
                <p style='color: gray; font-size: 1em;'>此為系統自動發送，請勿直接回覆。請登入本院系統:「<a href='{myUrl}' style='color: #b97687; text-decoration: underline; font-weight: bold;'>醫療品質指標平台</a>」瀏覽詳細指標情形，謝謝！</p>"
            };

            // 連線 Gmail SMTP
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("yuyumy2004@gmail.com", "robf qmnx gxeu kndm"); // Gmail App 密碼
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            //return Content("Email 已發送！");
            //https://myaccount.google.com/apppasswords   設定應用程式密碼
        }

        [Permission(Role = "manager")]
        public IActionResult EventResult()
        {
            string YM = _context.Yms.Max(y => y.Yearmonth);
            string lastYM = (int.Parse(YM) - 100).ToString();

            var result = _context.Opds.ToList();

            int currentTotal = result.Count(o => o.OpdDate.Substring(0, 6) == YM);
            int lastYearTotal = result.Count(o => o.OpdDate.Substring(0, 6) == lastYM);
            double totalgrowthRate = lastYearTotal > 0 ?
                             (int)Math.Round(((double)(currentTotal - lastYearTotal) / lastYearTotal) * 100, 1) : 0;
            int currentFirst = result.Count(o => o.OpdDate.Substring(0, 6) == YM && o.IsFirstTime == "Y");
            int lastYearFirst = result.Count(o => o.OpdDate.Substring(0, 6) == lastYM && o.IsFirstTime == "Y");
            double firstgrowthRate = lastYearFirst > 0 ?
                                Math.Round(((double)(currentFirst - lastYearFirst) / lastYearFirst) * 100, 1) : 0;
            double firstVisitRate = currentTotal > 0 ? Math.Round((double)currentFirst / currentTotal * 100, 1) : 0;
            double lastYearFirstVisitRate = lastYearTotal > 0 ? Math.Round((double)lastYearFirst / lastYearTotal * 100, 1) : 0;
            double rategrowthRate = lastYearFirstVisitRate > 0 ?
                                Math.Round(((double)(firstVisitRate - lastYearFirstVisitRate) / lastYearFirstVisitRate) * 100, 1) : 0;

            //string newYM = _context.Yms.Max(y => y.Yearmonth);
            //string newLastYM = (int.Parse(newYM) - 100).ToString();

            var Inresult = _context.Inpts.ToList();
            int currentInTotal = Inresult.Where(i => i.YearMonth == YM).Sum(i => i.Visits);
            int lastYearInTotal = Inresult.Where(i => i.YearMonth == lastYM).Sum(i => i.Visits);
            double InTotalGrowthRate = lastYearInTotal > 0 ?
                             (int)Math.Round(((double)(currentInTotal - lastYearInTotal) / lastYearInTotal) * 100, 1) : 0;
            int currentBeddays = Inresult.Where(i => i.YearMonth == YM).Sum(i => i.BedDays);
            int lastYearBeddays = Inresult.Where(i => i.YearMonth == lastYM).Sum(i => i.BedDays);
            double BeddaysGrowthRate = lastYearBeddays > 0 ?
                                Math.Round(((double)(currentBeddays - lastYearBeddays) / lastYearBeddays) * 100, 1) : 0;
            int currentAlos = lastYearInTotal > 0 ? (int)Math.Round((double)currentBeddays / currentInTotal, 1) : 0;
            int lastYearAlos = lastYearInTotal > 0 ? (int)Math.Round((double)lastYearBeddays / lastYearInTotal, 1) : 0;
            double AlosGrowthRate = lastYearAlos > 0 ?
                                Math.Round(((double)(currentAlos - lastYearAlos) / lastYearAlos) * 100, 1) : 0;
            double currentOccrate = Math.Round(Inresult.Where(i => i.YearMonth == YM).Average(i => (double)i.OccRate) * 100, 1);
            double lastYearOccrate = Math.Round(Inresult.Where(i => i.YearMonth == lastYM).Average(i => (double)i.OccRate) * 100, 1);
            double OccrateGrowthRate = lastYearOccrate > 0 ?
                                Math.Round(((double)(currentOccrate - lastYearOccrate) / lastYearOccrate) * 100, 1) : 0;

            var ERresult = _context.Ers.ToList();
            int currentERTotal = ERresult.Where(e => e.YearMonth == YM).Sum(e => e.TriageVisits);
            int lastYearERTotal = ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.TriageVisits);
            double ERTotalGrowthRate = lastYearERTotal > 0 ?
                             (int)Math.Round(((double)(currentERTotal - lastYearERTotal) / lastYearERTotal) * 100, 1) : 0;
            int currentBordings = ERresult.Where(e => e.YearMonth == YM).Sum(e => e.BoardingVisits);
            int lastYearBordings = ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.BoardingVisits);
            double BordingsGrowthRate = lastYearBordings > 0 ?
                                Math.Round(((double)(currentBordings - lastYearBordings) / lastYearBordings) * 100, 1) : 0;
            double currentAdmissionRate = lastYearERTotal > 0 ? Math.Round((double)(ERresult.Where(e => e.YearMonth == YM).Sum(e => e.AdmittedVisits)) / currentERTotal * 100, 1) : 0;
            double lastYearAdmissionRate = lastYearERTotal > 0 ? Math.Round((double)(ERresult.Where(e => e.YearMonth == lastYM).Sum(e => e.AdmittedVisits)) / lastYearERTotal * 100, 1) : 0;
            double AdmissionRateGrowthRate = lastYearAdmissionRate > 0 ?
                                Math.Round(((double)(currentAdmissionRate - lastYearAdmissionRate) / lastYearAdmissionRate) * 100, 1) : 0;

            ViewBag.CurrentTotal = currentTotal;
            ViewBag.CurrentFirst = currentFirst;
            ViewBag.CurrentRate = firstVisitRate;
            ViewBag.TotalGrowthRate = totalgrowthRate;
            ViewBag.FirstGrowthRate = firstgrowthRate;
            ViewBag.RateGrowthRate = rategrowthRate;
            ViewBag.CurrentInTotal = currentInTotal;
            ViewBag.CurrentBeddays = currentBeddays;
            ViewBag.CurrentAlos = currentAlos;
            ViewBag.CurrentOccrate = currentOccrate;
            ViewBag.InTotalGrowthRate = InTotalGrowthRate;
            ViewBag.BeddaysGrowthRate = BeddaysGrowthRate;
            ViewBag.AlosGrowthRate = AlosGrowthRate;
            ViewBag.OccrateGrowthRate = OccrateGrowthRate;
            ViewBag.CurrentERTotal = currentERTotal;
            ViewBag.CurrentBordings = currentBordings;
            ViewBag.CurrentAdmissionRate = currentAdmissionRate;
            ViewBag.ERTotalGrowthRate = ERTotalGrowthRate;
            ViewBag.BordingsGrowthRate = BordingsGrowthRate;
            ViewBag.AdmissionRateGrowthRate = AdmissionRateGrowthRate;
            ViewBag.YearMonth = YM;
            return View();
        }
        public IActionResult OpdUpdateList()
        {
            List<Opd> newopdlList = GetUpdateFromCSV();
            foreach (var data in newopdlList)
            {
                _context.Add(data);
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

       

        List<Opd> GetUpdateFromCSV()
        {

            List<string> opdFileList =
                System.IO.File.ReadAllLines(
                    "C:\\Users\\Daisy Chou\\0.VS files\\MyProject\\OPDData\\opdupdate_data.csv",
                    System.Text.Encoding.UTF8).ToList();

            opdFileList.RemoveAt(0);

            List<Opd> opdUpdateList = new List<Opd>();

            foreach (string row in opdFileList)
            {
                string[] rowArray = row.Split(",");
                opdUpdateList.Add(new Opd()
                {
                    OpdDate = rowArray[0],
                    Chartno = int.Parse(rowArray[1]),
                    Name = rowArray[2],
                    Age = int.Parse(rowArray[3]),
                    Account = rowArray[4],
                    IsFirstTime = rowArray[5],
                    DeptId = int.Parse(rowArray[6]),
                    Opddept = rowArray[7],
                    OpdsubDept = rowArray[8],
                    OpddocName = rowArray[9]
                });
            }

            return opdUpdateList;
        }
    }


}
