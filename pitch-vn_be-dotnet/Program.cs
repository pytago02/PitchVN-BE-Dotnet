// Nạp biến môi trường từ file .env
using Microsoft.EntityFrameworkCore;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Đọc thông tin kết nối từ biến môi trường
var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
var dbPort = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "pitchVN_db";
var dbUser = Environment.GetEnvironmentVariable("DB_USERNAME") ?? "postgres";
var dbPass = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "000000";

// Tạo chuỗi kết nối động
var connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass}";

// Đăng ký AppDbContext với connection string
builder.Services.AddDbContext<pitch_vn_be_dotnet.Data.AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container.

builder.Services.AddScoped<pitch_vn_be_dotnet.Services.Interfaces.IUserService, pitch_vn_be_dotnet.Services.Implementations.UserService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Kiểm tra kết nối database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<pitch_vn_be_dotnet.Data.AppDbContext>();
    try
    {
        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("====================================================");
            Console.WriteLine("✅ KẾT NỐI DATABASE (POSTGRESQL) THÀNH CÔNG!");
            Console.WriteLine("====================================================");
        }
        else
        {
            Console.WriteLine("====================================================");
            Console.WriteLine("❌ KHÔNG THỂ KẾT NỐI DATABASE! Vui lòng kiểm tra lại cấu hình.");
            Console.WriteLine("====================================================");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("====================================================");
        Console.WriteLine($"❌ LỖI KẾT NỐI DATABASE: {ex.Message}");
        Console.WriteLine("====================================================");
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
