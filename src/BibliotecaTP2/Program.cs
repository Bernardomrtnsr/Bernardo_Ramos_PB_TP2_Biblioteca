using BibliotecaTP2.Dominio;
using BibliotecaTP2.Excecoes;
using BibliotecaTP2.Servicos;

var servico = new BibliotecaService();
var admin = new Bibliotecario("Clara Souza", "BIB-001");

var l1 = new Livro("Engenharia de Software", "Ian Sommerville", "978-8543024974");
var l2 = new Livro("Codigo Limpo", "Robert C. Martin", "978-8576082675");
servico.CadastrarLivro(admin, l1);
servico.CadastrarLivro(admin, l2);

servico.CadastrarExemplar(admin, l1.Isbn, "PAT-101", EstadoConservacao.Bom);
servico.CadastrarExemplar(admin, l1.Isbn, "PAT-102", EstadoConservacao.Danificado);
servico.CadastrarExemplar(admin, l2.Isbn, "PAT-201", EstadoConservacao.Novo);

Membro aluno = new Aluno("Bernardo Martins Ramos", "2025001", true);
Membro professor = new Professor("Ricardo Lima", "DOC-102", true);
Membro funcionario = new Funcionario("Ana Costa", "FUN-303", true);
servico.CadastrarMembro(admin, aluno);
servico.CadastrarMembro(admin, professor);
servico.CadastrarMembro(admin, funcionario);

Console.WriteLine("=== Cenario 1: Emprestimo ===");
var emp1 = servico.RealizarEmprestimo(admin, aluno.Matricula, "PAT-201", new DateTime(2026, 12, 1));
Console.WriteLine(emp1);
try
{
    servico.RealizarEmprestimo(admin, professor.Matricula, "PAT-102", new DateTime(2026, 12, 2));
}
catch (RegraBibliotecaException ex)
{
    Console.WriteLine($"Bloqueado: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("=== Cenario 2: Reserva ===");
var res1 = servico.RealizarReserva(professor.Matricula, l2.Isbn, new DateTime(2026, 12, 3));
Console.WriteLine(res1);
try
{
    servico.RealizarReserva(funcionario.Matricula, l1.Isbn, new DateTime(2026, 12, 3));
}
catch (RegraBibliotecaException ex)
{
    Console.WriteLine($"Bloqueado: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("=== Cenario 3: Devolucao e Multa ===");
var multa = servico.RealizarDevolucao(admin, emp1.Id, new DateTime(2026, 12, 19));
Console.WriteLine(emp1);
Console.WriteLine(multa);
if (multa is not null)
{
    servico.PagarMulta(admin, multa.Id);
    Console.WriteLine($"Apos pagamento: {multa}");
}
