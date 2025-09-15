using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class EditarProduto : ContentPage
{
    private Produto _produto;

    // Construtor padrão (necessário para o XAML)
    public EditarProduto()
    {
        InitializeComponent();
    }

    // Construtor que recebe o produto a ser editado
    public EditarProduto(Produto produto) : this()
    {
        _produto = produto ?? new Produto();

        // Preenche os campos da UI com os dados do produto
        descricaoEntry.Text = _produto.Descricao;
        quantidadeEntry.Text = _produto.Quantidade.ToString();
        precoEntry.Text = _produto.Preco.ToString();
    }

    // Botão Salvar
    private async void Salvar_Clicked(object sender, EventArgs e)
    {
        // Atualiza os dados do produto com o que foi digitado
        _produto.Descricao = descricaoEntry.Text ?? string.Empty;

        if (double.TryParse(quantidadeEntry.Text, out double q))
            _produto.Quantidade = q;

        if (double.TryParse(precoEntry.Text, out double p))
            _produto.Preco = p;

        try
        {
            // Atualiza o produto no banco de dados
            await App.Db.Update(_produto);

            // Volta para a lista de produtos
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
