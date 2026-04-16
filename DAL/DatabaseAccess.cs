using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace QL_SINHVIEN_HUTECH.DAL
{
    public class DatabaseAccess
    {
        private readonly string _connectionString;

        public DatabaseAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. Hàm lấy dữ liệu (Dùng cho SELECT)
        public DataTable GetDataTable(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. CẢI TIẾN: Hàm thực thi lệnh (Dùng cho INSERT, UPDATE, DELETE)
        // Hàm này sẽ giúp nút Đăng ký hoạt động và ghi được Nhật ký vào SQL
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                    {
                        // Xóa các tham chiếu cũ để tránh lỗi "Parameter already contained"
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery(); // Trả về số dòng thành công (ví dụ: 1)
                }
            }
        }
    }
}