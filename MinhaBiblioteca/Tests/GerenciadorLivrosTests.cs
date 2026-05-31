using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class GerenciadorLivrosTests
    {
        private LivroRepository _repo;
        private GerenciadorLivros _gerenciador;

        [SetUp]
        public void Setup()
        {
            _repo = new LivroRepository();
            _gerenciador = new GerenciadorLivros(_repo);
        }

        // --- AdicionarLivro ---

        [Test]
        public void AdicionarLivro_DadosValidos_RetornaLivroComId()
        {
            var livro = new Livro(0, "Novo Livro", "Autor X", "000-111", 2020, "Ficção");
            var resultado = _gerenciador.AdicionarLivro(livro);
            Assert.That(resultado.Id, Is.GreaterThan(0));
        }

        [Test]
        public void AdicionarLivro_TituloVazio_LancaExcecao()
        {
            var livro = new Livro(0, "", "Autor X", "000-222", 2020, "Ficção");
            Assert.Throws<ArgumentException>(() => _gerenciador.AdicionarLivro(livro));
        }

        [Test]
        public void AdicionarLivro_AutorVazio_LancaExcecao()
        {
            var livro = new Livro(0, "Título Válido", "", "000-333", 2020, "Ficção");
            Assert.Throws<ArgumentException>(() => _gerenciador.AdicionarLivro(livro));
        }

        [Test]
        public void AdicionarLivro_ISBNDuplicado_LancaExcecao()
        {
            var isbn = "978-0132350884"; // já existe no seed
            var livro = new Livro(0, "Duplicado", "Autor", isbn, 2020, "Tech");
            Assert.Throws<InvalidOperationException>(() => _gerenciador.AdicionarLivro(livro));
        }

        // --- RemoverLivro ---

        [Test]
        public void RemoverLivro_IdExistente_RetornaTrue()
        {
            var todos = _gerenciador.ListarTodos();
            int id = todos.First(l => l.Disponivel).Id;
            var resultado = _gerenciador.RemoverLivro(id);
            Assert.That(resultado, Is.True);
        }

        [Test]
        public void RemoverLivro_IdInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() => _gerenciador.RemoverLivro(9999));
        }

        [Test]
        public void RemoverLivro_LivroEmprestado_LancaExcecao()
        {
            var todos = _gerenciador.ListarTodos();
            var livro = todos.First();
            livro.Disponivel = false;
            _repo.Atualizar(livro);
            Assert.Throws<InvalidOperationException>(() => _gerenciador.RemoverLivro(livro.Id));
        }

        // --- Buscas ---

        [Test]
        public void BuscarPorTitulo_TituloExistente_RetornaResultados()
        {
            var resultado = _gerenciador.BuscarPorTitulo("Clean");
            Assert.That(resultado, Is.Not.Empty);
        }

        [Test]
        public void BuscarPorTitulo_TituloInexistente_RetornaListaVazia()
        {
            var resultado = _gerenciador.BuscarPorTitulo("XYZ_INEXISTENTE_ABC");
            Assert.That(resultado, Is.Empty);
        }

        [Test]
        public void BuscarPorTitulo_TituloVazio_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => _gerenciador.BuscarPorTitulo(""));
        }

        [Test]
        public void BuscarPorAutor_AutorExistente_RetornaResultados()
        {
            var resultado = _gerenciador.BuscarPorAutor("Tolkien");
            Assert.That(resultado, Is.Not.Empty);
        }

        [Test]
        public void BuscarPorAutor_AutorVazio_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => _gerenciador.BuscarPorAutor("  "));
        }

        [Test]
        public void BuscarPorISBN_ISBNExistente_RetornaLivro()
        {
            var resultado = _gerenciador.BuscarPorISBN("978-0132350884");
            Assert.That(resultado, Is.Not.Null);
        }

        [Test]
        public void BuscarPorISBN_ISBNVazio_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => _gerenciador.BuscarPorISBN(""));
        }

        // --- ListarTodos / ListarDisponiveis ---

        [Test]
        public void ListarTodos_RetornaLista()
        {
            var resultado = _gerenciador.ListarTodos();
            Assert.That(resultado, Is.Not.Empty);
        }

        [Test]
        public void ListarDisponiveis_RetornaApenasDisponiveis()
        {
            var resultado = _gerenciador.ListarDisponiveis();
            Assert.That(resultado.All(l => l.Disponivel), Is.True);
        }

        // --- AtualizarLivro ---

        [Test]
        public void AtualizarLivro_IdInexistente_LancaExcecao()
        {
            var livro = new Livro(9999, "Titulo", "Autor", "000", 2020, "G");
            Assert.Throws<KeyNotFoundException>(() => _gerenciador.AtualizarLivro(livro));
        }
    }
}
