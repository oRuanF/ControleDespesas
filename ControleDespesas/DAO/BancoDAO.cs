using SQLite;
using ControleDespesas.Models;
namespace ControleDespesas.DAO;
public class BancoDAO
{
    public static BancoDAO Instancia { get; } = new();
    private readonly SQLiteAsyncConnection db;
    private readonly Task inicio;
    private BancoDAO()
    {
        db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "despesas.db3"));
        inicio = Inicializar();
    }
    private async Task Inicializar()
    {
        await db.CreateTableAsync<Categoria>();
        await db.CreateTableAsync<FormaPagamento>();
        await db.CreateTableAsync<Lancamento>();
        // Dados fictícios para demonstrar o aplicativo em uma instalação nova.
        // Não repõe registros que o usuário excluir posteriormente.
        if (!Preferences.Default.Get("exemplos_inicializados", false))
        {
            await db.RunInTransactionAsync(conexao =>
            {
                if (conexao.Table<Categoria>().Count() != 0 ||
                    conexao.Table<FormaPagamento>().Count() != 0 ||
                    conexao.Table<Lancamento>().Count() != 0) return;
                var categorias = new[] { "Alimentação", "Transporte", "Lazer", "Salário", "Educação", "Moradia", "Saúde" }
                    .Select(nome => new Categoria { Nome = nome }).ToArray();
                var formas = new[] { "PIX", "Cartão de crédito", "Cartão de débito", "Dinheiro", "Transferência" }
                    .Select(nome => new FormaPagamento { Nome = nome }).ToArray();
                foreach (var categoria in categorias) conexao.Insert(categoria);
                foreach (var forma in formas) conexao.Insert(forma);
                void Exemplo(string nome, long centavos, int categoria, int forma, bool receita, bool pago, int dia)
                {
                    conexao.Insert(new Lancamento { Nome = nome, ValorCentavos = centavos,
                        CategoriaId = categorias[categoria].Id, FormaPagamentoId = formas[forma].Id,
                        Receita = receita, Pago = pago, Data = new DateTime(DateTime.Today.Year, DateTime.Today.Month, Math.Min(dia, DateTime.Today.Day)) });
                }
                Exemplo("Salário mensal", 350000, 3, 4, true, true, 5);
                Exemplo("Supermercado", 45000, 0, 2, false, true, 7);
                Exemplo("Combustível", 25000, 1, 0, false, true, 8);
                Exemplo("Restaurante", 8000, 2, 1, false, true, 10);
                Exemplo("Mensalidade faculdade", 65000, 4, 0, false, false, 15);
                Exemplo("Internet residencial", 12000, 5, 0, false, true, 12);
            });
            Preferences.Default.Set("exemplos_inicializados", true);
        }
    }
    public async Task<List<T>> Listar<T>() where T : IRegistro, new()
    { await inicio; return (await db.Table<T>().ToListAsync()).OrderBy(x => x.Nome).ToList(); }
    public async Task Salvar<T>(T item) where T : IRegistro
    { await inicio; if (item.Id == 0) await db.InsertAsync(item); else await db.UpdateAsync(item); }
    public async Task<bool> Excluir<T>(T item) where T : IRegistro
    {
        await inicio;
        if (item is Categoria && await db.Table<Lancamento>().Where(x => x.CategoriaId == item.Id).CountAsync() > 0) return false;
        if (item is FormaPagamento && await db.Table<Lancamento>().Where(x => x.FormaPagamentoId == item.Id).CountAsync() > 0) return false;
        await db.DeleteAsync(item); return true;
    }
}