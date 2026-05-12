using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.EntityFrameworkCore;
using MyProject.Controllers;
using MyProject.Models;
using System.Security.AccessControl;

namespace MyProject.Controllers
{
    [Permission(ExcludeRole = "general")]
    public class ProjectController(MyProjectContext context) : BaseController

    {
        private readonly MyProjectContext _context = context;
        public IActionResult Index()
        {
           
                Employee user = HttpContext.Session.Get<Employee>("user");
                if (user == null) return RedirectToAction("Login", "Account");

                int currentEmpId = user.Empid;
                string userRole = user.Role;

            var query = from raw in _context.Projects
                        join d in _context.Employees on raw.CreatorId equals d.Empid
                        select new Project
                        {
                            ProjectId = raw.ProjectId,
                            ProjectName = raw.ProjectName,
                            Status = raw.Status,
                            Progress = raw.Progress,
                            CreatorId = raw.CreatorId, 
                            CreatorName = d.Name,
                            CreateDate = raw.CreateDate,
                            DueDate = raw.DueDate,
                            Note = raw.Note
                        };

            if (userRole != "Admin" && userRole != "manager")
            {
                query = query.Where(p => p.CreatorId == currentEmpId ||
                                         _context.ProjectMembers.Any(m => m.ProjectId == p.ProjectId && m.TeamMid == currentEmpId));
            }

            var data = query
                       .OrderByDescending(p => p.CreateDate)
                       .ToList();
            return View(data);



        }


        //[HttpPost]
        public IActionResult ProjectDetail(int id)
        {

            var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
            var creator = _context.Employees.FirstOrDefault(e => e.Empid == project.CreatorId);
            var teamMembers = (from m in _context.ProjectMembers
                               join e in _context.Employees on m.TeamMid equals e.Empid
                               where m.ProjectId == id
                               select e)
                               .ToList();
            bool isOverdue = project.DueDate < DateOnly.FromDateTime(DateTime.Now);

            var model = new ProjectDetailViewModel
            {
                MainProject = project,
                CreatorName = creator.Name,
                TeamMembers = teamMembers,
                IsOverdue = isOverdue
            };

            return View(model);
        }

        // 找圖片
        public IActionResult ReadPhoto(int id)
        {
            var project = _context.Projects
                .FirstOrDefault(e => e.ProjectId == id);

            if (project == null)
                return NotFound();

            return File(project.Photo, "image/jpeg");
        }


        [HttpPost]
        public IActionResult Done(int projectId, string? note, string submitstatus, string donedate)
        {
            var project = _context.Projects.Find(projectId);
            if (submitstatus == "Done")
            {
                project.Status = "已完成";
                project.Progress = 100;
                project.LastUpdate = DateOnly.Parse(donedate);
                if (project.DueDate < project.LastUpdate)
                //{
                //    project.Note = note;
                //}
                {
                    project.Status = "逾期"; 
                    project.Note = note;
                }
                else
                {
                    project.Status = "已完成";
                    project.Note = null;
                }
            }
            _context.SaveChanges();

            var notice = new ProjectNotify
            {
                ReceiverId = project.CreatorId,
                Message = !string.IsNullOrEmpty(project.Note) ? $"您的專案【{project.ProjectName}】逾期完成，原因：{note}" : $"您的專案【{project.ProjectName}】已完成",
                //IsRead = true,
                ProjectId = project.ProjectId
            };
            _context.ProjectNotifies.Add(notice);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            var Deptlist = _context.Employees
                                   .Select(t => t.Dept)
                                   .Distinct()
                                   .ToList();
            ViewBag.DeptOptions = Deptlist;

            var Emps = _context.Employees
                       .ToList();
            ViewBag.Employees = Emps;

            return View();
        }

