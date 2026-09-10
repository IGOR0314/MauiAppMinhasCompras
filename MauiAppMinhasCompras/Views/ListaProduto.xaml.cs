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

        pckFiltroCategoria.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarProdutos();
    }

    private async Task CarregarProdutos()
    {
        try
        {
            lista.Clear();

            List<Produto> produtos =
                await _database.GetAll();

            foreach (Produto produto in produtos)
            {
                lista.Add(produto);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível carregar os produtos:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void BtnNovoProduto_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(
                new NovoProduto(_database));
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível abrir a tela de novo produto:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void BtnEditar_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            if (sender is Button button &&
                button.BindingContext is Produto produto)
            {
                await Navigation.PushAsync(
                    new NovoProduto(_database, produto));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível editar o produto:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void BtnExcluir_Clicked(
        object sender,
        EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível excluir o produto:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void txt_search_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível realizar a busca:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void PckFiltroCategoria_SelectedIndexChanged(
        object sender,
        EventArgs e)
    {
        try
        {
            if (pckFiltroCategoria.SelectedItem == null)
            {
                return;
            }

            string categoria =
                pckFiltroCategoria.SelectedItem.ToString();

            List<Produto> produtos =
                await _database.GetAll();

            lista.Clear();

            if (categoria == "Todas")
            {
                foreach (Produto produto in produtos)
                {
                    lista.Add(produto);
                }

                return;
            }

            foreach (Produto produto in produtos)
            {
                if (produto.Categoria == categoria)
                {
                    lista.Add(produto);
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível filtrar os produtos:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void ToolbarItem_Clicked_1(
        object sender,
        EventArgs e)
    {
        try
        {
            double soma = lista.Sum(i => i.Total);

            string msg = $"O total é {soma:C}";

            await DisplayAlert(
                "Total dos Produtos",
                msg,
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível calcular o total:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void ToolbarItem_Relatorio_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(
                new RelatorioCategoria(_database));
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível abrir o relatório:\n\n" + ex.Message,
                "OK");
        }
    }
}