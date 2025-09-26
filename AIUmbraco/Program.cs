using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Configure Umbraco
builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddComposers()
    .Build();

var app = builder.Build();

// Get the web root path
var webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

// Configure static file serving from wwwroot
app.UseStaticFiles();

// Configure static file serving from App_Plugins with a custom request path
var appPluginsPath = Path.Combine(webRootPath, "App_Plugins");
if (Directory.Exists(appPluginsPath))
{
    var fileProvider = new PhysicalFileProvider(appPluginsPath);
    var requestPath = "/App_Plugins";
    
    // Serve files from App_Plugins
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = fileProvider,
        RequestPath = requestPath
    });

    // Enable directory browsing for debugging (optional, can be removed in production)
    if (app.Environment.IsDevelopment())
    {
        app.UseDirectoryBrowser(new DirectoryBrowserOptions
        {
            FileProvider = fileProvider,
            RequestPath = requestPath
        });
    }
}

await app.BootUmbracoAsync();

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseInstallerEndpoints();
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
