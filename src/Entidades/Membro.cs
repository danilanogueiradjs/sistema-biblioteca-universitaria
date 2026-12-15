namespace BibliotecaUniversitaria.Entidades;

public abstract class Membro
{
    private const int LimiteEmprestimosSimultaneos = 3;
    private readonly string _nome;
    private readonly string _matricula;
    private readonly List<Emprestimo> _emprestimos = new();

    public string Nome => _nome;
    public string Matricula => _matricula;
    public IReadOnlyList<Emprestimo> Emprestimos => _emprestimos.AsReadOnly();

    public abstract string TipoMembro { get; }
    public virtual int PrazoDiasPadrao => 14;
    protected abstract decimal MultaPorDia { get; }

    protected Membro(string nome, string matricula)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do membro é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(matricula))
            throw new ArgumentException("Matrícula é obrigatória.", nameof(matricula));

        _nome = nome.Trim();
        _matricula = matricula.Trim().ToUpperInvariant();
    }

    public int ContarEmprestimosAtivos() =>
        _emprestimos.Count(e => e.EstaAtivo);

    public bool PodeRealizarEmprestimo() =>
        ContarEmprestimosAtivos() < LimiteEmprestimosSimultaneos;

    public void RegistrarEmprestimo(Emprestimo emprestimo)
    {
        ArgumentNullException.ThrowIfNull(emprestimo);
        _emprestimos.Add(emprestimo);
    }

    public virtual decimal CalcularMulta(int diasAtraso)
    {
        if (diasAtraso <= 0)
            return 0m;

        return diasAtraso * MultaPorDia;
    }

    public override string ToString() =>
        $"{TipoMembro}: {_nome} (Matrícula: {_matricula}) | Ativos: {ContarEmprestimosAtivos()}/{LimiteEmprestimosSimultaneos}";
}

public class Aluno : Membro
{
    public override string TipoMembro => "Aluno";
    protected override decimal MultaPorDia => 2.50m;

    public Aluno(string nome, string matricula) : base(nome, matricula) { }
}

public class Professor : Membro
{
    public override string TipoMembro => "Professor";
    public override int PrazoDiasPadrao => 14;
    protected override decimal MultaPorDia => 1.00m;

    public Professor(string nome, string matricula) : base(nome, matricula) { }
}

public class Funcionario : Membro
{
    public override string TipoMembro => "Funcionário";
    protected override decimal MultaPorDia => 1.50m;

    public Funcionario(string nome, string matricula) : base(nome, matricula) { }
}