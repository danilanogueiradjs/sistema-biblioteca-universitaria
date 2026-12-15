using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Entidades;

public class Exemplar
{
    private readonly string _codigoPatrimonio;
    private EstadoConservacao _estado;
    private bool _estaEmprestado;
    private readonly Livro _livro;

    public string CodigoPatrimonio => _codigoPatrimonio;
    public Livro Livro => _livro;
    public bool EstaEmprestado => _estaEmprestado;

    public EstadoConservacao Estado
    {
        get => _estado;
        set => _estado = value;
    }

    public Exemplar(string codigoPatrimonio, Livro livro, EstadoConservacao estado = EstadoConservacao.Bom)
    {
        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
            throw new ArgumentException("Código de patrimônio não pode ser vazio.", nameof(codigoPatrimonio));

        _codigoPatrimonio = codigoPatrimonio.Trim().ToUpperInvariant();
        _livro = livro ?? throw new ArgumentNullException(nameof(livro));
        _estado = estado;
        _estaEmprestado = false;
    }

    public void MarcarComoEmprestado()
    {
        if (_estaEmprestado)
            throw new OperacaoBibliotecaException($"O exemplar '{_codigoPatrimonio}' já está emprestado.");

        _estaEmprestado = true;
    }

    public void MarcarComoDevolvido(EstadoConservacao? novoEstado = null)
    {
        if (!_estaEmprestado)
            throw new OperacaoBibliotecaException($"O exemplar '{_codigoPatrimonio}' não consta como emprestado.");

        _estaEmprestado = false;
        if (novoEstado.HasValue)
            _estado = novoEstado.Value;
    }

    public override string ToString() =>
        $"[{_codigoPatrimonio}] {_livro.Titulo} ({_estado}) - {(_estaEmprestado ? "Emprestado" : "Disponível")}";
}