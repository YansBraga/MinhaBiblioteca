using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;

namespace MinhaBiblioteca.Services
{
    public class GerenciadorLivros
    {
        private readonly LivroRepository _repository;

        public GerenciadorLivros(LivroRepository repository)
        {
            _repository = repository;
        }

        public Livro AdicionarLivro(Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.Titulo))
                throw new ArgumentException("Título não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(livro.Autor))
                throw new ArgumentException("Autor não pode ser vazio.");
            if (!string.IsNullOrWhiteSpace(livro.ISBN) && _repository.BuscarPorISBN(livro.ISBN) != null)
                throw new InvalidOperationException("Já existe um livro com este ISBN.");

            return _repository.Adicionar(livro);
        }

        public bool RemoverLivro(int id)
        {
            var livro = _repository.BuscarPorId(id);
            if (livro == null)
                throw new KeyNotFoundException($"Livro com ID {id} não encontrado.");
            if (!livro.Disponivel)
                throw new InvalidOperationException("Não é possível remover um livro que está emprestado.");

            return _repository.Remover(id);
        }

        public Livro BuscarPorId(int id)
        {
            return _repository.BuscarPorId(id);
        }

        public List<Livro> BuscarPorTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título de busca não pode ser vazio.");
            return _repository.BuscarPorTitulo(titulo);
        }

        public List<Livro> BuscarPorAutor(string autor)
        {
            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("Autor de busca não pode ser vazio.");
            return _repository.BuscarPorAutor(autor);
        }

        public Livro BuscarPorISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN não pode ser vazio.");
            return _repository.BuscarPorISBN(isbn);
        }

        public List<Livro> ListarTodos()
        {
            return _repository.ListarTodos();
        }

        public List<Livro> ListarDisponiveis()
        {
            return _repository.ListarDisponiveis();
        }

        public bool AtualizarLivro(Livro livro)
        {
            if (_repository.BuscarPorId(livro.Id) == null)
                throw new KeyNotFoundException($"Livro com ID {livro.Id} não encontrado.");
            return _repository.Atualizar(livro);
        }
    }
}
