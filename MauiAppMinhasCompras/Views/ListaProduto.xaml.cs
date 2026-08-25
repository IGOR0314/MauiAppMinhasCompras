using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    private readonly SQLiteDatabaseHelper _database;

    private readonly ObservableCollection<Produto> lista =
        new ObservableCollection<Produto>();

    public ListaProduto(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;

        lst_produtos.ItemsSource = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarProdutos();
    }

    private async Task CarregarProdutos()
    {
        lista.Clear();

        List<Produto> produtos =
            await _database.GetAll();

        foreach (Produto produto in produtos)
        {
            lista.Add(produto);
        }
    }

    private async void BtnNovoProduto_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new NovoProduto(_database));
    }

    private async void BtnEditar_Clicked(
        object sender,
        EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is Produto produto)
        {
            await Navigation.PushAsync(
                new NovoProduto(_database, produto));
        }
    }

    private async void BtnExcluir_Clicked(
        object sender,
        EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is Produto produto)
        {
            bool resposta = await DisplayAlert(
                "Excluir produto",
                $"Deseja excluir o produto {produto.Descricao}?",
                "Sim",
                "Não");

            if (resposta)
            {
                await _database.Delete(produto);

                lista.Remove(produto);

                await DisplayAlert(
                    "Sucesso",
                    "Produto excluído com sucesso!",
                    "OK");
            }
        }
    }

    private async void txt_search_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string textoBusca = e.NewTextValue ?? "";

        lista.Clear();

        List<Produto> produtos =
            await _database.Search(textoBusca);

        foreach (Produto produto in produtos)
        {
            lista.Add(produto);
        }
    }

    private async void ToolbarItem_Clicked_1(
        object sender,
        EventArgs e)
    {
        double soma = lista.Sum(i => i.Total);

        string msg = $"O total é {soma:C}";

        await DisplayAlert(
            "Total dos Produtos",
            msg,
            "OK");
    }
}