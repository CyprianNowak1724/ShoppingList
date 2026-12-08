using CommunityToolkit.Maui;

namespace ShoppingList;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.UseMauiCommunityToolkit();

        return builder.Build();
    }
}
