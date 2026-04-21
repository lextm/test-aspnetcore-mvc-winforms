using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

namespace test_aspnetcore_mvc_winforms;

public static class ServerControlFormFactory
{
    public static ServerControlForm Create()
    {
        var builder = WebApplication.CreateBuilder();

        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();

        var assemblyName = typeof(ServerControlFormFactory).Assembly.GetName().Name
            ?? "test-aspnetcore-mvc-winforms";
        var staticAssetsManifestPath = Path.Combine(
            AppContext.BaseDirectory,
            $"{assemblyName}.staticwebassets.endpoints.json");

        app.MapStaticAssets(staticAssetsManifestPath);
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        var form = new ServerControlForm();
        form.SetWebApplication(app);
        return form;
    }
}
