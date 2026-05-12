using Microsoft.EntityFrameworkCore;
using MyProject.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddControllersWithViews();

//Web Api
//builder.Services.AddControllers();

//還XML格式(少用)
//builder.Services.AddControllers(options =>
//  options.RespectBrowserAcceptHeader = true)
//    .AddXmlSerializerFormatters();

//註冊Fetch呼叫Web Api，先註解上段
builder.Services.AddControllersWithViews();

//session
builder.Services.AddSession();

builder.Services.AddDbContext<MyProjectContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();


//app.UseHttpsRedirection();
//app.UseRouting();

//app.MapStaticAssets();

//使用Fetch呼叫Web Api，先註解上段
// 對應靜態資產
app.MapStaticAssets();

// 對應預設Controller路由，它會去尋找Controller上的[Route("api/...")]
//app.MapDefaultControllerRoute()
//    .WithStaticAssets();
// 對應areas路由
app.MapControllerRoute("areas",
          "{area:exists}/{controller=Home}/{action=Index}/{id?}");

//Use session
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
