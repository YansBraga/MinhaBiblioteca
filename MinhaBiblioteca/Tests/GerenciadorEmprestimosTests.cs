using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class GerenciadorEmprestimosTests
    {
        private LivroRepository _livroRepo;
        private UsuarioRepository _usuarioRepo;
        private EmprestimoRepository _emprestimoRepo;
        private MultaRepository _multaRepo;
        private GerenciadorUsuarios _gerUsuarios;
        private GerenciadorMultas _gerMultas;
        private GerenciadorEmprestimos _gerEmprestimos;

        private int _usuarioId;
        private int _livroId;

        [SetUp]
        public void Setup()
        {
            _livroRepo = new LivroRepository();
            _usuarioRepo = new UsuarioRepository();
            _emprestimoRepo = new EmprestimoRepository();
            _multaRepo = new MultaRepository();
            _gerUsuarios = new GerenciadorUsuarios(_usuarioRepo);
            _gerMultas = new GerenciadorMultas(_multaRepo, _usuarioRepo, new CalculadoraMulta());
            _gerEmprestimos = new GerenciadorEmprestimos(
                _emprestimoRepo, _livroRepo, _usuarioRepo, _gerUsuarios, _gerMultas);

            _usuarioId = _usuarioRepo.ListarTodos().First().Id;
            _livroId = _livroRepo.ListarDisponiveis().First().Id;
        }

        // --- RealizarEmprestimo ---

        [Test]
        public void RealizarEmprestimo_DadosValidos_RetornaEmprestimoAtivo()
        {
            var emprestimo = _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            Assert.That(emprestimo.Status, Is.EqualTo(StatusEmprestimo.Ativo));
            Assert.That(emprestimo.Id, Is.GreaterThan(0));
        }

        [Test]
        public void RealizarEmprestimo_LivroIndisponivel_LancaExcecao()
        {
            // Primeiro empréstimo torna o livro indisponível
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);

            // Pega um segundo usuário
            var usuario2 = _usuarioRepo.ListarTodos().Skip(1).First();

            Assert.Throws<InvalidOperationException>(() =>
                _gerEmprestimos.RealizarEmprestimo(usuario2.Id, _livroId));
        }

        [Test]
        public void RealizarEmprestimo_UsuarioInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() =>
                _gerEmprestimos.RealizarEmprestimo(9999, _livroId));
        }

        [Test]
        public void RealizarEmprestimo_LivroInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() =>
                _gerEmprestimos.RealizarEmprestimo(_usuarioId, 9999));
        }

        [Test]
        public void RealizarEmprestimo_UsuarioAtingeLimite_LancaExcecao()
        {
            // Aluno tem limite de 3 livros
            var livrosDisponiveis = _livroRepo.ListarDisponiveis();
            Assert.That(livrosDisponiveis.Count, Is.GreaterThanOrEqualTo(3),
                "Seed precisa ter ao menos 3 livros disponíveis para este teste.");

            _gerEmprestimos.RealizarEmprestimo(_usuarioId, livrosDisponiveis[0].Id);
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, livrosDisponiveis[1].Id);
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, livrosDisponiveis[2].Id);

            var livrosAinda = _livroRepo.ListarDisponiveis();
            if (livrosAinda.Count == 0)
                Assert.Inconclusive("Sem livros disponíveis suficientes para testar limite.");

            Assert.Throws<InvalidOperationException>(() =>
                _gerEmprestimos.RealizarEmprestimo(_usuarioId, livrosAinda.First().Id));
        }

        // --- DevolverLivro ---

        [Test]
        public void DevolverLivro_EmprestimoAtivo_RetornaDevolvido()
        {
            var emprestimo = _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            var resultado = _gerEmprestimos.DevolverLivro(emprestimo.Id);
            Assert.That(resultado.Status, Is.EqualTo(StatusEmprestimo.Devolvido));
        }

        [Test]
        public void DevolverLivro_LivroFicaDisponivel_AposDevolvido()
        {
            var emprestimo = _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            Assert.That(_livroRepo.BuscarPorId(_livroId).Disponivel, Is.False);

            _gerEmprestimos.DevolverLivro(emprestimo.Id);
            Assert.That(_livroRepo.BuscarPorId(_livroId).Disponivel, Is.True);
        }

        [Test]
        public void DevolverLivro_JaDevolvido_LancaExcecao()
        {
            var emprestimo = _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            _gerEmprestimos.DevolverLivro(emprestimo.Id);

            Assert.Throws<InvalidOperationException>(() =>
                _gerEmprestimos.DevolverLivro(emprestimo.Id));
        }

        [Test]
        public void DevolverLivro_IdInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() => _gerEmprestimos.DevolverLivro(9999));
        }

        // --- VerificarDisponibilidade ---

        [Test]
        public void VerificarDisponibilidade_LivroDisponivel_RetornaTrue()
        {
            Assert.That(_gerEmprestimos.VerificarDisponibilidade(_livroId), Is.True);
        }

        [Test]
        public void VerificarDisponibilidade_LivroEmprestado_RetornaFalse()
        {
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            Assert.That(_gerEmprestimos.VerificarDisponibilidade(_livroId), Is.False);
        }

        [Test]
        public void VerificarDisponibilidade_LivroInexistente_RetornaFalse()
        {
            Assert.That(_gerEmprestimos.VerificarDisponibilidade(9999), Is.False);
        }

        // --- ListarAtivos / ListarPorUsuario ---

        [Test]
        public void ListarAtivos_AposEmprestimo_ContaUm()
        {
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            var ativos = _gerEmprestimos.ListarAtivos();
            Assert.That(ativos.Count, Is.EqualTo(1));
        }

        [Test]
        public void ListarPorUsuario_RetornaHistorico()
        {
            _gerEmprestimos.RealizarEmprestimo(_usuarioId, _livroId);
            var historico = _gerEmprestimos.ListarPorUsuario(_usuarioId);
            Assert.That(historico, Is.Not.Empty);
        }
    }

    [TestFixture]
    public class GerenciadorMultasTests
    {
        private MultaRepository _multaRepo;
        private UsuarioRepository _usuarioRepo;
        private CalculadoraMulta _calculadora;
        private GerenciadorMultas _gerMultas;

        [SetUp]
        public void Setup()
        {
            _multaRepo = new MultaRepository();
            _usuarioRepo = new UsuarioRepository();
            _calculadora = new CalculadoraMulta();
            _gerMultas = new GerenciadorMultas(_multaRepo, _usuarioRepo, _calculadora);
        }

        // --- GerarMulta ---

        [Test]
        public void GerarMulta_EmprestimoSemAtraso_RetornaNull()
        {
            // Empréstimo com devolução no futuro
            var emprestimo = new Emprestimo(1, 1, 1, 14)
            {
                DataPrevistaDevolucao = DateTime.Now.AddDays(5)
            };

            var multa = _gerMultas.GerarMulta(emprestimo);
            Assert.That(multa, Is.Null);
        }

        [Test]
        public void GerarMulta_MultaJaExistente_RetornaMultaExistente()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            var emprestimo = new Emprestimo { Id = 500, UsuarioId = usuarioId };

            // Força a criação de uma multa prévia no repositório
            var multaCadastrada = _multaRepo.Adicionar(new Multa(0, 500, usuarioId, 10.00m));

            var multaRetornada = _gerMultas.GerarMulta(emprestimo);

            Assert.That(multaRetornada.Id, Is.EqualTo(multaCadastrada.Id));
        }

        [Test]
        public void GerarMulta_EmprestimoAtrasado_CriaERetornaNovaMulta()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            // Empréstimo atrasado 10 dias
            var emprestimo = new Emprestimo { Id = 501, UsuarioId = usuarioId, DataPrevistaDevolucao = DateTime.Now.AddDays(-10) };

            var multa = _gerMultas.GerarMulta(emprestimo);

            Assert.That(multa, Is.Not.Null);
            Assert.That(multa.Id, Is.GreaterThan(0));
            Assert.That(multa.Valor, Is.GreaterThan(0));
        }

        // --- PagarMulta ---

        [Test]
        public void PagarMulta_MultaPendente_MarcaComoPaga()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            var multa = _multaRepo.Adicionar(new Multa(0, 1, usuarioId, 25.00m));

            _gerMultas.PagarMulta(multa.Id);
            var paga = _multaRepo.BuscarPorId(multa.Id);
            Assert.That(paga.Paga, Is.True);
            Assert.That(paga.DataPagamento, Is.Not.Null);
        }

        [Test]
        public void PagarMulta_JaPaga_LancaExcecao()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            var multa = _multaRepo.Adicionar(new Multa(0, 1, usuarioId, 25.00m));
            _gerMultas.PagarMulta(multa.Id); // Paga a primeira vez

            Assert.Throws<InvalidOperationException>(() => _gerMultas.PagarMulta(multa.Id));
        }

        [Test]
        public void PagarMulta_IdInexistente_LancaExcecao()
        {
            Assert.Throws<KeyNotFoundException>(() => _gerMultas.PagarMulta(9999));
        }

        // --- Buscas e Totais ---

        [Test]
        public void UsuarioPossuiMultaPendente_SemMultas_RetornaFalso()
        {
            Assert.That(_gerMultas.UsuarioPossuiMultaPendente(9999), Is.False);
        }

        [Test]
        public void UsuarioPossuiMultaPendente_ComMultaPendente_RetornaTrue()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            _multaRepo.Adicionar(new Multa(0, 200, usuarioId, 10.00m));
            Assert.That(_gerMultas.UsuarioPossuiMultaPendente(usuarioId), Is.True);
        }

        [Test]
        public void TotalPendenteUsuario_SomaPendentes_RetornaValorCorreto()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            _multaRepo.Adicionar(new Multa(0, 201, usuarioId, 10.00m));
            _multaRepo.Adicionar(new Multa(0, 202, usuarioId, 15.00m));

            var total = _gerMultas.TotalPendenteUsuario(usuarioId);
            // Pode haver outras multas do seed, então testamos se aumentou corretamente no contexto do teste
            Assert.That(total, Is.GreaterThanOrEqualTo(25.00m));
        }

        [Test]
        public void ListarPendentes_RetornaApenasNaoPagas()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            var multa = _multaRepo.Adicionar(new Multa(0, 203, usuarioId, 10.00m));
            _gerMultas.PagarMulta(multa.Id);

            var pendentes = _gerMultas.ListarPendentes();
            Assert.That(pendentes.All(m => !m.Paga), Is.True);
        }

        [Test]
        public void ListarTodas_RetornaListaNaoNula()
        {
            var todas = _gerMultas.ListarTodas();
            Assert.That(todas, Is.Not.Null);
        }

        [Test]
        public void ListarPorUsuario_RetornaListaDoUsuarioEspecifico()
        {
            var usuarioId = _usuarioRepo.ListarTodos().First().Id;
            _multaRepo.Adicionar(new Multa(0, 204, usuarioId, 5.00m));

            var lista = _gerMultas.ListarPorUsuario(usuarioId);
            Assert.That(lista.All(m => m.UsuarioId == usuarioId), Is.True);
        }
    }
}
