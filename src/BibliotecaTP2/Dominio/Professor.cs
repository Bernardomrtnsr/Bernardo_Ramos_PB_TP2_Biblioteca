namespace BibliotecaTP2.Dominio;

public class Professor : Membro
{
    public Professor(string nome, string matricula, bool cadastroValido = true)
        : base(nome, matricula, TipoMembro.Professor, cadastroValido) { }

    public override decimal ObterValorMultaDiaria() => 2.50m;
    public override int ObterLimiteEmprestimos() => 3;
}
