using QL_SINHVIEN_HUTECH.BLL;

namespace QL_SINHVIEN_HUTECH
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Đăng ký các dịch vụ MVC
            builder.Services.AddControllersWithViews();

            // 2. CẢI TIẾN: Đăng ký dịch vụ Session (Để theo dõi người dùng và kiểm soát đăng nhập)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Sau 30 phút không làm gì sẽ tự đăng xuất
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // 3. Đăng ký AccountBLL vào DI Container
            builder.Services.AddScoped<AccountBLL>();

            var app = builder.Build();

            // Cấu hình Pipeline xử lý HTTP
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // 4. CẢI TIẾN: Kích hoạt sử dụng Session
            app.UseSession();

            app.UseAuthorization();

            // Cấu hình Route mặc định: Ưu tiên trang Login
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}