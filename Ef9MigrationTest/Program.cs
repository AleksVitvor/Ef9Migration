using Application;
using Application.Services;

using Database;

using Hangfire;
using Hangfire.PostgreSql;

using HangfireInfra;

using HangfireTasks;

using Microsoft.EntityFrameworkCore;

using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dataSource = builder.Services.GetDatabaseConnection(builder.Configuration);
builder.Services.AddSingleton(dataSource);

builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>();
builder.Services
    .AddHangfire((sp, options) =>
        {
            options.UsePostgreSqlStorage(o => o.UseConnectionFactory(sp.GetRequiredService<IConnectionFactory>()));
        });

builder.Services.AddHangfireServer(
    options =>
        {
            options.WorkerCount = 2;
        });

builder.Services.AddContext(dataSource);

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<HangfireJob>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

using (var serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
{
    var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    
    context.Database.OpenConnection();
    ((NpgsqlConnection)context.Database.GetDbConnection()).ReloadTypes();
    await context.Database.CloseConnectionAsync();
}

app.MapGet(
    "/user",
    async (Guid userId, IUserService userService, CancellationToken cancellationToken) => await userService.GetUser(userId, cancellationToken)).WithOpenApi();

app.MapPost(
    "/user",
    async (IUserService userService, CancellationToken cancellationToken) =>
        {
            await userService.CreateUser(cancellationToken);
        });

app.UseHangfireDashboard();

app.StartJobs();

app.Run();