using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;

namespace MinhaBiblioteca.Services
{
    public class CalculadoraMulta
    {
        public const decimal ValorPorDiaPadrao = 2.50m;
        public const decimal ValorPorDiaProfessor = 1.00m;
        public const decimal DescontoAluno = 0.10m;

        public decimal CalcularMulta(Emprestimo emprestimo, TipoUsuario tipoUsuario)
        {
            int dias = emprestimo.DiasAtraso();
            if (dias <= 0) return 0m;

            decimal valorDia = ObterValorPorDia(tipoUsuario);
            decimal total = dias * valorDia;
            return AplicarDesconto(total, tipoUsuario);
        }

        public decimal CalcularMultaPorDias(int diasAtraso, TipoUsuario tipoUsuario)
        {
            if (diasAtraso <= 0) return 0m;
            decimal valorDia = ObterValorPorDia(tipoUsuario);
            decimal total = diasAtraso * valorDia;
            return AplicarDesconto(total, tipoUsuario);
        }

        public decimal ObterValorPorDia(TipoUsuario tipoUsuario)
        {
            return tipoUsuario == TipoUsuario.Professor ? ValorPorDiaProfessor : ValorPorDiaPadrao;
        }

        public decimal AplicarDesconto(decimal valor, TipoUsuario tipoUsuario)
        {
            if (tipoUsuario == TipoUsuario.Aluno)
                return valor * (1 - DescontoAluno);
            return valor;
        }

        public bool IsIsento(TipoUsuario tipoUsuario)
        {
            // Nenhum tipo é isento por padrão; extensível no futuro
            return false;
        }

        public decimal CalcularMultaMaxima(int diasAtraso, TipoUsuario tipoUsuario)
        {
            // Multa máxima: 30 dias, independente do atraso real
            int diasLimitados = Math.Min(diasAtraso, 30);
            return CalcularMultaPorDias(diasLimitados, tipoUsuario);
        }
    }
}
