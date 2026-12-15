using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Data;
using SplitBill.Api.Infrastructure;
using SplitBill.Api.Repositories;
using SplitBill.Api.Services;
using SplitBill.Api.Services.ExchangeRates;

var builder = WebApplication.CreateBuilder(args);

// ===== 基本服務 =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== 錯誤處理 =====
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ===== 資料庫 =====
builder.Services.AddDbContext<SplitBillDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// ===== Repository / Service =====
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();

// ===== 匯率 =====
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IExchangeRateProvider, CurrencyApiRateProvider>(client =>
{
    client.BaseAddress = new Uri("https://cdn.jsdelivr.net/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// ===== CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("Client", policy =>
    {
        if (builder.Environment.IsDevelopment())
            policy.SetIsOriginAllowed(_ => true);   // 開發時允許任何來源，方便用手機測試
        else
            policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? []);

        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// 在 Docker 等環境中，啟動時自動建立或更新資料表
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SplitBillDbContext>();
    db.Database.Migrate();
}

// ===== Middleware（順序很重要）=====
app.UseExceptionHandler();   // 第一個：才能攔截到後面所有步驟的錯誤

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("Client");
app.UseAuthorization();
app.MapControllers();

app.Run();