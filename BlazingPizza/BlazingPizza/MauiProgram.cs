using BlazingPizza.Services;
using BlazingPizza.Shared.Services;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace BlazingPizza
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
                });

            // Add device-specific services used by the BlazingPizza.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            //builder.Services.AddScoped<OrderState>();

            // Register HttpClient for dependency injection
            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7152/")
            });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
