using ShoppingList.Services;

namespace ShoppingList;

public partial class App : Application
{
    public App()
    {
        DataStore.Load();
        InitializeComponent();

        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new AppShell());
    }
}
