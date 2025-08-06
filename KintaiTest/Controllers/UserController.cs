using KintaiTest.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

public class UserController : Controller
{
    private SqlExecutor executor = new SqlExecutor();

    public ActionResult Menu()
    {
        var userId = Session["UserID"]?.ToString();
        if (string.IsNullOrEmpty(userId)) return RedirectToAction("EmployeeLogin", "Account");

        // ユーザー情報取得
        var sqlUserInfo = @"
            SELECT 
                U.UserID,
                ISNULL(LastName,'') + ' ' + ISNULL(FirstName,'') AS UserName,
                D.DepartmentName
            FROM UserProfile U
            LEFT JOIN DepartmentMaster D ON U.DepartmentID = D.DepartmentID
            WHERE U.UserID = @UserID";

        var userInfo = executor.ExecuteSql(sqlUserInfo, new[] {
            new SqlParameter("@UserID", userId)
        }, isSelect: true) as DataTable;

        var model = new UserMenuViewModel();

        if (userInfo.Rows.Count > 0)
        {
            var row = userInfo.Rows[0];
            model.UserID = row["UserID"].ToString();
            model.UserName = row["UserName"].ToString();
            model.DepartmentName = row["DepartmentName"].ToString();
            Session["UserName"] = model.UserName;
            Session["DepartmentName"] = model.DepartmentName;

        }

        // お知らせ取得
        var dt = executor.ExecuteSql("sp_GetSystemMessages", new[] {
            new SqlParameter("@Role", "User")
        }, isSelect: true, isStoredProcedure: true) as DataTable;

        model.Messages = new List<SystemMessage>();
        foreach (DataRow row in dt.Rows)
        {
            model.Messages.Add(new SystemMessage
            {
                MessageID = Convert.ToInt32(row["MessageID"]),
                Title = row["Title"].ToString(),
                Content = row["Content"].ToString(),
                PostedAt = Convert.ToDateTime(row["PostedAt"]),
                IsImportant = Convert.ToBoolean(row["IsImportant"])
            });
        }

        return View("Menu", model);
    }


}
