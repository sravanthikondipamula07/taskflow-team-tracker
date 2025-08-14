
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=taskflow.db"));
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var app = builder.Build(); app.UseSwagger(); app.UseSwaggerUI();

app.MapGet("/api/tasks", async (AppDb db, int page=1, int pageSize=20) =>
    await db.Tasks.OrderBy(t => t.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync());
app.MapPost("/api/tasks", async (AppDb db, TaskItem t) => { db.Tasks.Add(t); await db.SaveChangesAsync(); return Results.Created($"/api/tasks/{t.Id}", t); });
app.Run();

public class AppDb : DbContext { public AppDb(DbContextOptions<AppDb> o):base(o){} public DbSet<TaskItem> Tasks => Set<TaskItem>(); }
public class TaskItem { public int Id {get;set;} public string Title {get;set;} = ""; public bool Done {get;set;} }
