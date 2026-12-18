using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Multa
{
    public int Id { get; }
    public Membro Membro { get; }
    public Emprestimo Emprestimo { get; }
    public decimal Valor { get; }
    public SituacaoMulta Situacao { get; private set; }

    public Multa(int id, Membro membro, Emprestimo emprestimo, decimal valor)
    {
        if (valor <= 0m)
            throw new RegraBibliotecaException("Valor da multa deve ser maior que zero.");
        Id = id;
        Membro = membro ?? throw new RegraBibliotecaException("Membro obrigatorio.");
        Emprestimo = emprestimo ?? throw new RegraBibliotecaException("Emprestimo obrigatorio.");
        Valor = valor;
        Situacao = SituacaoMulta.Pendente;
    }

    public static decimal Calcular(int diasAtraso, decimal valorDiario) =>
        Math.Max(0, diasAtraso) * valorDiario;

    public void RegistrarPagamento() => Situacao = SituacaoMulta.Paga;

    public override string ToString() =>
        $"Multa #{Id} | {Membro.Nome} | Emprestimo #{Emprestimo.Id} | R$ {Valor:F2} | {Situacao}";
}
