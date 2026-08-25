using MauiAppMinhasCompras.Helpers;

namespace MauiAppMinhasCompras;

public partial class App : Application
{
    private readonly SQLiteDatabaseHelper _database;

    public App(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        return new Window(
            new NavigationPage(
                new MainPage(_database)));
    }
}