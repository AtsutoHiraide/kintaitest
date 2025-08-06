using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace KintaiTest.Models
{
    public class DailyReportCalendarViewModel
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string DepartmentName { get; set; }

        // 追加：カレンダー対象月（たとえば2025-07-01）
        public DateTime TargetMonth { get; set; }

        // 登録済み日報の日付リスト）
        public List<DateTime> RegisteredDates { get; set; }

        public List<DailyCell> CalendarCells { get; set; }

        public class DailyCell
        {
            public DateTime Date { get; set; }
            public bool HasReport { get; set; }
        }


    }

    public class DepartmentMaster
    {
        [Key]
        public int DepartmentID { get; set; }

        public string DepartmentName { get; set; }
    }

    public class WorkTypeMaster
    {
        [Key]
        public int WorkTypeCode { get; set; }

        public string WorkTypeName { get; set; }
    }

    public class GenderMaster
    {
        [Key]
        public string GenderCode { get; set; }

        public string GenderName { get; set; }
    }

    public class UserProfile
    {
        [Key]
        public string UserID { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public int? DepartmentID { get; set; }

        public string GenderCode { get; set; }

        public DateTime? Birthday { get; set; }

        [ForeignKey("DepartmentID")]
        public virtual DepartmentMaster DepartmentMaster { get; set; }

        [ForeignKey("GenderCode")]
        public virtual GenderMaster Gender { get; set; }
    }

    public class DailyReport
    {
        internal bool IsSubmitted;

        [Key]
        public int ReportID { get; set; }

        [Required]
        public string UserID { get; set; }

        [Required]
        public DateTime WorkDate { get; set; }

        public int? WorkTypeCode { get; set; }

        public string Description { get; set; }

        public float? ActualTime { get; set; }

        public float? PredictedTime { get; set; }

        public int? DelayRiskScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserID")]
        public virtual UserProfile User { get; set; }

        [ForeignKey("WorkTypeCode")]
        public virtual WorkTypeMaster WorkType { get; set; }
    }

    public class KintaiDbContext : DbContext
    {
        public DbSet<DailyReport> DailyReport { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<DepartmentMaster> DepartmentMaster { get; set; }
        public DbSet<WorkTypeMaster> WorkTypeMaster { get; set; }
        // 必要なDbSetを追加
        public DbSet<DailyReportDetail> DailyReportDetail { get; set; }
        public List<WorkTypeMaster> WorkTypeList { get; set; }


    }
}