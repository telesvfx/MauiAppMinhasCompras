using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    // Coleção ligada à interface (ObservableCollection atualiza UI automaticamente)
    public ObservableCollection<Produto> Produtos { get; set; } = new ObservableCollection<Produto>();

    public ListaProduto()
    {
        InitializeComponent();

        // Define o binding para usar a própria página como BindingContext
        BindingContext = this;
    }

    // Quando a página aparece (incl. quando voltamos de outra tela), recarregamos os dados
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarProdutosAsync();
    }

    // Carrega todos os produtos do banco e atualiza a ObservableCollection
    private async Task CarregarProdutosAsync()
    {
        try
        {
            var todosProdutos = await App.Db.GetAll();
            Produtos.Clear();
            foreach (var p in todosProdutos)
                Produtos.Add(p);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    // Abre a tela de NovoProduto (botão da toolbar)
    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new Views.NovoProduto());
            // Quando voltar, OnAppearing será chamado e recarregará a lista
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    // Busca dinâmica: filtra a lista conforme o usuário digita
    private async void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            string searchText = e.NewTextValue?.Trim().ToLower() ?? string.Empty;

            // Pega todos os produtos do banco (poderia ser otimizado para query no DB)
            var todosProdutos = await App.Db.GetAll();

            var filtrados = todosProdutos
                .Where(p => !string.IsNullOrEmpty(p.Descricao) &&
                            p.Descricao.ToLower().Contains(searchText))
                .ToList();

            Produtos.Clear();
            foreach (var p in filtrados)
                Produtos.Add(p);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    // Tap no item: abre tela de edição (passando o produto)
    private async void ListaProdutos_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e == null || e.Item == null) return;

        var produto = e.Item as Produto;
        if (produto == null) return;

        try
        {
            await Navigation.PushAsync(new Views.EditarProduto(produto));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }

        // "Desselciona" o item
        ((ListView)sender).SelectedItem = null;
    }

    // Context action: Editar (menu da célula)
    private async void EditarMenu_Clicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var produto = menuItem?.CommandParameter as Produto;
        if (produto == null) return;

        try
        {
            await Navigation.PushAsync(new Views.EditarProduto(produto));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    // Context action: Deletar (menu da célula)
    private async void DeletarMenu_Clicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuItem;
        var produto = menuItem?.CommandParameter as Produto;
        if (produto == null) return;

        bool confirm = await DisplayAlert("Confirmar", $"Excluir '{produto.Descricao}'?", "Sim", "Não");
        if (!confirm) return;

        try
        {
            await App.Db.Delete(produto.Id);
            Produtos.Remove(produto);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
