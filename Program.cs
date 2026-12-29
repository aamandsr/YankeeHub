using Microsoft.EntityFrameworkCore;
using YankeeHub.Data;
using YankeeHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<YankeeHubContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("MySql")
        ?? throw new InvalidOperationException("Connection string 'MySql' is not configured.")));
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<OrdemDeServicoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
