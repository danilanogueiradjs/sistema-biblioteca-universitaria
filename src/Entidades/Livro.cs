namespace BibliotecaUniversitaria.Entidades;

public class Livro
{
    private readonly string _isbn;
    private readonly string _titulo;
    private readonly string _autor;
    private readonly List<Exemplar> _exemplares = new();

    public string Isbn => _isbn;
    public string Titulo => _titulo;
    public string Autor => _autor;
    public IReadOnlyList<Exemplar> Exemplares => _exemplares.AsReadOnly();

    public Livro(string isbn, string titulo, string autor)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("ISBN é obrigatório.", nameof(isbn));
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("Título é obrigatório.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("Autor é obrigatório.", nameof(autor));

        _isbn = isbn.Trim();
        _titulo = titulo.Trim();
        _autor = autor.Trim();
    }

    public void AdicionarExemplar(Exemplar exemplar)
    {
        ArgumentNullException.ThrowIfNull(exemplar);
        _exemplares.Add(exemplar);
    }

    public bool PossuiExemplarDisponivel() =>
        _exemplares.Any(e => !e.EstaEmprestado);

    public bool TodosExemplaresEmprestados() =>
        _exemplares.Count > 0 && _exemplares.All(e => e.EstaEmprestado);

    public override string ToString() =>
        $"Livro: '{_titulo}' | Autor: {_autor} | ISBN: {_isbn} | Exemplares: {_exemplares.Count}";
}