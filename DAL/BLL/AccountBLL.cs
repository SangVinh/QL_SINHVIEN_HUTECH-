using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using QL_SINHVIEN_HUTECH.DAL;

namespace QL_SINHVIEN_HUTECH.BLL
{
    public class AccountBLL
    {
        private readonly DatabaseAccess _db;

        public AccountBLL(IConfiguration configuration)
        {
            _db = new DatabaseAccess(configuration);
        }

        // 1. Kiểm tra đăng nhập
        public DataRow CheckLogin(string user, string pass)
        {
            string sql = "SELECT * FROM NGUOI_DUNG WHERE TENDANGNHAP = @user AND MATKHAUHASH = @pass";
            SqlParameter[] p = {
                new SqlParameter("@user", user),
                new SqlParameter("@pass", pass)
            };

            DataTable dt = _db.GetDataTable(sql, p);
            if (dt != null && dt.Rows.Count > 0)
            {
                WriteLog(user, "Đã đăng nhập vào hệ thống");
                return dt.Rows[0];
            }
            return null;
        }

        // 2. Đăng ký người dùng mới (Dùng cho form Register)
        public bool Register(string user, string pass, string fullname, int roleId, string creator)
        {
            string email = user.ToLower() + "@hutech.edu.vn";
            string phone = "0" + DateTime.Now.Ticks.ToString().Substring(10, 9);

            string sql = "INSERT INTO NGUOI_DUNG (TENDANGNHAP, MATKHAUHASH, HOTENHIENTHI, EMAIL, SODIENTHOAI, TRANGTHAI, LOAITAIKHOAN_ID) " +
                         "VALUES (@user, @pass, @name, @email, @phone, 1, @role)";

            SqlParameter[] p = {
                new SqlParameter("@user", user),
                new SqlParameter("@pass", pass),
                new SqlParameter("@name", fullname),
                new SqlParameter("@email", email),
                new SqlParameter("@phone", phone),
                new SqlParameter("@role", roleId)
            };

            int result = _db.ExecuteNonQuery(sql, p);
            if (result > 0)
            {
                WriteLog(creator, "Đã tạo tài khoản mới: " + user);
                return true;
            }
            return false;
        }

        // 3. FIX LỖI: Thêm hàm GetAllUsers để Admin kiểm soát danh sách
        public DataTable GetAllUsers()
        {
            string sql = @"SELECT u.TENDANGNHAP, u.HOTENHIENTHI, l.TENLOAITAIKHOAN, u.TRANGTHAI 
                   FROM NGUOI_DUNG u 
                   LEFT JOIN LOAI_TAI_KHOAN l ON u.LOAITAIKHOAN_ID = l.LOAITAIKHOAN_ID";
            return _db.GetDataTable(sql);
        }

        // 4. Lấy nhật ký hệ thống
        public DataTable GetSystemLogs()
        {
            string sql = "SELECT TENDANGNHAP, NOIDUNG, THOIGIAN FROM NHAT_KY ORDER BY THOIGIAN DESC";
            return _db.GetDataTable(sql);
        }

        // 5. Ghi nhật ký
        public void WriteLog(string user, string action)
        {
            try
            {
                string sql = "INSERT INTO NHAT_KY (TENDANGNHAP, NOIDUNG, THOIGIAN) VALUES (@user, @action, GETDATE())";
                SqlParameter[] p = {
                    new SqlParameter("@user", user),
                    new SqlParameter("@action", action)
                };
                _db.ExecuteNonQuery(sql, p);
            }
            catch { }
        }
    }
}