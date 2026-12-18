using BibliotecaTP2.Dominio;
using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Servicos;

public class BibliotecaService
{
    private readonly Dictionary<string, Livro> _livros = [];
    private readonly Dictionary<string, Membro> _membros = [];
    private readonly List<Emprestimo> _emprestimos = [];
    private readonly List<Reserva> _reservas = [];
    private readonly List<Multa> _multas = [];

    private int _seqEmprestimo = 1;
    private int _seqReserva = 1;
    private int _seqMulta = 1;

    private static void ValidarAdmin(Bibliotecario? admin)
    {
        if (admin is null)
            throw new RegraBibliotecaException("Operacao restrita ao Bibliotecario/Administrador.");
    }

    public void CadastrarLivro(Bibliotecario admin, Livro livro)
    {
        ValidarAdmin(admin);
        if (!_livros.TryAdd(livro.Isbn, livro))
            throw new RegraBibliotecaException($"Livro ja cadastrado com ISBN {livro.Isbn}.");
    }

    public Exemplar CadastrarExemplar(Bibliotecario admin, string isbn, string codigoPatrimonio, EstadoConservacao estado)
    {
        ValidarAdmin(admin);
        if (!_livros.TryGetValue(isbn, out var livro))
            throw new RegraBibliotecaException($"Livro nao encontrado para ISBN {isbn}.");
        if (_livros.Values.SelectMany(l => l.Exemplares).Any(e => e.CodigoPatrimonio == codigoPatrimonio))
            throw new RegraBibliotecaException($"Exemplar ja cadastrado: {codigoPatrimonio}.");
        var exemplar = new Exemplar(codigoPatrimonio, estado, livro);
        livro.AdicionarExemplar(exemplar);
        return exemplar;
    }

    public void CadastrarMembro(Bibliotecario admin, Membro membro)
    {
        ValidarAdmin(admin);
        if (!_membros.TryAdd(membro.Matricula, membro))
            throw new RegraBibliotecaException($"Membro ja cadastrado com matricula {membro.Matricula}.");
    }

    public List<Livro> ConsultarLivros(string termo)
    {
        string busca = (termo ?? string.Empty).Trim().ToLowerInvariant();
        return _livros.Values
            .Where(l => l.Titulo.ToLowerInvariant().Contains(busca)
                     || l.Autor.ToLowerInvariant().Contains(busca)
                     || l.Isbn.ToLowerInvariant().Contains(busca))
            .ToList();
    }

    public int ContarEmprestimosAtivos(string matricula) =>
        _emprestimos.Count(e => e.EstaAtivo() && e.Membro.Matricula == matricula);

    public Emprestimo RealizarEmprestimo(Bibliotecario admin, string matricula, string codigoExemplar, DateTime dataRetirada)
    {
        ValidarAdmin(admin);
        if (!_membros.TryGetValue(matricula, out var membro))
            throw new RegraBibliotecaException($"Membro nao encontrado: {matricula}.");
        int ativos = ContarEmprestimosAtivos(matricula);
        if (!membro.PodeEmprestar(ativos))
            throw new RegraBibliotecaException("Cadastro invalido ou limite de 3 emprestimos ativos atingido.");

        var exemplar = _livros.Values
            .SelectMany(l => l.Exemplares)
            .FirstOrDefault(e => e.CodigoPatrimonio == codigoExemplar)
            ?? throw new RegraBibliotecaException($"Exemplar nao encontrado: {codigoExemplar}.");

        exemplar.MarcarEmprestado();
        var emprestimo = new Emprestimo(_seqEmprestimo++, exemplar, membro, dataRetirada);
        _emprestimos.Add(emprestimo);
        return emprestimo;
    }

    public Reserva RealizarReserva(string matricula, string isbn, DateTime dataReserva)
    {
        if (!_membros.TryGetValue(matricula, out var membro) || !membro.CadastroValido)
            throw new RegraBibliotecaException("Membro inexistente ou com cadastro invalido.");
        if (!_livros.TryGetValue(isbn, out var livro))
            throw new RegraBibliotecaException($"Livro nao encontrado para ISBN {isbn}.");
        if (!livro.PossuiExemplarEmprestado())
            throw new RegraBibliotecaException("Reserva permitida apenas para livros com exemplares atualmente emprestados.");

        var reserva = new Reserva(_seqReserva++, livro, membro, dataReserva);
        _reservas.Add(reserva);
        return reserva;
    }

    public Multa? RealizarDevolucao(Bibliotecario admin, int idEmprestimo, DateTime dataDevolucao)
    {
        ValidarAdmin(admin);
        var emprestimo = _emprestimos.FirstOrDefault(e => e.Id == idEmprestimo)
            ?? throw new RegraBibliotecaException($"Emprestimo #{idEmprestimo} nao encontrado.");

        int diasAtraso = emprestimo.Encerrar(dataDevolucao);
        emprestimo.Exemplar.MarcarDevolvido();

        if (diasAtraso > 0)
        {
            decimal valor = Multa.Calcular(diasAtraso, emprestimo.Membro.ObterValorMultaDiaria());
            var multa = new Multa(_seqMulta++, emprestimo.Membro, emprestimo, valor);
            _multas.Add(multa);
            return multa;
        }
        return null;
    }

    public void PagarMulta(Bibliotecario admin, int idMulta)
    {
        ValidarAdmin(admin);
        var multa = _multas.FirstOrDefault(m => m.Id == idMulta)
            ?? throw new RegraBibliotecaException($"Multa #{idMulta} nao encontrada.");
        multa.RegistrarPagamento();
    }
}
