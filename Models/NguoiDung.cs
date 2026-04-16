namespace QL_SINHVIEN_HUTECH.Models
{
    public class NguoiDung
    {
        public long NguoiDungID { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string HoTenHienThi { get; set; }
        public int LoaiTaiKhoanID { get; set; }
        public string TrangThai { get; set; }
    }
}