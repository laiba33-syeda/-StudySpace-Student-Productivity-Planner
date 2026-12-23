using Microsoft.EntityFrameworkCore;
using StudentProductivityPlanner.Data;

using StudentProductivityPlanner.Components;





var builder = WebApplication.CreateBuilder(args);
// SQL Server Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddScoped<
    StudentProductivityPlanner.Services.TaskService>();
builder.Services.AddScoped<
    StudentProductivityPlanner.Services.PlannerService>();


builder.Services.AddScoped<
    StudentProductivityPlanner.Services.StudySessionService>();


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
