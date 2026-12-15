namespace BibliotecaUniversitaria.Entidades;

public class Reserva
{
    private readonly Livro _livro;
    private readonly Membro _membro;
    private readonly DateTime _dataReserva;
    private bool _ativa;

    public Livro Livro => _livro;
    public Membro Membro => _membro;
    public DateTime DataReserva => _dataReserva;
    public bool Ativa => _ativa;

    public Reserva(Livro livro, Membro membro, DateTime dataReserva)
    {
        _livro = livro ?? throw new ArgumentNullException(nameof(livro));
        _membro = membro ?? throw new ArgumentNullException(nameof(membro));
        _dataReserva = dataReserva;
        _ativa = true;
    }

    public void Cancelar() => _ativa = false;

    public override string ToString() =>
        $"Reserva: '{_livro.Titulo}' por {_membro.Nome} em {_dataReserva:dd/MM/yyyy} ({(_ativa ? "Ativa" : "Inativa")})";
}