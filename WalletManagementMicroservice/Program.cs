using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using WalletManagementMicroservice.Singleton;
using wmm.DataAccess.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1️⃣  Redis cache for IDistributedCache  (you already had this)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
    options.InstanceName = "";
});

// ---------------------------------------------------------------
// 2️⃣  LOW-LEVEL StackExchange.Redis multiplexer (new)
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(
        builder.Configuration.GetConnectionString("RedisConnection")));

// ---------------------------------------------------------------
// 3️⃣  DbContext, UoW, etc.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Defaultconnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ---------------------------------------------------------------
// 4️⃣  Controllers / Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---------------------------------------------------------------
// 5️⃣  (optional) extra logging configuration
builder.Logging.ClearProviders().AddConsole();

var softhsmConn = builder.Configuration.GetConnectionString("SoftHSMConnection");
if (string.IsNullOrEmpty(softhsmConn))
    throw new InvalidOperationException("SoftHSM connection string is not configured.");

StaticData.keyValuePairs.Add("SoftHSM_API_URI", softhsmConn);

var app = builder.Build();

// ---------------------------------------------------------------
// 6️⃣  Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
