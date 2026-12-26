using System.Text;
using System.Text.Json.Serialization;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceHub.Api.Services;
using ServiceHub.Infrastructure.Erp;
using ServiceHub.Infrastructure.Identity;
using ServiceHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var useHangfire = !builder.Environment.IsEnvironment("Testing");

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<ServiceHubDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ServiceHub")));

builder.Services
    .AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ServiceHubDbContext>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = JwtTokenService.Issuer,
            ValidAudience = JwtTokenService.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = "email",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<PartListCache>();

if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDistributedMemoryCache();
}
else
{
    builder.Services.AddStackExchangeRedisCache(options =>
        options.Configuration = builder.Configuration["Redis:Connection"]
            ?? "localhost:6379,abortConnect=false,connectTimeout=1000,asyncTimeout=1000");
}

builder.Services.AddScoped<ErpTransferSender>();
builder.Services.AddHttpClient<ErpSoapClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Erp:BaseUrl"] ?? "http://localhost:5200");
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services
    .AddHttpClient<ErpClient>(client =>
        client.BaseAddress = new Uri(
            builder.Configuration["Erp:BaseUrl"] ?? "http://localhost:5200"))
    .AddStandardResilienceHandler(options =>
    {
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(3);
        options.Retry.MaxRetryAttempts = 3;
        options.Retry.Delay = TimeSpan.FromSeconds(1);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);
    });

if (useHangfire)
{
    builder.Services.AddHangfire(configuration => configuration
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(
            builder.Configuration.GetConnectionString("ServiceHub"))));
    builder.Services.AddHangfireServer(options => options.WorkerCount = 1);
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration["Seed:AdminEmail"],
        app.Configuration["Seed:AdminPassword"]);
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization();

if (useHangfire)
{
    app.Services.GetRequiredService<IRecurringJobManager>()
        .AddOrUpdate<ErpTransferJob>(
            "send-erp-transfers",
            job => job.RunAsync(CancellationToken.None),
            Cron.Minutely());

    if (app.Environment.IsDevelopment())
    {
        app.UseHangfireDashboard("/hangfire");
    }
}

app.Run();
