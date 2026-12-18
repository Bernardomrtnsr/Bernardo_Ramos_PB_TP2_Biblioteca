namespace BibliotecaTP2.Dominio;

public class Aluno : Membro
{
    public Aluno(string nome, string matricula, bool cadastroValido = true)
        : base(nome, matricula, TipoMembro.Aluno, cadastroValido) { }

    public override decimal ObterValorMultaDiaria() => 2.50m;
    public override int ObterLimiteEmprestimos() => 3;
}
