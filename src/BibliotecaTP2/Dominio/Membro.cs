using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public abstract class Membro
{
    public string Nome { get; }
    public string Matricula { get; }
    public TipoMembro Tipo { get; }
    public bool CadastroValido { get; private set; }

    protected Membro(string nome, string matricula, TipoMembro tipo, bool cadastroValido)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(matricula))
            throw new RegraBibliotecaException("Nome e matricula do membro sao obrigatorios.");
        Nome = nome;
        Matricula = matricula;
        Tipo = tipo;
        CadastroValido = cadastroValido;
    }

    public void DefinirValidadeCadastro(bool valido) => CadastroValido = valido;

    public abstract decimal ObterValorMultaDiaria();
    public abstract int ObterLimiteEmprestimos();

    public bool PodeEmprestar(int emprestimosAtivos) =>
        CadastroValido && emprestimosAtivos < ObterLimiteEmprestimos();

    public override string ToString() => $"{Nome} ({Tipo}, mat. {Matricula})";
}
