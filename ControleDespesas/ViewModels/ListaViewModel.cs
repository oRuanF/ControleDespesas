using System.Collections.ObjectModel;
using ControleDespesas.Models;
using ControleDespesas.DAO;
namespace ControleDespesas.ViewModels;
public class ListaViewModel<T> where T : IRegistro, new()
{
    private readonly BancoDAO dao = BancoDAO.Instancia;
    private List<T> dados = new();
    public ObservableCollection<T> Itens { get; } = new();
    public async Task Carregar(string filtro = "") { dados = await dao.Listar<T>(); Filtrar(filtro); }
    public void Filtrar(string filtro, Func<T, bool>? criterio = null)
    {
        Itens.Clear();
        foreach (var item in dados.Where(x => x.Nome.Contains(filtro ?? "", StringComparison.CurrentCultureIgnoreCase) && (criterio == null || criterio(x)))) Itens.Add(item);
    }
    public Task Salvar(T item) => dao.Salvar(item);
    public Task<bool> Excluir(T item) => dao.Excluir(item);
}