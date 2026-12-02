using ControleDespesas.Models;
using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public class CadastroPage<T> : ContentPage where T : IRegistro, new()
{
    public event EventHandler? Salvou;
    private readonly T item;
    private readonly ListaViewModel<T> vm = new();
    private readonly Entry txNome = new() { Placeholder = "Nome" };
    private readonly CheckBox ckAtiva = new();
    public CadastroPage(T registro, string titulo)
    {
        item = registro;
        txNome.Text = item.Nome;
        ckAtiva.IsChecked = item is Categoria c ? c.Ativa : ((FormaPagamento)(object)item).Ativa;
        var salvar = new Button { Text = "Salvar" };
        salvar.Clicked += Salvar_Clicked;
        var cancelar = new Button { Text = "Voltar sem salvar", BackgroundColor = Color.FromArgb("#60786D") };
        cancelar.Clicked += async (s,e) => await Navigation.PopModalAsync();
        Content = new VerticalStackLayout { Padding = 24, Spacing = 15, Children = {
            new Label { Text = (item.Id == 0 ? "Novo - " : "Editar - ") + titulo, FontSize = 24, FontAttributes = FontAttributes.Bold },
            new Label { Text = "Nome" }, txNome,
            new HorizontalStackLayout { Children = { ckAtiva, new Label { Text = "Ativa", VerticalOptions = LayoutOptions.Center } } }, salvar, cancelar } };
    }
    private async void Salvar_Clicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txNome.Text)) { await DisplayAlertAsync("Atenção", "Informe o nome.", "OK"); return; }
        item.Nome = txNome.Text.Trim();
        if (item is Categoria c) c.Ativa = ckAtiva.IsChecked;
        else ((FormaPagamento)(object)item).Ativa = ckAtiva.IsChecked;
        await vm.Salvar(item); Aviso.Mostrar("Registro salvo");
        await Navigation.PopModalAsync(); Salvou?.Invoke(this, EventArgs.Empty);
    }
}