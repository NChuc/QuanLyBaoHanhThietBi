using BLL;
using BLL.Interfaces;
using DAL;
using DAL.Helper;
using DAL.Helper.Interfaces;
using DAL.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình CORS (Cho phép Frontend gọi API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 2. Add services to the container
builder.Services.AddControllers();

// 3. Cấu hình Swagger UI (Thay thế cho AddOpenApi mặc định)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Khu vực đăng ký Dependency Injection (DI) cho DAL và BLL

// Đăng ký DI cho NhanVien và TaiKhoan
builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
builder.Services.AddScoped<INhanSuRepository, NhanSuRepository>();
builder.Services.AddScoped<INhanSuBusiness, NhanSuBusiness>();

// Đăng ký DI cho BaoHanh
builder.Services.AddScoped<IBaoHanhRepository, BaoHanhRepository>();
builder.Services.AddScoped<IBaoHanhBusiness, BaoHanhBusiness>();


// Đăng ký DI cho KhoLinhKien
builder.Services.AddScoped<IKhoLinhKienRepository, KhoLinhKienRepository>();
builder.Services.AddScoped<IKhoLinhKienBusiness, KhoLinhKienBusiness>();





var app = builder.Build();

// 5. Bật giao diện Swagger khi chạy ở môi trường Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Kích hoạt CORS (Đặt trước UseAuthorization)
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();