        [HttpPost]
        public IActionResult Create(ProjectDetailViewModel model, IFormFile file, string SelectedEmployeeIds, string submitstatus)
        {
            if (ModelState.IsValid)
            {
                Employee user = HttpContext.Session.Get<Employee>("user");
                model.MainProject.CreatorId = user.Empid;
                if (submitstatus == "Draft")
                {
                    model.MainProject.Status = "草稿";
                }
                else
                {
                    model.MainProject.Status = "待審核";
                }

                //1.把上傳檔案的檔名回寫到ViewModel
                //model.MainProject.FileName = file.FileName;

                //2.檔案存檔，建立上傳檔案存檔的路徑(在wwwroot\upload下)
                //var filePath = Path.Combine(this.wwwrootPath + "\\Uploads", file.FileName);

                //存檔
                //建立FileStream,提供參數1.要存檔的檔案路徑 2.處裡檔案的方式=>建立檔案
                //using (var stream = new FileStream(filePath, FileMode.Create))
                //{
                    //將file內的二進位資料提供給fileStream,讓他去存檔
                    //file.CopyTo(stream);
                //}
                
                if (file != null && file.Length > 0)
                {

                    //file => 串流stream => byte[]
                    using var ms = new MemoryStream();
                    file.CopyTo(ms);
                    byte[] byteArray = ms.ToArray();

                    model.MainProject.Photo = byteArray;
                    //UploadEmployeePhoto(byteArray, id);
                }


                //3.資料存DB
                _context.Projects.Add(model.MainProject);
                _context.SaveChanges();


                if (!string.IsNullOrEmpty(SelectedEmployeeIds))
                {
                    var empIds = SelectedEmployeeIds.Split(',');
                    foreach (var id in empIds)
                    {
                        var member = new ProjectMember
                        {
                            ProjectId = model.MainProject.ProjectId,
                            TeamMid = int.Parse(id)
                        };
                        _context.ProjectMembers.Add(member);
                    }
                    _context.SaveChanges();
                }

                if (model.MainProject.Status == "待審核")
                {
                    int ManagerId = 2;
                    var notice = new ProjectNotify
                    {
                        ReceiverId = ManagerId,
                        Message = $"新專案待審核：{model.MainProject.ProjectName}",
                        ProjectId = model.MainProject.ProjectId,
                        CreateDate = DateOnly.FromDateTime(DateTime.Now),
                        IsRead = false
                    };
                    _context.ProjectNotifies.Add(notice);
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            //驗證失敗要重新填表單
            ViewBag.DeptOptions = _context.Employees.Select(e => e.Dept).Distinct().ToList();
            ViewBag.Employees = _context.Employees.ToList();
            return View(model);
        }
       

        public IActionResult ReviewList()
        {
            Employee user = HttpContext.Session.Get<Employee>("user");
            var noticecount = _context.ProjectNotifies.Count(n => n.ReceiverId == user.Empid);
            ViewBag.NoticeCount = noticecount;

            var data = (from raw in _context.Projects
                        join d in _context.Employees on raw.CreatorId equals d.Empid
                        where raw.Status == "待審核"
                        select new Project
                        {
                            ProjectId = raw.ProjectId,
                            ProjectName = raw.ProjectName,
                            Status = raw.Status,
                            Progress = raw.Progress,
                            CreatorName = d.Name,
                            CreateDate = raw.CreateDate,
                            DueDate = raw.DueDate,
                            Note = raw.Note,
                            ProjectMembers = _context.ProjectMembers
                                             .Where(m => m.ProjectId == raw.ProjectId)
                                             .Select(m => new ProjectMember
                                             {
                                                 Id = m.Id,
                                                 ProjectId = m.ProjectId,
                                                 TeamMid = m.TeamMid,
                                                 TeamM = _context.Employees.FirstOrDefault(e => e.Empid == m.TeamMid)
                                             }).ToList()
                        })
                           .OrderByDescending(p => p.CreateDate)
                           .ToList();
            return View(data);
        }


        [HttpPost]
        public IActionResult Approve(int projectId, bool isApproved, string? note)
        {
            var project = _context.Projects.Find(projectId);
            if (isApproved)
            {
                project.Status = "執行中";
                project.Note = null;
            }
            else
            {
                project.Status = "退回";
                project.Note = note;
            }
            _context.SaveChanges();

            var notice = new ProjectNotify
            {
                ReceiverId = project.CreatorId,
                Message = isApproved ? $"您的專案【{project.ProjectName}】已通過審核！" : $"您的專案【{project.ProjectName}】被退回，原因：{note}",
                ProjectId = project.ProjectId
            };
            _context.ProjectNotifies.Add(notice);
            _context.SaveChanges();

            return RedirectToAction("ReviewList");
        }


        public IActionResult Edit(int? id)
        {
            var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
            var creator = _context.Employees.FirstOrDefault(e => e.Empid == project.CreatorId);
            var teamMembers = (from m in _context.ProjectMembers
                               join e in _context.Employees on m.TeamMid equals e.Empid
                               where m.ProjectId == id
                               select e)
                               .ToList();

            var model = new ProjectDetailViewModel
            {
                MainProject = project,
                CreatorName = creator.Name,
                TeamMembers = teamMembers,
            };

            var Deptlist = _context.Employees
                                  .Select(t => t.Dept)
                                  .Distinct()
                                  .ToList();
            ViewBag.DeptOptions = Deptlist;

            var Emps = _context.Employees
                       .ToList();
            ViewBag.Employees = Emps;

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProjectDetailViewModel model, IFormFile file, string SelectedEmployeeIds, string submitstatus)
        {
            var project = _context.Projects.Find(model.MainProject.ProjectId);
            project.ProjectName = model.MainProject.ProjectName;
            project.Indicators = model.MainProject.Indicators;
            project.Progress = model.MainProject.Progress;
            project.Summary = model.MainProject.Summary;
            project.Plan = model.MainProject.Plan;
            project.Do = model.MainProject.Do;
            project.Check = model.MainProject.Check;
            project.Action = model.MainProject.Action;
            project.DueDate = model.MainProject.DueDate;

            // 如果前端沒傳 DueDate 過來，就保留資料庫原本的值，不要覆蓋成 null
            if (model.MainProject.DueDate != default)
            {
                project.DueDate = model.MainProject.DueDate;
            }

            Employee user = HttpContext.Session.Get<Employee>("user");
            model.MainProject.CreatorId = user.Empid;

            bool Notice = false;
            if (submitstatus == "Draft")
            {
                project.Status = "草稿";
            }
            else
            {
                if (project.Status == "待審核") Notice = true;
                project.Status = "待審核";
            }
            if(submitstatus == "Doing")
            {
                project.Status = "執行中";
            }
            if (submitstatus == "Detail")
            {
                project.Status = "執行中";
                return RedirectToAction("ProjectDetail", "Project", new { id = model.MainProject.ProjectId });
            }

            if (file != null && file.Length > 0)
            {

                //file => 串流stream => byte[]
                using var ms = new MemoryStream();
                file.CopyTo(ms);
                byte[] byteArray = ms.ToArray();

                project.Photo = byteArray;
                //UploadEmployeePhoto(byteArray, id);
            }

            //if (file != null)
            //{
                //有改圖,才需要存檔 1.把上傳檔案的檔名回寫到ViewModel
                //project.FileName = file.FileName;

                //2.圖片存檔 建立上傳檔案存檔的路徑(在wwwroot\upload下)
                //var filePath = Path.Combine(this.wwwrootPath + "\\Uploads", file.FileName);

                //存檔 建立FileStream,提供參數1.要存檔的檔案路徑 2.處裡檔案的方式=>建立檔案
                //using (var stream = new FileStream(filePath, FileMode.Create))
                //{
                    //將file內的二進位資料提供給fileStream,讓他去存檔
            //        file.CopyTo(stream);
            //    }
            //}

            var oldMembers = _context.ProjectMembers.Where(m => m.ProjectId == project.ProjectId);
            _context.ProjectMembers.RemoveRange(oldMembers);
            if (!string.IsNullOrEmpty(SelectedEmployeeIds))
            {
                var empIds = SelectedEmployeeIds.Split(',');
                foreach (var id in empIds)
                {
                    _context.ProjectMembers.Add(new ProjectMember
                    {
                        ProjectId = project.ProjectId,
                        TeamMid = int.Parse(id)
                    });
                }
            }

            if (Notice)
            {
                int ManagerId = 2;
                _context.ProjectNotifies.Add(new ProjectNotify
                {
                    ReceiverId = ManagerId,
                    Message = $"新專案待審核：{project.ProjectName}",
                    ProjectId = project.ProjectId,
                    CreateDate = DateOnly.FromDateTime(DateTime.Now),
                    IsRead = false
                });
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var model = _context.Projects.FirstOrDefault(m => m.ProjectId == id);
            if (model == null)
            {
                return NotFound();
            }

            var relatedMembers = _context.ProjectMembers.Where(m => m.ProjectId == id);
            _context.ProjectMembers.RemoveRange(relatedMembers);

            var relatedNotify = _context.ProjectNotifies.Where(n => n.ProjectId == id);
            _context.ProjectNotifies.RemoveRange(relatedNotify);

            _context.Projects.Remove(model);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
