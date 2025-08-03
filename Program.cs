
using Admin_Panal.BL;
using Admin_Panal.Model;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

//  ”ÃÌ· DbContext
builder.Services.AddDbContext<ConfigContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ClsCustomer>();
builder.Services.AddScoped<ClsEmployees>();

builder.Services.AddScoped<ConfigContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "employees",
    pattern: "{controller=Employees}/{action=Staff}/{id?}");


app.MapControllerRoute(
    name: "expenses",
    pattern: "{controller=Expenses}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "reports",
    pattern: "{controller=Reports}/{action=Summary}/{id?}");

app.Run();
