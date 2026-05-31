using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class EmprestimoModelTests
    {
        [Test]
        public void EstaAtrasado_PrazoNoFuturo_RetornaFalso()
        {
            var e = new Emprestimo(1, 1, 1, 14);
            Assert.That(e.EstaAtrasado(), Is.False);
        }

        [Test]
        public void EstaAtrasado_PrazoNoPassado_RetornaTrue()
        {
            var e = new Emprestimo
            {
                DataPrevistaDevolucao = DateTime.Now.AddDays(-5),
                Status = StatusEmprestimo.Ativo
            };
            Assert.That(e.EstaAtrasado(), Is.True);
        }

        [Test]
        public void EstaAtrasado_StatusDevolvido_RetornaFalso()
        {
            var e = new Emprestimo
            {
                DataPrevistaDevolucao = DateTime.Now.AddDays(-5),
                Status = StatusEmprestimo.Devolvido
            };
            Assert.That(e.EstaAtrasado(), Is.False);
        }

        [Test]
        public void DiasAtraso_SemAtraso_RetornaZero()
        {
            var e = new Emprestimo(1, 1, 1, 14);
            Assert.That(e.DiasAtraso(), Is.EqualTo(0));
        }

        [Test]
        public void DiasAtraso_ComAtraso_RetornaPositivo()
        {
            var e = new Emprestimo
            {
                DataPrevistaDevolucao = DateTime.Now.AddDays(-5),
                Status = StatusEmprestimo.Ativo
            };
            Assert.That(e.DiasAtraso(), Is.GreaterThan(0));
        }

        [Test]
        public void ToString_RetornaStringFormatada()
        {
            var e = new Emprestimo(1, 2, 3, 14);
            var str = e.ToString();
            Assert.That(str, Does.Contain("1"));
            Assert.That(str, Does.Contain("Livro 2"));
        }
    }

    [TestFixture]
    public class MultaModelTests
    {
        [Test]
        public void Multa_CriadaComValor_NaoEstaPaga()
        {
            var multa = new Multa(1, 1, 1, 25.00m);
            Assert.That(multa.Paga, Is.False);
        }

        [Test]
        public void Multa_ToString_ContemInformacoes()
        {
            var multa = new Multa(1, 2, 3, 25.00m);
            var str = multa.ToString();
            Assert.That(str, Does.Contain("25"));
            Assert.That(str, Does.Contain("Pendente"));
        }
    }

    [TestFixture]
    public class LivroModelTests
    {
        [Test]
        public void Livro_CriadoComConstrutorPadrao_EstaDisponivel()
        {
            var livro = new Livro();
            Assert.That(livro.Disponivel, Is.True);
        }

        [Test]
        public void Livro_ToString_ContemTituloEAutor()
        {
            var livro = new Livro(1, "Clean Code", "Robert C. Martin", "000", 2008, "Tech");
            var str = livro.ToString();
            Assert.That(str, Does.Contain("Clean Code"));
            Assert.That(str, Does.Contain("Robert C. Martin"));
        }
    }

    [TestFixture]
    public class UsuarioModelTests
    {
        [Test]
        public void Usuario_CriadoComConstrutor_TemDataCadastro()
        {
            var usuario = new Usuario(1, "Ana", "ana@email.com", "111", TipoUsuario.Aluno);
            Assert.That(usuario.DataCadastro, Is.Not.EqualTo(default(DateTime)));
        }

        [Test]
        public void Usuario_ToString_ContemNomeETipo()
        {
            var usuario = new Usuario(1, "Bruno", "bruno@email.com", "222", TipoUsuario.Professor);
            var str = usuario.ToString();
            Assert.That(str, Does.Contain("Bruno"));
            Assert.That(str, Does.Contain("Professor"));
        }
    }
}
