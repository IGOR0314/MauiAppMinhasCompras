using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class RelatorioCategoria : ContentPage
{
    private readonly SQLiteDatabaseHelper _database;

    public RelatorioCategoria(SQLiteDatabaseHelper database)
    {
        InitializeComponent();

        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarRelatorio();
    }

    private async Task CarregarRelatorio()
    {
        try
        {
            layoutRelatorio.Clear();

            List<Produto> produtos =
                await _database.GetAll();

            var grupos =
                produtos
                .GroupBy(p => string.IsNullOrWhiteSpace(p.Categoria)
                    ? "Sem categoria"
                    : p.Categoria)
                .OrderBy(g => g.Key);

            double totalGeral = 0;

            foreach (var grupo in grupos)
            {
                double totalCategoria =
                    grupo.Sum(p => p.Total);

                totalGeral += totalCategoria;

                Label labelCategoria = new Label
                {
                    Text = $"{grupo.Key}: {totalCategoria:C}",
                    FontSize = 18
                };

                layoutRelatorio.Children.Add(labelCategoria);
            }

            Label linhaTotal = new Label
            {
                Text = $"Total geral: {totalGeral:C}",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold
            };

            layoutRelatorio.Children.Add(linhaTotal);
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops",
                "Não foi possível gerar o relatório:\n\n" + ex.Message,
                "OK");
        }
    }

    private async void BtnVoltar_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PopAsync();
    }
}