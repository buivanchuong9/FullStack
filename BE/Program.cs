using System.Text;
using BE;
using BE.Data;
using BE.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

// phải đọc .env trước khi tạo builder để cấu hình nhận được các giá trị
// trong .env, "Jwt__Key" được hiểu là "Jwt:Key"
EnvFile.Load(".env");

var builder = WebApplication.CreateBuilder(args);

// tắt kiểu lỗi mặc định để mọi lỗi cùng dạng { code, message } ở bên dưới
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressMapClientErrors = true;
        options.InvalidModelStateResponseFactory = ErrorHandling.InvalidInput;
    });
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

// ===== XỬ LÝ LỖI: chi tiết trong ErrorHandling.cs =====
app.UseExceptionHandler(handler => handler.Run(ErrorHandling.HandleException));
app.UseStatusCodePages(context => ErrorHandling.DescribeStatus(context.HttpContext.Response));

// ảnh người dùng tải lên nằm trong thư mục uploads
var uploads = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploads);
app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(uploads), RequestPath = "/uploads" });

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
