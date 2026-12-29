using System.Text;
using BE;
using BE.Data;
using BE.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

// phải đọc .env trước khi tạo builder để cấu hình nhận được các giá trị
// trong .env, "Jwt__Key" được hiểu là "Jwt:Key"
EnvFile.Load(".env");

var builder = WebApplication.CreateBuilder(args);

// tắt kiểu lỗi mặc định để mọi lỗi cùng dạng { code, message } ở bên dưới
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options => options.SuppressMapClientErrors = true);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<TokenService>();

// Xác thực bằng JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// Cho phép FE (Vite) gọi API
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(builder.Configuration["FE_URL"] ?? "http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

// Swagger để test API, có nút Authorize để dán token
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// Tự tạo database + dữ liệu mẫu khi chạy lần đầu
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// ===== XỬ LÝ LỖI: mọi lỗi đều trả về { code, message } =====
// lỗi không lường trước (code bị exception) -> 500
app.UseExceptionHandler(handler => handler.Run(context =>
    context.Response.WriteAsJsonAsync(new { code = 500, message = "Lỗi máy chủ, thử lại sau" })));

// các mã lỗi chưa có nội dung (401, 403, 404...) thì thêm câu giải thích
app.UseStatusCodePages(context =>
{
    var response = context.HttpContext.Response;
    var message = response.StatusCode switch
    {
        401 => "Bạn chưa đăng nhập hoặc phiên đã hết hạn",
        403 => "Bạn không có quyền xem hoặc sửa dữ liệu này",
        404 => "Không tìm thấy dữ liệu",
        _ => "Yêu cầu không hợp lệ"
    };
    return response.WriteAsJsonAsync(new { code = response.StatusCode, message });
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
