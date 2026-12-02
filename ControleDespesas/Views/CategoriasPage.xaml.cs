using ControleDespesas.Models;
using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public partial class CategoriasPage : ContentPage
{
    private readonly ListaViewModel<Categoria> vm = new();
    public CategoriasPage() { InitializeComponent(); Title = "Categorias"; BindingContext = vm; }
    protected override async void OnAppearing() { base.OnAppearing(); await vm.Carregar(txBusca.Text ?? ""); }
    private void Buscar_TextChanged(object sender, TextChangedEventArgs e) => vm.Filtrar(e.NewTextValue ?? "");
    private async void Novo_Clicked(object sender, EventArgs e) => await Abrir(new Categoria());
    private async void Outro_Clicked(object sender, EventArgs e) => await vm.Carregar(txBusca.Text ?? "");
    private async void Selecionar_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Categoria item) return;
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
    private async Task Abrir(Categoria item)
    {
        var pagina = new CadastroPage<Categoria>(item, "Categorias");
        pagina.Salvou += async (s,e) => await vm.Carregar(txBusca.Text ?? "");
        await Navigation.PushModalAsync(pagina);
    }
}