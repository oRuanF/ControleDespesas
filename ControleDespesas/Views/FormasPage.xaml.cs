using ControleDespesas.Models;
using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public partial class FormasPage : ContentPage
{
    private readonly ListaViewModel<FormaPagamento> vm = new();
    public FormasPage() { InitializeComponent(); Title = "Formas de pagamento"; BindingContext = vm; }
    protected override async void OnAppearing() { base.OnAppearing(); await vm.Carregar(txBusca.Text ?? ""); }
    private void Buscar_TextChanged(object sender, TextChangedEventArgs e) => vm.Filtrar(e.NewTextValue ?? "");
    private async void Novo_Clicked(object sender, EventArgs e) => await Abrir(new FormaPagamento());
    private async void Outro_Clicked(object sender, EventArgs e) => await vm.Carregar(txBusca.Text ?? "");
    private async void Selecionar_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not FormaPagamento item) return;
        lista.SelectedItem = null;
        var opcao = await DisplayActionSheetAsync(item.Nome, "Cancelar", "Excluir", "Editar");
        if (opcao == "Editar") await Abrir(item);
        if (opcao == "Excluir" && await DisplayAlertAsync("Excluir", "Confirma a exclusão?", "Sim", "Não"))
        {
            if (await vm.Excluir(item)) Aviso.Mostrar("Registro excluído");
            else await DisplayAlertAsync("Atenção", "Registro utilizado em um lançamento.", "OK");
            await vm.Carregar(txBusca.Text ?? "");
        }
    }
    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1) await Navigation.PopToRootAsync();
        else if (Parent is NavigationPage nav && nav.Parent is FlyoutPage menu)
        { menu.Detail = new NavigationPage(new InicioPage()); menu.IsPresented = false; }
    }
    private async Task Abrir(FormaPagamento item)
    {
        var pagina = new CadastroPage<FormaPagamento>(item, "Formas de pagamento");
        pagina.Salvou += async (s,e) => await vm.Carregar(txBusca.Text ?? "");
        await Navigation.PushModalAsync(pagina);
    }
}