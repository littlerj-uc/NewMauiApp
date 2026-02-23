using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using NewMauiApp.Services;
using NewMauiApp.ViewModels;
using NewMauiApp.Views;

namespace NewMauiApp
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
                    // fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    // fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Services & DI
            builder.Services.AddSingleton<IRecipeService, RecipeService>();
            builder.Services.AddSingleton<RecipesViewModel>();

            builder.Services.AddSingleton<RecipesPage>();
            builder.Services.AddTransient<RecipeDetailsPage>();

            return builder.Build();
        }
    }
}
