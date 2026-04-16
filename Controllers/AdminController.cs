using Microsoft.AspNetCore.Mvc;
using QL_SINHVIEN_HUTECH.BLL;
using System.Data;
using Microsoft.AspNetCore.Http; // Quan trọng để hết lỗi Session

namespace QL_SINHVIEN_HUTECH.Controllers
{
    public class AdminController : Controller
    {
        private readonly AccountBLL _bll;

        public AdminController(AccountBLL bll)
        {
            _bll = bll;
        }

        // 1. Dashboard chính
        public IActionResult Index()
        {
            // Kiểm tra Session: Nếu chưa đăng nhập thì đá về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // 2. Danh sách người dùng (Đã fix gọi hàm GetAllUsers)
        public IActionResult UserList()
        {
            DataTable dt = _bll.GetAllUsers();
            return View(dt);
        }

        // 3. Nhật ký hệ thống
        public IActionResult Logs()
        {
            DataTable dtLogs = _bll.GetSystemLogs();
            return View(dtLogs);
        }

        // 4. Đăng xuất
        public IActionResult Logout()
        {
            string currentUser = HttpContext.Session.GetString("UserLogin");

            if (!string.IsNullOrEmpty(currentUser))
            {
                _bll.WriteLog(currentUser, "Đã đăng xuất khỏi hệ thống");
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}