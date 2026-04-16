using Microsoft.AspNetCore.Mvc;
using QL_SINHVIEN_HUTECH.BLL;
using Microsoft.AspNetCore.Http;

namespace QL_SINHVIEN_HUTECH.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountBLL _bll;

        public AccountController(AccountBLL bll)
        {
            _bll = bll;
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _bll.CheckLogin(username, password);
            if (user != null)
            {
                // Lưu Username và Họ tên vào Session để hiển thị và ghi Log
                HttpContext.Session.SetString("UserLogin", username);
                HttpContext.Session.SetString("UserFullName", user["HOTENHIENTHI"].ToString());

                string role = user["LOAITAIKHOAN_ID"].ToString();

                // Chuyển hướng theo vai trò
                return role switch
                {
                    "1" => RedirectToAction("Index", "Admin"),
                    "2" => RedirectToAction("Index", "GiaoVu"),
                    "3" => RedirectToAction("Index", "GiangVien"),
                    "4" => RedirectToAction("Index", "SinhVien"),
                    _ => RedirectToAction("Login")
                };
            }
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            // Bảo mật: Chỉ Admin mới có quyền vào trang đăng ký này
            if (HttpContext.Session.GetString("UserLogin") == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string password, string fullname, int roleId)
        {
            // Lấy tên Admin hiện tại từ Session để biết ai là người tạo tài khoản này
            string creator = HttpContext.Session.GetString("UserLogin") ?? "Hệ thống";

            // Gọi hàm Register cải tiến (có truyền thêm người tạo)
            bool isSuccess = _bll.Register(username, password, fullname, roleId, creator);

            if (isSuccess)
            {
                TempData["Message"] = "Nạp dữ liệu vào SQL thành công!";
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Đăng ký thất bại! Có thể tên đăng nhập đã tồn tại.";
            return View();
        }

        public IActionResult Logout()
        {
            string currentUser = HttpContext.Session.GetString("UserLogin");
            if (!string.IsNullOrEmpty(currentUser))
            {
                _bll.WriteLog(currentUser, "Đã đăng xuất khỏi hệ thống");
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}