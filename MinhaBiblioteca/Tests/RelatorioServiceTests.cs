using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class RelatorioServiceTests
    {
        private EmprestimoRepository _emprestimoRepo;
        private LivroRepository _livroRepo;
        private UsuarioRepository _usuarioRepo;
        private MultaRepository _multaRepo;
        private RelatorioService _relatorioService;

        [SetUp]
        public void Setup()
        {
            _emprestimoRepo = new EmprestimoRepository();
            _livroRepo = new LivroRepository();
            _usuarioRepo = new UsuarioRepository();
            _multaRepo = new MultaRepository();

            _relatorioService = new RelatorioService(
                _emprestimoRepo,
                _livroRepo,
                _usuarioRepo,
                _multaRepo);
        }

        [Test]
        public void ResumoGeral_RetornaObjetoPreenchido()
        {
            var resumo = _relatorioService.ResumoGeral();

            Assert.That(resumo, Is.Not.Null);
            Assert.That(resumo.TotalLivros, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.LivrosDisponiveis, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.TotalUsuarios, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.EmprestimosAtivos, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.EmprestimosAtrasados, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.MultasPendentes, Is.GreaterThanOrEqualTo(0));
            Assert.That(resumo.TotalMultasPendentes, Is.GreaterThanOrEqualTo(0m));
        }

        [Test]
        public void LivrosMaisEmprestados_RetornaListaLimitada()
        {
            // O top padrão é 5
            var maisEmprestados = _relatorioService.LivrosMaisEmprestados();
            Assert.That(maisEmprestados.Count, Is.LessThanOrEqualTo(5));
        }

        [Test]
        public void EmprestimosAtrasados_RetornaListaNaoNula()
        {
            var atrasados = _relatorioService.EmprestimosAtrasados();
            Assert.That(atrasados, Is.Not.Null);
        }

        [Test]
        public void HistoricoUsuario_IdInexistente_RetornaListaVazia()
        {
            var historico = _relatorioService.HistoricoUsuario(9999);
            Assert.That(historico, Is.Empty);
        }
    }
}