using ControleDespesas.DAO;
using ControleDespesas.Models;
namespace ControleDespesas.ViewModels;
public class ResumoViewModel
{
    public decimal Receitas { get; private set; }
    public decimal Despesas { get; private set; }
    public decimal Saldo => Receitas - Despesas;
    public decimal Pendentes { get; private set; }
    public List<string> PorCategoria { get; private set; } = new();
    public decimal SaldoPrevisto { get; private set; }
    public async Task Carregar()
    {
        var lista = await BancoDAO.Instancia.Listar<Lancamento>();
        var categorias = await BancoDAO.Instancia.Listar<Categoria>();
        PorCategoria = lista.Where(x => !x.Receita).GroupBy(x => x.CategoriaId)
            .OrderByDescending(g => g.Sum(x => x.ValorCentavos))
            .Select(g => $"{categorias.FirstOrDefault(c => c.Id == g.Key)?.Nome ?? "Sem categoria"}: R$ {g.Sum(x => x.ValorCentavos) / 100m:N2}").ToList();
        SaldoPrevisto = lista.Sum(x => x.Receita ? x.ValorCentavos : -x.ValorCentavos) / 100m;
        Receitas = lista.Where(x => x.Receita && x.Pago).Sum(x => x.ValorCentavos) / 100m;
        Despesas = lista.Where(x => !x.Receita && x.Pago).Sum(x => x.ValorCentavos) / 100m;
        Pendentes = lista.Where(x => !x.Receita && !x.Pago).Sum(x => x.ValorCentavos) / 100m;
    }
}