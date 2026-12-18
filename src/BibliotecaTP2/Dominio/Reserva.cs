using BibliotecaTP2.Excecoes;

namespace BibliotecaTP2.Dominio;

public class Reserva
{
    public int Id { get; }
    public Livro Livro { get; }
    public Membro Membro { get; }
    public DateTime DataReserva { get; }
    public bool Ativa { get; private set; }

    public Reserva(int id, Livro livro, Membro membro, DateTime dataReserva)
    {
        Id = id;
        Livro = livro ?? throw new RegraBibliotecaException("Livro obrigatorio.");
        Membro = membro ?? throw new RegraBibliotecaException("Membro obrigatorio.");
        DataReserva = dataReserva;
        Ativa = true;
    }

    public void Cancelar() => Ativa = false;

    public override string ToString() =>
        $"Reserva #{Id} | {Livro.Titulo} | {Membro.Nome} | Data: {DataReserva:yyyy-MM-dd} | Ativa: {Ativa}";
}
