using maui_crud_app.Services;
using maui_crud_app.ViewModels;

namespace maui_crud_app;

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

        // nuestros servicios
        builder.Services.AddSingleton<ContactDatabase>();
        builder.Services.AddSingleton<DiegoFlores23020026VM>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
