using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Livro
{
    private readonly List<Exemplar> _exemplares = [];

    public string Titulo { get; }
    public string Autor { get; }
    public string Isbn { get; }
    public IReadOnlyList<Exemplar> Exemplares => _exemplares;

    public Livro(string titulo, string autor, string isbn)
    {
        if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(isbn))
            throw new RegraBibliotecaException("Titulo e ISBN sao obrigatorios.");
        Titulo = titulo;
        Autor = string.IsNullOrWhiteSpace(autor) ? "Nao informado" : autor;
        Isbn = isbn;
    }

    public void AdicionarExemplar(Exemplar exemplar)
    {
        if (exemplar is null)
            throw new RegraBibliotecaException("Exemplar invalido.");
        _exemplares.Add(exemplar);
    }

    public bool PossuiExemplarDisponivel() =>
        _exemplares.Any(e => e.PodeSerEmprestado());

    public bool PossuiExemplarEmprestado() =>
        _exemplares.Any(e => e.EmprestimoAtivo);

    public override string ToString() => $"{Titulo} - {Autor} (ISBN: {Isbn})";
}
