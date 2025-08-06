using KintaiTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace KintaiTest.Controllers
{
    public class DailyReportController : Controller
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string DepartmentName { get; set; }



        private KintaiDbContext db = new KintaiDbContext();

        public ActionResult Input(int? year, int? month)
        {
            // ← ログイン中のユーザーID取得
            var userId = Session["UserID"] as string;

            var targetMonth = new DateTime(year ?? DateTime.Today.Year, month ?? DateTime.Today.Month, 1);

            /*
            var registeredDates = db.DailyReport
                .Where(r => r.UserID == userId &&
                            r.WorkDate.Year == targetMonth.Year &&
                            r.WorkDate.Month == targetMonth.Month)
                .Select(r => r.WorkDate)
                .ToList();
            

            var user = db.UserProfile
                .Include("DepartmentMaster")
                .FirstOrDefault(u => u.UserID == UserID);
            */

            var model = new DailyReportCalendarViewModel
            {
                //UserName = user != Session["UserID"] null ? user.LastName + " " + user.FirstName : "不明",
                //DepartmentName = user?.DepartmentMaster?.DepartmentName ?? "不明",
                UserID = Session["UserID"] as string,
                UserName =  Session["UserName"] as string,
                DepartmentName = Session["DepartmentName"] as string,
                TargetMonth = targetMonth,
                //RegisteredDates = registeredDates
            };

            return View(model); // ← ここ重要
        }

        // GET: DailyReport/Details?date=2025-07-11
        public ActionResult Details(DateTime date)
        {
            var userID = Session["UserID"]?.ToString();
            if (userID == null)
                return RedirectToAction("Login", "Account");

            var report = db.DailyReport
                .Include(r => r.UserID)
                .FirstOrDefault(r => r.UserID == userID && r.WorkDate == date);

            var model = new DailyReportDetailViewModel
            {
                ReportID = report?.ReportID,
                UserID = userID,
                WorkDate = date,
                IsSubmitted = report?.IsSubmitted ?? false,
                UserName = db.UserProfile.FirstOrDefault(u => u.UserID == userID)?.LastName + " " + db.UserProfile.FirstOrDefault(u => u.UserID == userID)?.FirstName,
                DepartmentName = db.UserProfile.Include("DepartmentMaster").FirstOrDefault(u => u.UserID == userID)?.DepartmentMaster?.DepartmentName,
                WorkTypes = db.WorkTypeMaster.ToList()
            };

            if (report != null)
            {
                var details = db.DailyReportDetail
                    .Where(d => d.ReportID == report.ReportID)
                    .ToList();

                model.Details = details.Select(d => new DailyReportDetailRow
                {
                    DetailID = d.DetailID,
                    WorkTypeCode = d.WorkTypeCode,
                    Description = d.Description,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime,
                    ActualTime = d.ActualTime
                }).ToList();
            }

            return View(model);
        }

        // POST: DailyReport/SaveDetails
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDetails(DailyReportDetailViewModel model, string submitAction)
        {
            if (!ModelState.IsValid)
                return View("Details", model);

            var userID = Session["UserID"]?.ToString();
            if (userID == null)
                return RedirectToAction("Login", "Account");

            // 既存削除
            var report = db.DailyReport.FirstOrDefault(r => r.UserID == userID && r.WorkDate == model.WorkDate);
            if (report != null)
            {
                var existing = db.DailyReportDetail.Where(d => d.ReportID == report.ReportID);
                db.DailyReportDetail.RemoveRange(existing);
            }
            else
            {
                report = new DailyReport
                {
                    UserID = userID,
                    WorkDate = model.WorkDate,
                    CreatedAt = DateTime.Now
                };
                db.DailyReport.Add(report);
                db.SaveChanges();
            }

            // 明細INSERT
            foreach (var row in model.Details)
            {
                db.DailyReportDetail.Add(new DailyReportDetail
                {
                    ReportID = report.ReportID,
                    WorkTypeCode = row.WorkTypeCode,
                    Description = row.Description,
                    StartTime = row.StartTime,
                    EndTime = row.EndTime,
                    ActualTime = row.ActualTime
                });
            }

            // 提出フラグ
            if (submitAction == "Submit")
            {
                report.IsSubmitted = true;
            }

            db.SaveChanges();
            return RedirectToAction("Input", new { year = model.WorkDate.Year, month = model.WorkDate.Month });
        }

        public ActionResult Edit(DateTime date)
        {
            var userID = Session["UserID"]?.ToString();
            if (userID == null) return RedirectToAction("Login", "Account");

            var report = db.DailyReport
                .Include(r => r.UserID)
                .FirstOrDefault(r => r.UserID == userID && r.WorkDate == date);

            var model = new DailyReportDetailViewModel
            {
                ReportID = report?.ReportID,
                UserID = userID,
                WorkDate = date,
                IsSubmitted = report?.IsSubmitted ?? false,
                UserName = db.UserProfile.FirstOrDefault(u => u.UserID == userID)?.LastName + " " + db.UserProfile.FirstOrDefault(u => u.UserID == userID)?.FirstName,
                DepartmentName = db.UserProfile.Include("DepartmentMaster").FirstOrDefault(u => u.UserID == userID)?.DepartmentMaster?.DepartmentName,
                WorkTypeList = db.WorkTypeMaster
                    .Select(w => new SelectListItem
                    {
                        Value = w.WorkTypeCode.ToString(),
                        Text = w.WorkTypeName
                    }).ToList()
            };

            if (report != null)
            {
                var details = db.DailyReportDetail
                    .Where(d => d.ReportID == report.ReportID)
                    .ToList();

                model.Details = details.Select(d => new DailyReportDetailRow
                {
                    DetailID = d.DetailID,
                    WorkTypeCode = d.WorkTypeCode,
                    Description = d.Description,
                    StartTime = d.StartTime,
                    EndTime = d.EndTime,
                    ActualTime = d.ActualTime
                }).ToList();
            }

            return View(model);
        }





    }
}
