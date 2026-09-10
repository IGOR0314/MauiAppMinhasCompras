using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class NovoProduto : ContentPage
{
    private readonly SQLiteDatabaseHelper _database;

    private Produto _produto;

    public NovoProduto(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;

        _produto = new Produto();
    }

    public NovoProduto(
        SQLiteDatabaseHelper database,
        Produto produto)
    {
        InitializeComponent();

        _database = database;

        _produto = produto;

        txtDescricao.Text = produto.Descricao;
        txtPreco.Text = produto.Preco.ToString();
        txtQuantidade.Text = produto.Quantidade.ToString();

        pckCategoria.SelectedItem = produto.Categoria;
    }

    private async void BtnSalvar_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                await DisplayAlert(
                    "Atenção",
                    "Informe a descrição do produto.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txtPreco.Text,
                    out double preco))
            {
                await DisplayAlert(
                    "Atenção",
                    "Informe um preço válido.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txtQuantidade.Text,
                    out double quantidade))
            {
                await DisplayAlert(
                    "Atenção",
                    "Informe uma quantidade válida.",
                    "OK");

                return;
            }

            if (pckCategoria.SelectedItem == null)
            {
                await DisplayAlert(
                    "Atenção",
                    "Selecione uma categoria.",
                    "OK");

                return;
            }

            _produto.Descricao = txtDescricao.Text;
            _produto.Preco = preco;
            _produto.Quantidade = quantidade;
            _produto.Categoria = pckCategoria.SelectedItem.ToString();

            if (_produto.Id == 0)
            {
                await _database.Insert(_produto);
            }
            else
            {
                await _database.Update(_produto);
            }

            await DisplayAlert(
                "Sucesso",
                "Produto salvo com sucesso!",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Ocorreu um erro ao salvar o produto:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void BtnCancelar_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Ocorreu um erro:\n\n" + ex.Message,
                "OK");
        }
    }
}