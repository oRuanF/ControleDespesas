using System.Globalization;
using ControleDespesas.Models;
using ControleDespesas.DAO;
using ControleDespesas.ViewModels;
namespace ControleDespesas.Views;
public partial class LancamentoPage : ContentPage
{
    public event EventHandler? Salvou;
    private readonly Lancamento item;
    private readonly ListaViewModel<Lancamento> vm = new();
    public LancamentoPage(Lancamento registro)
    {
        InitializeComponent(); item = registro;
        lbTitulo.Text = item.Id == 0 ? "Novo lançamento" : "Editar lançamento";
        txNome.Text = item.Nome; txValor.Text = item.Id == 0 ? "" : (item.ValorCentavos / 100m).ToString("F2", CultureInfo.GetCultureInfo("pt-BR"));
        dpData.Date = item.Data; rbReceita.IsChecked = item.Receita; rbDespesa.IsChecked = !item.Receita; ckPago.IsChecked = item.Pago;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var categorias = (await BancoDAO.Instancia.Listar<Categoria>()).Where(x => x.Ativa || x.Id == item.CategoriaId).ToList();
        var formas = (await BancoDAO.Instancia.Listar<FormaPagamento>()).Where(x => x.Ativa || x.Id == item.FormaPagamentoId).ToList();
        pkCategoria.ItemsSource = categorias; pkForma.ItemsSource = formas;
        pkCategoria.SelectedItem = categorias.FirstOrDefault(x => x.Id == item.CategoriaId);
        pkForma.SelectedItem = formas.FirstOrDefault(x => x.Id == item.FormaPagamentoId);
        btSalvar.IsEnabled = true;
    }
    private async void Salvar_Clicked(object sender, EventArgs e)
    {
        var texto = (txValor.Text ?? "").Trim().Replace(',', '.');
        if (string.IsNullOrWhiteSpace(txNome.Text) || !decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal valor) || valor < 0.01m || valor > 999999999m || pkCategoria.SelectedItem is not Categoria categoria || pkForma.SelectedItem is not FormaPagamento forma || dpData.Date is not DateTime data)
        { await DisplayAlertAsync("Atenção", "Informe descrição, valor positivo, data, categoria e forma de pagamento.", "OK"); return; }
        btSalvar.IsEnabled = false;
        item.Nome = txNome.Text.Trim(); item.ValorCentavos = (long)Math.Round(valor * 100m, MidpointRounding.AwayFromZero); item.Data = data;
        item.Receita = rbReceita.IsChecked; item.Pago = ckPago.IsChecked; item.CategoriaId = categoria.Id; item.FormaPagamentoId = forma.Id;
        await vm.Salvar(item); Aviso.Mostrar("Lançamento salvo"); await Navigation.PopModalAsync(); Salvou?.Invoke(this, EventArgs.Empty);
    }
    private async void Cancelar_Clicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
}