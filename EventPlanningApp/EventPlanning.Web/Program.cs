using Microsoft.EntityFrameworkCore;
using EventPlanning.DAL.DbContext;
using EventPlanning.DAL.Interfaces;
using EventPlanning.DAL.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register DbContext with SQLite
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("constr")));

// Register Repository
builder.Services.AddScoped<IRepository, EventRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Event}/{action=GetEventList}/{id?}");

app.Run();