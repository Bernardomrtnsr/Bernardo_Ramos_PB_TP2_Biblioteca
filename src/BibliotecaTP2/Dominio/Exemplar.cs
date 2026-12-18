using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Exemplar
{
    public string CodigoPatrimonio { get; }
    public EstadoConservacao EstadoConservacao { get; private set; }
    public bool Disponivel { get; private set; }
    public bool EmprestimoAtivo { get; private set; }
    public Livro Livro { get; }

    public Exemplar(string codigoPatrimonio, EstadoConservacao estadoConservacao, Livro livro)
    {
        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
            throw new RegraBibliotecaException("Codigo de patrimonio e obrigatorio.");
        CodigoPatrimonio = codigoPatrimonio;
        EstadoConservacao = estadoConservacao;
        Livro = livro ?? throw new RegraBibliotecaException("Exemplar deve estar vinculado a um livro.");
        Disponivel = estadoConservacao != EstadoConservacao.Danificado;
        EmprestimoAtivo = false;
    }

    public bool PodeSerEmprestado() =>
        Disponivel && !EmprestimoAtivo && EstadoConservacao != EstadoConservacao.Danificado;

    public void MarcarEmprestado()
    {
        if (!PodeSerEmprestado())
            throw new RegraBibliotecaException($"Exemplar {CodigoPatrimonio} indisponivel ou danificado.");
        Disponivel = false;
        EmprestimoAtivo = true;
    }

    public void MarcarDevolvido()
    {
        EmprestimoAtivo = false;
        Disponivel = EstadoConservacao != EstadoConservacao.Danificado;
    }

    public void RegularizarConservacao(EstadoConservacao novoEstado)
    {
        EstadoConservacao = novoEstado;
        if (!EmprestimoAtivo)
            Disponivel = novoEstado != EstadoConservacao.Danificado;
    }

    public override string ToString() =>
        $"{CodigoPatrimonio} [{EstadoConservacao}, disp={Disponivel}, emp={EmprestimoAtivo}]";
}
