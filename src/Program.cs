using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Entidades;
using BibliotecaUniversitaria.Excecoes;
using BibliotecaUniversitaria.Servicos;

var sistema = new SistemaBiblioteca();

try
{
    Console.WriteLine("=== 1. CADASTRO DE ACERVO E MEMBROS ===");
    sistema.CadastrarLivro("978-8535236996", "Clean Code", "Robert C. Martin");
    sistema.CadastrarLivro("978-0201633610", "Design Patterns", "Gamma et al.");

    string[] exemplaresCleanCode = { "PAT-001", "PAT-002" };
    string[] exemplaresPatterns = { "PAT-003" };

    sistema.AdicionarExemplares("978-8535236996", exemplaresCleanCode, EstadoConservacao.Novo);
    sistema.AdicionarExemplares("978-0201633610", exemplaresPatterns, EstadoConservacao.Bom);

    Membro[] novosMembros =
    {
        new Aluno("Ana Silva", "ALU-2026-01"),
        new Professor("Dr. Carlos Lima", "PRF-2026-01"),
        new Funcionario("Marcos Souza", "FNC-2026-01")
    };

    foreach (var m in novosMembros)
    {
        sistema.CadastrarMembro(m);
        Console.WriteLine($"Cadastrado -> {m}");
    }

    Console.WriteLine("\n=== 2. EMPRÉSTIMO (PRAZO DE 14 DIAS E LIMITE DE 3 ATIVOS) ===");
    var dataBase = new DateTime(2026, 12, 1);
    var emp1 = sistema.RealizarEmprestimo("ALU-2026-01", "PAT-001", dataBase);
    var emp2 = sistema.RealizarEmprestimo("ALU-2026-01", "PAT-002", dataBase);
    var emp3 = sistema.RealizarEmprestimo("ALU-2026-01", "PAT-003", dataBase);

    Console.WriteLine(emp1);
    Console.WriteLine(emp2);
    Console.WriteLine(emp3);

    try
    {
        sistema.CadastrarLivro("978-0132350884", "The Pragmatic Programmer", "Hunt & Thomas");
        sistema.AdicionarExemplares("978-0132350884", new[] { "PAT-004" });
        sistema.RealizarEmprestimo("ALU-2026-01", "PAT-004", dataBase);
    }
    catch (OperacaoBibliotecaException ex)
    {
        Console.WriteLine($"Bloqueio esperado (limite de 3 empréstimos): {ex.Message}");
    }

    Console.WriteLine("\n=== 3. RESERVA DE LIVRO EMPRESTADO ===");
    var reserva = sistema.ReservarLivro("PRF-2026-01", "978-0201633610");
    Console.WriteLine(reserva);

    try
    {
        sistema.DevolverExemplar("PAT-002", dataBase.AddDays(5));
        sistema.ReservarLivro("FNC-2026-01", "978-8535236996");
    }
    catch (OperacaoBibliotecaException ex)
    {
        Console.WriteLine($"Bloqueio esperado (exemplar disponível): {ex.Message}");
    }

    Console.WriteLine("\n=== 4. DEVOLUÇÃO COM ATRASO E MULTA POR DIA CORRIDO ===");
    decimal multaAna = sistema.DevolverExemplar("PAT-001", dataBase.AddDays(17), EstadoConservacao.Bom);
    Console.WriteLine($"Multa aplicada (3 dias de atraso): R$ {multaAna:F2}");
}
catch (OperacaoBibliotecaException ex)
{
    Console.WriteLine($"Erro de negócio: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Erro inesperado: {ex.Message}");
}