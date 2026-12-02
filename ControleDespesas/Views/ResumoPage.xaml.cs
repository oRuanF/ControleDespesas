using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public partial class ResumoPage : ContentPage
{
    private readonly ResumoViewModel vm = new();
    public ResumoPage() { InitializeComponent(); Title = "Resumo"; }
    protected override async void OnAppearing() { base.OnAppearing(); await Atualizar(); }
    private async Task Atualizar()
    {
        await vm.Carregar();
        lbReceitas.Text = $"R$ {vm.Receitas:N2}"; lbDespesas.Text = $"R$ {vm.Despesas:N2}";
        lbPrevisto.Text = $"R$ {vm.SaldoPrevisto:N2}";
        lbCategorias.Text = vm.PorCategoria.Count == 0 ? "Nenhuma despesa cadastrada." : string.Join("\n", vm.PorCategoria);
        lbSaldo.Text = $"R$ {vm.Saldo:N2}"; lbPendentes.Text = $"R$ {vm.Pendentes:N2}";
    }
    private async void Atualizar_Clicked(object sender, EventArgs e) => await Atualizar();
    private async void Voltar_Clicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
}