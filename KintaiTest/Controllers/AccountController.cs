using KintaiTest.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

public class AccountController : Controller
{
    private SqlExecutor executor = new SqlExecutor();

    // 従業員ログイン画面
    [HttpGet]
    public ActionResult EmployeeLogin()
    {
        ViewBag.Role = "User";
        return View("Index");
    }

    // 管理者ログイン画面
    [HttpGet]
    public ActionResult AdminLogin()
    {
        ViewBag.Role = "Admin";
        return View("Login");
    }

    // POST 共通処理
    [HttpPost]
    public ActionResult Login(string userId, string password, string role)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.ErrorMessage = "ユーザーIDとパスワードを入力してください。";
            ViewBag.Role = role;
            if (role == "User")
            {
                return View("~/Views/Home/Index.cshtml");
            }
            else
            {
                return View("~/Views/Account/Login.cshtml");
            }
        }

        string hashedPassword = HashPassword(password);
        string sql = @"SELECT COUNT(*) FROM Account 
                       WHERE UserID=@UserID AND PasswordHash=@PasswordHash AND Role=@Role";

        var parameters = new SqlParameter[]
        {
            new SqlParameter("@UserID", userId),
            new SqlParameter("@PasswordHash", hashedPassword),
            new SqlParameter("@Role", role)
        };

        var dt = executor.ExecuteSql(sql, parameters, isSelect: true) as DataTable;
        bool exists = dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        if (exists)
        {
            Session["UserID"] = userId;
            Session["Role"] = role;

            // ロールに応じて画面を切り替え
            if (role == "User")
            {
                return RedirectToAction("Menu", "User");
            }
            else
            {
                return RedirectToAction("Dashboard", "Admin");
            }
        }
        else
        {
            ViewBag.ErrorMessage = "ログインできませんでした。";
            ViewBag.Role = role;
            if (role == "User")
            {
                return View("~/Views/Home/Index.cshtml");
            }
            else
            {
                return View("~/Views/Account/Login.cshtml");
            }
        }
    }

    //public ActionResult LoginSuccess() => View();

    public ActionResult LoginSuccess()
    {
        string userId = Session["UserID"] as string;

        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("EmployeeLogin");
        }

        // ユーザープロフィール取得
        string sql = @"
        SELECT 
            u.LastName + ' ' + u.FirstName AS FullName,
            d.DepartmentName
        FROM 
            UserProfile u
        LEFT JOIN 
            DepartmentMaster d ON u.DepartmentID = d.DepartmentID
        WHERE 
            u.UserID = @UserID";

        var parameters = new[] { new SqlParameter("@UserID", userId) };
        var dt = executor.ExecuteSql(sql, parameters, isSelect: true) as DataTable;

        if (dt != null && dt.Rows.Count > 0)
        {
            ViewBag.FullName = dt.Rows[0]["FullName"].ToString();
            ViewBag.Department = dt.Rows[0]["DepartmentName"].ToString();
        }

        // お知らせ取得（簡易）
        string msgSql = @"SELECT TOP 3 Title, Content, PostedAt 
                      FROM SystemMessage 
                      WHERE TargetRole IN ('All', 'User')
                      ORDER BY IsImportant DESC, PostedAt DESC";

        var msgDt = executor.ExecuteSql(msgSql, null, isSelect: true) as DataTable;
        ViewBag.SystemMessages = msgDt;

        return View("EmployeeMenu");
    }


    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var h = sha256.ComputeHash(Encoding.UTF8.GetBytes(password.Trim()));
            return Convert.ToBase64String(h);
        }
    }
}
