// モデル（DailyReportDetailViewModel.cs）
using KintaiTest.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace KintaiTest.Models
{
    public class DailyReportDetailRow
    {
        public int? DetailID { get; set; } // nullなら新規

        [Required]
        public int? WorkTypeCode { get; set; }

        public string Description { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public double? ActualTime { get; set; }
    }

    public class DailyReportDetailViewModel
    {
        public int? ReportID { get; set; }
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime WorkDate { get; set; }

        public bool IsSubmitted { get; set; }

        public List<DailyReportDetailRow> Details { get; set; } = new List<DailyReportDetailRow>();

        public List<WorkTypeMaster> WorkTypes { get; set; } = new List<WorkTypeMaster>();

        public List<SelectListItem> WorkTypeList { get; set; }

    }
}

