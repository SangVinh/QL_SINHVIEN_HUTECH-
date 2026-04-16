public class Khoa
{
    public int KhoaID { get; set; }
    public string MaKhoa { get; set; }
    public string TenKhoa { get; set; }
}

public class Nganh
{
    public int NganhID { get; set; }
    public string MaNganh { get; set; }
    public string TenNganh { get; set; }
    public int KhoaID { get; set; }
}