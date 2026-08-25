// Nạp biến môi trường từ file .env
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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

builder.Services.AddScoped<pitch_vn_be_dotnet.Services.UserService.IUserService, pitch_vn_be_dotnet.Services.UserService.UserService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.PlayerProfileService.IPlayerProfileService, pitch_vn_be_dotnet.Services.PlayerProfileService.PlayerProfileService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.PitcheService.IPitcheService, pitch_vn_be_dotnet.Services.PitcheService.PitcheService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.SubPitcheService.ISubPitcheService, pitch_vn_be_dotnet.Services.SubPitcheService.SubPitcheService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TimeSlotService.ITimeSlotService, pitch_vn_be_dotnet.Services.TimeSlotService.TimeSlotService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.PitchBookingService.IPitchBookingService, pitch_vn_be_dotnet.Services.PitchBookingService.PitchBookingService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TeamService.ITeamService, pitch_vn_be_dotnet.Services.TeamService.TeamService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TeamMemberService.ITeamMemberService, pitch_vn_be_dotnet.Services.TeamMemberService.TeamMemberService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.ChallengeService.IChallengeService, pitch_vn_be_dotnet.Services.ChallengeService.ChallengeService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.PostService.IPostService, pitch_vn_be_dotnet.Services.PostService.PostService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.PostInteractionService.IPostInteractionService, pitch_vn_be_dotnet.Services.PostInteractionService.PostInteractionService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.ChatMessageService.IChatMessageService, pitch_vn_be_dotnet.Services.ChatMessageService.ChatMessageService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TournamentService.ITournamentService, pitch_vn_be_dotnet.Services.TournamentService.TournamentService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TournamentTeamService.ITournamentTeamService, pitch_vn_be_dotnet.Services.TournamentTeamService.TournamentTeamService>();
builder.Services.AddScoped<pitch_vn_be_dotnet.Services.TournamentMatcheService.ITournamentMatcheService, pitch_vn_be_dotnet.Services.TournamentMatcheService.TournamentMatcheService>();
builder.Services.AddScoped(typeof(pitch_vn_be_dotnet.Services.MasterDataService.IMasterDataService<>), typeof(pitch_vn_be_dotnet.Services.MasterDataService.MasterDataService<>));

// JWT Authentication
var secretKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key_pitchvn_1234567890123456";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "PitchVN";
var audience = builder.Configuration["Jwt:Audience"] ?? "PitchVN_Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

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

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
