
using EagleEyeTechnology.DAO;
using EagleEyeTechnology.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// ? Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PrimaryConnnection")));

// ? Session & MVC
builder.Services.AddSession();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// ? EmailService
builder.Services.AddScoped<EmailService>();
builder.Services.AddTransient<EmailService>();


var app = builder.Build();

// ? Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
