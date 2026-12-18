namespace BibliotecaTP2.Dominio;

public class Funcionario : Membro
{
    public Funcionario(string nome, string matricula, bool cadastroValido = true)
        : base(nome, matricula, TipoMembro.Funcionario, cadastroValido) { }

    public override decimal ObterValorMultaDiaria() => 2.50m;
    public override int ObterLimiteEmprestimos() => 3;
}
