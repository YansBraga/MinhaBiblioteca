using MinhaBiblioteca.Model;

namespace MinhaBiblioteca.Repository
{
    public class LivroRepository
    {
        private readonly List<Livro> _livros;
        private int _proximoId;

        public LivroRepository()
        {
            _livros = new List<Livro>();
            _proximoId = 1;
            SeedDados();
        }

        private void SeedDados()
        {
            Adicionar(new Livro(0, "Clean Code", "Robert C. Martin", "978-0132350884", 2008, "Tecnologia"));
            Adicionar(new Livro(0, "O Senhor dos Anéis", "J.R.R. Tolkien", "978-8533613379", 1954, "Fantasia"));
            Adicionar(new Livro(0, "Dom Casmurro", "Machado de Assis", "978-8535910797", 1899, "Literatura Brasileira"));
            Adicionar(new Livro(0, "O Pequeno Príncipe", "Antoine de Saint-Exupéry", "978-8532500021", 1943, "Infantil"));
            Adicionar(new Livro(0, "Design Patterns", "Gang of Four", "978-0201633610", 1994, "Tecnologia"));
        }

        public Livro Adicionar(Livro livro)
        {
            livro.Id = _proximoId++;
            _livros.Add(livro);
            return livro;
        }

        public bool Remover(int id)
        {
            var livro = BuscarPorId(id);
            if (livro == null) return false;
            _livros.Remove(livro);
            return true;
        }

        public Livro BuscarPorId(int id)
        {
            return _livros.FirstOrDefault(l => l.Id == id);
        }

        public List<Livro> BuscarPorTitulo(string titulo)
        {
            return _livros.Where(l => l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Livro> BuscarPorAutor(string autor)
        {
            return _livros.Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public Livro BuscarPorISBN(string isbn)
        {
            return _livros.FirstOrDefault(l => l.ISBN == isbn);
        }

        public List<Livro> ListarTodos()
        {
            return new List<Livro>(_livros);
        }

        public List<Livro> ListarDisponiveis()
        {
            return _livros.Where(l => l.Disponivel).ToList();
        }

        public bool Atualizar(Livro livro)
        {
            var index = _livros.FindIndex(l => l.Id == livro.Id);
            if (index < 0) return false;
            _livros[index] = livro;
            return true;
        }
    }
}
