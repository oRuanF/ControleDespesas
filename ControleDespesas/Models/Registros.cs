using SQLite;
namespace ControleDespesas.Models;
public interface IRegistro { int Id { get; set; } string Nome { get; set; } }
public class Categoria : IRegistro
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Nome { get; set; } = "";
    public bool Ativa { get; set; } = true;
    [Ignore] public string Situacao => Ativa ? "Ativa" : "Inativa";
}
public class FormaPagamento : IRegistro
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Nome { get; set; } = "";
    public bool Ativa { get; set; } = true;
    [Ignore] public string Situacao => Ativa ? "Ativa" : "Inativa";
}
public class Lancamento : IRegistro
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Nome { get; set; } = "";
    public long ValorCentavos { get; set; }
    public DateTime Data { get; set; } = DateTime.Today;
    public bool Receita { get; set; }
    public bool Pago { get; set; }
    [Indexed] public int CategoriaId { get; set; }
    [Indexed] public int FormaPagamentoId { get; set; }
    [Ignore] public Color CorTipo => Color.FromArgb(Receita ? "#23634B" : "#AD4545");
    [Ignore] public string Detalhes => $"{(Receita ? "Receita" : "Despesa")} | R$ {ValorCentavos / 100m:N2} | {Data:dd/MM/yyyy} | {(Pago ? "Efetivado" : "Pendente")}";
}