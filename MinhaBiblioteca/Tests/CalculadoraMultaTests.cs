using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using MinhaBiblioteca.Services;
using NUnit.Framework;

namespace MinhaBiblioteca.Tests
{
    [TestFixture]
    public class CalculadoraMultaTests
    {
        private CalculadoraMulta _calculadora;

        [SetUp]
        public void Setup()
        {
            _calculadora = new CalculadoraMulta();
        }

        // --- ObterValorPorDia ---

        [Test]
        public void ObterValorPorDia_Professor_RetornaValorReduzido()
        {
            var valor = _calculadora.ObterValorPorDia(TipoUsuario.Professor);
            Assert.That(valor, Is.EqualTo(CalculadoraMulta.ValorPorDiaProfessor));
        }

        [Test]
        public void ObterValorPorDia_Aluno_RetornaValorPadrao()
        {
            var valor = _calculadora.ObterValorPorDia(TipoUsuario.Aluno);
            Assert.That(valor, Is.EqualTo(CalculadoraMulta.ValorPorDiaPadrao));
        }

        [Test]
        public void ObterValorPorDia_Visitante_RetornaValorPadrao()
        {
            var valor = _calculadora.ObterValorPorDia(TipoUsuario.Visitante);
            Assert.That(valor, Is.EqualTo(CalculadoraMulta.ValorPorDiaPadrao));
        }

        // --- AplicarDesconto ---

        [Test]
        public void AplicarDesconto_Aluno_AplicaDesconto10Porcento()
        {
            decimal valor = 100m;
            var resultado = _calculadora.AplicarDesconto(valor, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(90m));
        }

        [Test]
        public void AplicarDesconto_Professor_NaoAplicaDesconto()
        {
            decimal valor = 100m;
            var resultado = _calculadora.AplicarDesconto(valor, TipoUsuario.Professor);
            Assert.That(resultado, Is.EqualTo(100m));
        }

        [Test]
        public void AplicarDesconto_Visitante_NaoAplicaDesconto()
        {
            decimal valor = 50m;
            var resultado = _calculadora.AplicarDesconto(valor, TipoUsuario.Visitante);
            Assert.That(resultado, Is.EqualTo(50m));
        }

        // --- IsIsento ---

        [Test]
        public void IsIsento_Aluno_RetornaFalso()
        {
            Assert.That(_calculadora.IsIsento(TipoUsuario.Aluno), Is.False);
        }

        [Test]
        public void IsIsento_Professor_RetornaFalso()
        {
            Assert.That(_calculadora.IsIsento(TipoUsuario.Professor), Is.False);
        }

        // --- CalcularMultaPorDias ---

        [Test]
        public void CalcularMultaPorDias_ZeroDias_RetornaZero()
        {
            var resultado = _calculadora.CalcularMultaPorDias(0, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(0m));
        }

        [Test]
        public void CalcularMultaPorDias_DiasNegativos_RetornaZero()
        {
            var resultado = _calculadora.CalcularMultaPorDias(-5, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(0m));
        }

        [Test]
        public void CalcularMultaPorDias_1Dia_Aluno_RetornaValorCorreto()
        {
            // 1 dia * R$2,50 * 0,90 (desconto aluno) = R$2,25
            var resultado = _calculadora.CalcularMultaPorDias(1, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(2.25m));
        }

        [Test]
        public void CalcularMultaPorDias_5Dias_Professor_RetornaValorCorreto()
        {
            // 5 dias * R$1,00 = R$5,00 (professor sem desconto)
            var resultado = _calculadora.CalcularMultaPorDias(5, TipoUsuario.Professor);
            Assert.That(resultado, Is.EqualTo(5.00m));
        }

        [Test]
        public void CalcularMultaPorDias_10Dias_Visitante_RetornaValorCorreto()
        {
            // 10 dias * R$2,50 = R$25,00 (visitante sem desconto)
            var resultado = _calculadora.CalcularMultaPorDias(10, TipoUsuario.Visitante);
            Assert.That(resultado, Is.EqualTo(25.00m));
        }

        // --- CalcularMultaMaxima ---

        [Test]
        public void CalcularMultaMaxima_AcimaDe30Dias_LimitaEm30Dias()
        {
            var resultado30 = _calculadora.CalcularMultaMaxima(30, TipoUsuario.Visitante);
            var resultado60 = _calculadora.CalcularMultaMaxima(60, TipoUsuario.Visitante);
            Assert.That(resultado30, Is.EqualTo(resultado60));
        }

        [Test]
        public void CalcularMultaMaxima_Aluno_30Dias_RetornaValorMaximoComDesconto()
        {
            // 30 * 2,50 * 0,90 = 67,50
            var resultado = _calculadora.CalcularMultaMaxima(30, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(67.50m));
        }

        // --- CalcularMulta (com Emprestimo) ---

        [Test]
        public void CalcularMulta_SemAtraso_RetornaZero()
        {
            var emprestimo = new Emprestimo(1, 1, 1, 14);
            // DataPrevistaDevolucao é no futuro
            var resultado = _calculadora.CalcularMulta(emprestimo, TipoUsuario.Aluno);
            Assert.That(resultado, Is.EqualTo(0m));
        }
    }
}
