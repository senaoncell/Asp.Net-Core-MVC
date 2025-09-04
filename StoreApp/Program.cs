
using StoreApp.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

//APIs
builder.Services.AddControllers().AddApplicationPart(typeof(Presentation.AssemblyReference).Assembly);

builder.Services.AddControllersWithViews();

//Razor Pages
builder.Services.AddRazorPages();

//DBContext
builder.Services.ConfigureDbContext(builder.Configuration);

//Identity
builder.Services.ConfigureIdentity();

//Session
builder.Services.ConfigureSession();

//Repositories
builder.Services.ConfigureRepositoryRegistration();

//Services
builder.Services.ConfigureServiceRegistration();

builder.Services.ConfigureRouting();

builder.Services.ConfigureApplicationCookie();

//AutoMapper
builder.Services.AddAutoMapper(typeof(Program)); 

var app = builder.Build();

app.UseStaticFiles();   //wwwwroot

app.UseSession();   //Session

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication(); //Authentication
app.UseAuthorization(); //Authorization

app.UseEndpoints(endpoints =>
{
    endpoints.MapAreaControllerRoute(
        name: "Admin",
        areaName: "Admin",
        pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}"
        );

    endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

    endpoints.MapRazorPages();  //Razor Pages

    endpoints.MapControllers(); //Web Api
});

app.ConfigureAndCheckMigration(); //Auto Migrate

app.ConfigureLocalization(); //Localization

app.ConfigureDefaultAdminUser();

app.Run();
