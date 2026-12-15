using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Entidades;

public class Emprestimo
{
    private readonly Exemplar _exemplar;
    private readonly Membro _membro;
    private readonly DateTime _dataRetirada;
    private readonly DateTime _prazoDevolucao;
    private DateTime? _dataDevolucaoReal;
    private decimal _multaAplicada;

    public Exemplar Exemplar => _exemplar;
    public Membro Membro => _membro;
    public DateTime DataRetirada => _dataRetirada;
    public DateTime PrazoDevolucao => _prazoDevolucao;
    public DateTime? DataDevolucaoReal => _dataDevolucaoReal;
    public decimal MultaAplicada => _multaAplicada;
    public bool EstaAtivo => !_dataDevolucaoReal.HasValue;

    public Emprestimo(Exemplar exemplar, Membro membro, DateTime dataRetirada, int prazoDias = 14)
    {
        _exemplar = exemplar ?? throw new ArgumentNullException(nameof(exemplar));
        _membro = membro ?? throw new ArgumentNullException(nameof(membro));

        if (prazoDias <= 0)
            throw new ArgumentException("Prazo de empréstimo deve ser maior que zero.", nameof(prazoDias));

        _dataRetirada = dataRetirada;
        _prazoDevolucao = dataRetirada.AddDays(prazoDias);
        _multaAplicada = 0m;
    }

    public int CalcularDiasAtraso(DateTime dataReferencia)
    {
        if (dataReferencia.Date <= _prazoDevolucao.Date)
            return 0;

        return (dataReferencia.Date - _prazoDevolucao.Date).Days;
    }

    public decimal FinalizarDevolucao(DateTime dataDevolucao, EstadoConservacao? novoEstado = null)
    {
        if (!EstaAtivo)
            throw new OperacaoBibliotecaException("Este empréstimo já foi finalizado.");

        if (dataDevolucao.Date < _dataRetirada.Date)
            throw new OperacaoBibliotecaException("Data de devolução não pode ser anterior à data de retirada.");

        _dataDevolucaoReal = dataDevolucao;
        int diasAtraso = CalcularDiasAtraso(dataDevolucao);
        _multaAplicada = _membro.CalcularMulta(diasAtraso);

        _exemplar.MarcarComoDevolvido(novoEstado);
        return _multaAplicada;
    }

    public override string ToString() =>
        $"Empréstimo [{_exemplar.CodigoPatrimonio}] -> {_membro.Nome} | Retirada: {_dataRetirada:dd/MM/yyyy} | Prazo: {_prazoDevolucao:dd/MM/yyyy} | Multa: R$ {_multaAplicada:F2}";
}