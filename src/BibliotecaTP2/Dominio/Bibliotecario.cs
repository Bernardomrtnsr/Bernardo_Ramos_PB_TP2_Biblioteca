using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Bibliotecario
{
    public string Nome { get; }
    public string Registro { get; }

    public Bibliotecario(string nome, string registro)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(registro))
            throw new RegraBibliotecaException("Nome e registro do bibliotecario sao obrigatorios.");
        Nome = nome;
        Registro = registro;
    }
}
