using System;
using System.Collections.Generic;

namespace KintaiTest.Models
{
    public class UserMenuViewModel
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string DepartmentName { get; set; }
        public List<SystemMessage> Messages { get; set; }
    }

    public class SystemMessage
    {
        public int MessageID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsImportant { get; set; }
        public DateTime PostedAt { get; set; }
    }

}
