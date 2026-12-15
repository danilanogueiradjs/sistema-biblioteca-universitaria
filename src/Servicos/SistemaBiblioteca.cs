using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Entidades;
using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Servicos;

public class SistemaBiblioteca
{
    private readonly List<Livro> _catalogo = new();
    private readonly List<Membro> _membros = new();
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly List<Reserva> _reservas = new();

    public IReadOnlyList<Livro> Catalogo => _catalogo.AsReadOnly();
    public IReadOnlyList<Membro> Membros => _membros.AsReadOnly();
    public IReadOnlyList<Emprestimo> Emprestimos => _emprestimos.AsReadOnly();
    public IReadOnlyList<Reserva> Reservas => _reservas.AsReadOnly();

    public Livro CadastrarLivro(string isbn, string titulo, string autor)
    {
        if (_catalogo.Any(l => l.Isbn.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new OperacaoBibliotecaException($"Já existe um livro cadastrado com o ISBN '{isbn}'.");

        var livro = new Livro(isbn, titulo, autor);
        _catalogo.Add(livro);
        return livro;
    }

    public void AdicionarExemplares(string isbn, string[] codigosPatrimonio, EstadoConservacao estado = EstadoConservacao.Bom)
    {
        if (codigosPatrimonio == null || codigosPatrimonio.Length == 0)
            throw new ArgumentException("Informe ao menos um código de patrimônio.", nameof(codigosPatrimonio));

        var livro = BuscarLivroPorIsbn(isbn);

        foreach (var codigo in codigosPatrimonio)
        {
            if (BuscarExemplarOuNull(codigo) != null)
                throw new OperacaoBibliotecaException($"Código de patrimônio '{codigo}' já cadastrado.");

            var exemplar = new Exemplar(codigo, livro, estado);
            livro.AdicionarExemplar(exemplar);
        }
    }

    public void CadastrarMembro(Membro membro)
    {
        ArgumentNullException.ThrowIfNull(membro);

        if (_membros.Any(m => m.Matricula.Equals(membro.Matricula, StringComparison.OrdinalIgnoreCase)))
            throw new OperacaoBibliotecaException($"Já existe membro com matrícula '{membro.Matricula}'.");

        _membros.Add(membro);
    }

    public Emprestimo RealizarEmprestimo(string matricula, string codigoPatrimonio, DateTime? dataRetirada = null)
    {
        var membro = BuscarMembroPorMatricula(matricula);
        var exemplar = BuscarExemplarPorCodigo(codigoPatrimonio);

        if (!membro.PodeRealizarEmprestimo())
            throw new OperacaoBibliotecaException($"O membro '{membro.Nome}' já atingiu o limite de 3 empréstimos ativos.");

        exemplar.MarcarComoEmprestado();
        var data = dataRetirada ?? DateTime.Today;
        var emprestimo = new Emprestimo(exemplar, membro, data, membro.PrazoDiasPadrao);

        membro.RegistrarEmprestimo(emprestimo);
        _emprestimos.Add(emprestimo);
        return emprestimo;
    }

    public decimal DevolverExemplar(string codigoPatrimonio, DateTime? dataDevolucao = null, EstadoConservacao? novoEstado = null)
    {
        var exemplar = BuscarExemplarPorCodigo(codigoPatrimonio);
        var emprestimoAtivo = _emprestimos.FirstOrDefault(e =>
            e.Exemplar.CodigoPatrimonio.Equals(exemplar.CodigoPatrimonio, StringComparison.OrdinalIgnoreCase) &&
            e.EstaAtivo);

        if (emprestimoAtivo == null)
            throw new OperacaoBibliotecaException($"Não há empréstimo ativo para o exemplar '{codigoPatrimonio}'.");

        return emprestimoAtivo.FinalizarDevolucao(dataDevolucao ?? DateTime.Today, novoEstado);
    }

    public Reserva ReservarLivro(string matricula, string isbn)
    {
        var membro = BuscarMembroPorMatricula(matricula);
        var livro = BuscarLivroPorIsbn(isbn);

        if (!livro.TodosExemplaresEmprestados())
            throw new OperacaoBibliotecaException(
                $"O livro '{livro.Titulo}' não pode ser reservado pois não está com todos os exemplares emprestados.");

        var reserva = new Reserva(livro, membro, DateTime.Today);
        _reservas.Add(reserva);
        return reserva;
    }

    private Livro BuscarLivroPorIsbn(string isbn) =>
        _catalogo.FirstOrDefault(l => l.Isbn.Equals(isbn?.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new OperacaoBibliotecaException($"Livro com ISBN '{isbn}' não encontrado.");

    private Membro BuscarMembroPorMatricula(string matricula) =>
        _membros.FirstOrDefault(m => m.Matricula.Equals(matricula?.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new OperacaoBibliotecaException($"Membro com matrícula '{matricula}' não encontrado.");

    private Exemplar BuscarExemplarPorCodigo(string codigo) =>
        BuscarExemplarOuNull(codigo)
        ?? throw new OperacaoBibliotecaException($"Exemplar '{codigo}' não encontrado.");

    private Exemplar? BuscarExemplarOuNull(string? codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;
        string alvo = codigo.Trim();
        return _catalogo.SelectMany(l => l.Exemplares)
                        .FirstOrDefault(e => e.CodigoPatrimonio.Equals(alvo, StringComparison.OrdinalIgnoreCase));
    }
}