using ControleDespesas.Models;
using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public partial class LancamentosPage : ContentPage
{
    private readonly ListaViewModel<Lancamento> vm = new();
    private bool pronto;
    public LancamentosPage()
    {
        InitializeComponent(); Title = "Lançamentos"; BindingContext = vm;
        pkTipo.ItemsSource = new[] { "Todos os tipos", "Receitas", "Despesas" };
        pkPeriodo.ItemsSource = new[] { "Todo período", "Este mês", "Mês anterior" };
        pkSituacao.ItemsSource = new[] { "Todas as situações", "Efetivados", "Pendentes" };
        pkTipo.SelectedIndex = pkPeriodo.SelectedIndex = pkSituacao.SelectedIndex = 0;
        pronto = true;
    }
    private async Task Atualizar() { await vm.Carregar(); AplicarFiltros(); }
    private void AplicarFiltros()
    {
        if (!pronto) return;
        var mes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        vm.Filtrar(txBusca.Text ?? "", x =>
            (pkTipo.SelectedIndex != 1 || x.Receita) && (pkTipo.SelectedIndex != 2 || !x.Receita) &&
            (pkSituacao.SelectedIndex != 1 || x.Pago) && (pkSituacao.SelectedIndex != 2 || !x.Pago) &&
            (pkPeriodo.SelectedIndex != 1 || (x.Data >= mes && x.Data < mes.AddMonths(1))) &&
            (pkPeriodo.SelectedIndex != 2 || (x.Data >= mes.AddMonths(-1) && x.Data < mes)));
    }
    private void Filtro_Changed(object sender, EventArgs e) => AplicarFiltros();
    private void Limpar_Clicked(object sender, EventArgs e)
    { txBusca.Text = ""; pkTipo.SelectedIndex = pkPeriodo.SelectedIndex = pkSituacao.SelectedIndex = 0; AplicarFiltros(); }
    protected override async void OnAppearing() { base.OnAppearing(); await Atualizar(); }
    private void Buscar_TextChanged(object sender, TextChangedEventArgs e) => AplicarFiltros();
    private async void Novo_Clicked(object sender, EventArgs e) => await Abrir(new Lancamento());
    private async void Outro_Clicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
    private async void Selecionar_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Lancamento item) return;
        lista.SelectedItem = null;
        var opcao = await DisplayActionSheetAsync(item.Nome, "Cancelar", "Excluir", "Editar", item.Pago ? "Marcar como pendente" : "Marcar como efetuado");
        if (opcao == "Marcar como pendente" || opcao == "Marcar como efetuado")
        { item.Pago = !item.Pago; await vm.Salvar(item); Aviso.Mostrar("Situação atualizada"); await Atualizar(); }
        if (opcao == "Editar") await Abrir(item);
        if (opcao == "Excluir" && await DisplayAlertAsync("Excluir", "Confirma a exclusão?", "Sim", "Não"))
        {
            if (await vm.Excluir(item)) Aviso.Mostrar("Registro excluído");
            else await DisplayAlertAsync("Atenção", "Registro utilizado em um lançamento.", "OK");
            await Atualizar();
        }
    }
    private async Task Abrir(Lancamento item)
    {
        var pagina = new LancamentoPage(item);
        pagina.Salvou += async (s,e) => await Atualizar();
        await Navigation.PushModalAsync(pagina);
    }
}