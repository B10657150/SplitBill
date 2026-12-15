using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Data;
using SplitBill.Api.Repositories;
using SplitBill.Api.Services;
using SplitBill.Api.Services.ExchangeRates;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<SplitBillDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IExchangeRateProvider, CurrencyApiRateProvider>(client =>
{
    client.BaseAddress = new Uri("https://cdn.jsdelivr.net/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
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