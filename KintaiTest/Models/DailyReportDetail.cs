using System;
using System.ComponentModel.DataAnnotations;

namespace KintaiTest.Models
{
    public class DailyReportDetail
    {
        [Key]
        public int DetailID { get; set; }
        public int ReportID { get; set; }
        public int? WorkTypeCode { get; set; }
        public string Description { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public double? ActualTime { get; set; }



    }
}
