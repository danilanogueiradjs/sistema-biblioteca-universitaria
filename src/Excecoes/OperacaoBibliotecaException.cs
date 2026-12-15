namespace BibliotecaUniversitaria.Excecoes;

public class OperacaoBibliotecaException : Exception
{
    public OperacaoBibliotecaException(string mensagem) : base(mensagem)
    {
    }
}