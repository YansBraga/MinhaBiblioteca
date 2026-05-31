using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class GerenciadorUsuariosTests
    {
        private UsuarioRepository _repo;
        private GerenciadorUsuarios _gerenciador;

        [SetUp]
        public void Setup()
        {
            _repo = new UsuarioRepository();
            _gerenciador = new GerenciadorUsuarios(_repo);
        }

        // --- CadastrarUsuario ---

        [Test]
        public void CadastrarUsuario_DadosValidos_RetornaUsuarioComId()
        {
            var usuario = new Usuario(0, "Novo Usuario", "novo@email.com", "999.888.777-66", TipoUsuario.Aluno);
            var resultado = _gerenciador.CadastrarUsuario(usuario);
            Assert.That(resultado.Id, Is.GreaterThan(0));
        }

        [Test]
        public void CadastrarUsuario_NomeVazio_LancaExcecao()
        {
            var usuario = new Usuario(0, "", "email@email.com", "111.111.111-11", TipoUsuario.Aluno);
            Assert.Throws<ArgumentException>(() => _gerenciador.CadastrarUsuario(usuario));
        }

        [Test]
        public void CadastrarUsuario_CPFVazio_LancaExcecao()
        {
            var usuario = new Usuario(0, "Nome", "email@email.com", "", TipoUsuario.Aluno);
            Assert.Throws<ArgumentException>(() => _gerenciador.CadastrarUsuario(usuario));
        }

        [Test]
        public void CadastrarUsuario_CPFDuplicado_LancaExcecao()
        {
            var cpfExistente = "111.222.333-44"; // seed do UsuarioRepository
            var usuario = new Usuario(0, "Outro Nome", "outro@email.com", cpfExistente, TipoUsuario.Aluno);
            Assert.Throws<InvalidOperationException>(() => _gerenciador.CadastrarUsuario(usuario));
        }

        // --- RemoverUsuario ---

        [Test]
        public void RemoverUsuario_IdExistente_RetornaTrue()
        {
            var id = _gerenciador.ListarTodos().First().Id;
            var resultado = _gerenciador.RemoverUsuario(id);
            Assert.That(resultado, Is.True);
        }

        [Test]
        public void RemoverUsuario_IdInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() => _gerenciador.RemoverUsuario(9999));
        }

        // --- BuscarPorId ---

        [Test]
        public void BuscarPorId_IdExistente_RetornaUsuario()
        {
            var id = _gerenciador.ListarTodos().First().Id;
            var resultado = _gerenciador.BuscarPorId(id);
            Assert.That(resultado, Is.Not.Null);
        }

        [Test]
        public void BuscarPorId_IdInexistente_RetornaNull()
        {
            var resultado = _gerenciador.BuscarPorId(9999);
            Assert.That(resultado, Is.Null);
        }

        // --- BuscarPorNome ---

        [Test]
        public void BuscarPorNome_NomeExistente_RetornaResultados()
        {
            var resultado = _gerenciador.BuscarPorNome("Ana");
            Assert.That(resultado, Is.Not.Empty);
        }

        [Test]
        public void BuscarPorNome_NomeInexistente_RetornaListaVazia()
        {
            var resultado = _gerenciador.BuscarPorNome("XYZ_INEXISTENTE");
            Assert.That(resultado, Is.Empty);
        }

        [Test]
        public void BuscarPorNome_NomeVazio_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => _gerenciador.BuscarPorNome(""));
        }

        // --- ObterLimiteEmprestimo ---

        [Test]
        public void ObterLimiteEmprestimo_Aluno_RetornaLimiteCorreto()
        {
            var usuario = new Usuario { Tipo = TipoUsuario.Aluno };
            Assert.That(_gerenciador.ObterLimiteEmprestimo(usuario), Is.EqualTo(GerenciadorUsuarios.LimiteEmprestimoAluno));
        }

        [Test]
        public void ObterLimiteEmprestimo_Professor_RetornaLimiteMaior()
        {
            var usuario = new Usuario { Tipo = TipoUsuario.Professor };
            Assert.That(_gerenciador.ObterLimiteEmprestimo(usuario), Is.EqualTo(GerenciadorUsuarios.LimiteEmprestimoProfessor));
        }

        [Test]
        public void ObterLimiteEmprestimo_Visitante_RetornaLimiteMenor()
        {
            var usuario = new Usuario { Tipo = TipoUsuario.Visitante };
            Assert.That(_gerenciador.ObterLimiteEmprestimo(usuario), Is.EqualTo(GerenciadorUsuarios.LimiteEmprestimoVisitante));
        }

        // --- AtualizarUsuario ---

        [Test]
        public void AtualizarUsuario_IdInexistente_LancaExcecao()
        {
            var usuario = new Usuario { Id = 9999, Nome = "X", CPF = "000" };
            Assert.Throws<KeyNotFoundException>(() => _gerenciador.AtualizarUsuario(usuario));
        }

        // --- ListarTodos ---

        [Test]
        public void ListarTodos_RetornaListaNaoVazia()
        {
            var resultado = _gerenciador.ListarTodos();
            Assert.That(resultado, Is.Not.Empty);
        }
    }
}
