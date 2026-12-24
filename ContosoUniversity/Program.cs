using ContosoUniversity.DAL;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// ASP.NET used App_Data as the |DataDirectory| of the LocalDB connection factory; keep that location.
var appDataPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(appDataPath);
AppDomain.CurrentDomain.SetData("DataDirectory", appDataPath);

builder.Services.AddControllersWithViews();
builder.Services.AddApplicationInsightsTelemetry();

// Entity Framework 6 context, one per request (the old controllers each created and disposed their own).
// ConnectionStrings:SchoolContext is optional; when it is empty EF6 uses the convention connection
// (LocalDB, database "ContosoUniversity.DAL.SchoolContext") set in SchoolConfiguration.
var schoolConnection = builder.Configuration.GetConnectionString("SchoolContext");
builder.Services.AddScoped(_ => string.IsNullOrWhiteSpace(schoolConnection)
    ? new SchoolContext()
    : new SchoolContext(schoolConnection));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
