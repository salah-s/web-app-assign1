using WebApplication1.Interfaces;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// --- ALL REGISTRATIONS MUST GO HERE (Before builder.Build) ---
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IProductService, ProductService>();

// Comment this out until you actually create the User files
// builder.Services.AddScoped<IUserService, UserService>(); 
// -------------------------------------------------------------

var app = builder.Build(); // <--- THIS LOCKS THE SERVICES

// Everything below here is for Middleware/Routing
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