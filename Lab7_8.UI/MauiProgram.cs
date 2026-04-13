using CommunityToolkit.Maui;
using Lab7_8.Application;
using Lab7_8.Persistence;
using Lab7_8.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Lab7_8.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        string settingsStream = "Lab7_8.UI.appsettings.json";

        var builder = MauiApp.CreateBuilder();

        var a = Assembly.GetExecutingAssembly();
        using var stream = a.GetManifestResourceStream(settingsStream);
        if (stream != null) builder.Configuration.AddJsonStream(stream);

        var connStr = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source={0}Cars.db";
        string dataDirectory = FileSystem.Current.AppDataDirectory + "/";
        connStr = String.Format(connStr, dataDirectory);

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connStr).Options;

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services
            .AddApplication()
            .AddPersistence(options)
            .RegisterPages()
            .RegisterViewModels();

        DbInitializer.Initialize(builder.Services.BuildServiceProvider()).Wait();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}