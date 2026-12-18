using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Emprestimo
{
    public const int PrazoPadraoDias = 14;

    public int Id { get; }
    public Exemplar Exemplar { get; }
    public Membro Membro { get; }
    public DateTime DataRetirada { get; }
    public DateTime PrazoDevolucao { get; }
    public DateTime? DataDevolucaoEfetiva { get; private set; }

    public Emprestimo(int id, Exemplar exemplar, Membro membro, DateTime dataRetirada)
    {
        Id = id;
        Exemplar = exemplar ?? throw new RegraBibliotecaException("Exemplar obrigatorio.");
        Membro = membro ?? throw new RegraBibliotecaException("Membro obrigatorio.");
        DataRetirada = dataRetirada;
        PrazoDevolucao = dataRetirada.AddDays(PrazoPadraoDias);
    }

    public bool EstaAtivo() => DataDevolucaoEfetiva is null;

    public int Encerrar(DateTime dataDevolucao)
    {
        if (!EstaAtivo())
            throw new RegraBibliotecaException($"Emprestimo #{Id} ja encerrado.");
        if (dataDevolucao < DataRetirada)
            throw new RegraBibliotecaException("Data de devolucao anterior a retirada.");
        DataDevolucaoEfetiva = dataDevolucao;
        int diasAtraso = (dataDevolucao.Date - PrazoDevolucao.Date).Days;
        return Math.Max(0, diasAtraso);
    }

    public override string ToString() =>
        $"Emprestimo #{Id} | {Exemplar.CodigoPatrimonio} -> {Membro.Nome} | Prazo: {PrazoDevolucao:yyyy-MM-dd} | Ativo: {EstaAtivo()}";
}
