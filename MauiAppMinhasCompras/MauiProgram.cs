using Microsoft.Extensions.Logging;
using MauiAppMinhasCompras.Helpers;

namespace MauiAppMinhasCompras
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "MinhasCompras.db3");

            builder.Services.AddSingleton<SQLiteDatabaseHelper>(
                new SQLiteDatabaseHelper(dbPath));

            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}