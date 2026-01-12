using MantananceAppV1.Data;
using MantananceAppV1.Services.AccountServices;
using MantananceAppV1.Services.GalleryServices;
using MantananceAppV1.Services.RoleServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Add DbContext Configration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add Identity Configration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
options =>
{
    // playing With password Resitictions 
    options.Password.RequiredLength = 4;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
}
).AddEntityFrameworkStores<ApplicationDbContext>(); // To Get Objects From Our DbContext

builder.Services.AddScoped<IAccountServices, AccountServices>();
builder.Services.AddScoped<IGalleryServices, GalleryServices>();
builder.Services.AddScoped<IUserRoleService, UserRoleService>();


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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
