using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    private readonly SQLiteDatabaseHelper _database;

    public ListaProduto(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarProdutos();
    }

    private async Task CarregarProdutos()
    {
        listaProdutos.ItemsSource = await _database.GetAll();
    }

    private async void BtnNovoProduto_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new NovoProduto(_database));
    }

    private async void BtnEditar_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Produto produto)
        {
            await Navigation.PushAsync(
                new NovoProduto(_database, produto));
        }
    }

    private async void BtnExcluir_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is Produto produto)
        {
            bool confirmar = await DisplayAlert(
                "Excluir",
                $"Deseja excluir {produto.Descricao}?",
                "Sim",
                "Não");

            if (confirmar)
            {
                await _database.Delete(produto.Id);
                await CarregarProdutos();
            }
        }
    }

    private async void TxtBusca_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            await CarregarProdutos();
        }
        else
        {
            listaProdutos.ItemsSource =
                await _database.Search(e.NewTextValue);
        }
    }
}