using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Views;

namespace MauiAppMinhasCompras;

public partial class MainPage : ContentPage
{
    private readonly SQLiteDatabaseHelper _database;

    public MainPage(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;
    }

    private async void BtnNovoProduto_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new NovoProduto(_database));
    }

    private async void BtnAbrirLista_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new ListaProduto(_database));
    }
}