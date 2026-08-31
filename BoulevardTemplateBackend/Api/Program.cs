using Api.Middlewares;
using Application.Utilities;
using Infrastructure.BackGroundServices;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Serilog;
using System.Text.Json;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("Logging\\Log.json", rollingInterval: RollingInterval.Day)
    .MinimumLevel.Warning()
    .WriteTo.Console()
    .MinimumLevel.Warning()
    .CreateLogger();

//var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
            //.AllowCredentials();
        });
});



builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddWebServices();



//builder.Services.AddControllers();
builder.Services.AddControllers()// we add this to convert request and response to Json camelCase
    .AddJsonOptions(option =>
    {
        option.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        option.JsonSerializerOptions.Converters.Add(new GlossaryConverter());// not used but we will keep it in Application
    }
    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddMemoryCache();
// ✅ إضافة Rate Limiting (مرة واحدة هنا، وليس داخل AddIdentityServices)
builder.Services.AddRateLimiter(options =>
{
    // سياسة عامة
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
        httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 50,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }
        )
    );

    // سياسة خاصة لتسجيل الدخول
    options.AddPolicy("login", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ip,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 5,      // 5 محاولات فقط
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(5) // كل 5 دقائق
            });
    });

    // سياسة خاصة لنسيان كلمة المرور (أكثر تشدداً)
    options.AddPolicy("forgotpassword", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ip,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 2,       // محاولتين فقط
                QueueLimit = 0,
                Window = TimeSpan.FromHours(1) // كل ساعة
            });
    });

    // سياسة خاصة للـ Refresh Token
    options.AddPolicy("refresh", context =>
    {
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? context.Connection.RemoteIpAddress?.ToString()
                     ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 10,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    // تخصيص الرد
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        var response = new
        {
            Status = "Error",
            Message = "Too many requests. Please try again later.",
            RetryAfter = "60 seconds"
        };

        await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken);
    };
});
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    await app.InitialiseDatabaseAsync();

}
else
{
    await app.InitialiseDatabaseAsync();

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
await app.InitializeQuartz();
app.UseRouting();

app.UseCors("AllowSpecificOrigin");
app.UseRateLimiter();

app.UseHttpsRedirection();
app.UseHealthChecks("/health");
app.UseStaticFiles();

//app.UseMiddleware<ApiKeyMiddleware>(); //Uncommit this line if you use ApiKey to activate ApiKye Middleware
app.UseMiddleware<AddRolesToClaimsMiddleware>();
app.UseMiddleware<TokenVersionMiddleware>();

app.UseAuthorization();


app.MapControllers();

app.MapHub<NotificationHub>("hubs/notificationHub");
// this hup may used to know the total user connected and total views, but we don't use it right now
app.MapHub<TestHub>("hubs/testHub");

app.Run();
