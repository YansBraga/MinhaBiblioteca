using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;

namespace MinhaBiblioteca.Services
{
    public class GerenciadorMultas
    {
        private readonly MultaRepository _multaRepo;
        private readonly UsuarioRepository _usuarioRepo;
        private readonly CalculadoraMulta _calculadora;

        public GerenciadorMultas(MultaRepository multaRepo, UsuarioRepository usuarioRepo, CalculadoraMulta calculadora)
        {
            _multaRepo = multaRepo;
            _usuarioRepo = usuarioRepo;
            _calculadora = calculadora;
        }

        public Multa GerarMulta(Emprestimo emprestimo)
        {
            var existente = _multaRepo.BuscarPorEmprestimo(emprestimo.Id);
            if (existente != null)
                return existente;

            var usuario = _usuarioRepo.BuscarPorId(emprestimo.UsuarioId);
            var tipo = usuario?.Tipo ?? TipoUsuario.Visitante;
            decimal valor = _calculadora.CalcularMulta(emprestimo, tipo);

            if (valor <= 0) return null;

            var multa = new Multa(0, emprestimo.Id, emprestimo.UsuarioId, valor);
            return _multaRepo.Adicionar(multa);
        }

        public bool PagarMulta(int multaId)
        {
            var multa = _multaRepo.BuscarPorId(multaId)
                ?? throw new KeyNotFoundException("Multa não encontrada.");

            if (multa.Paga)
                throw new InvalidOperationException("Esta multa já foi paga.");

            multa.Paga = true;
            multa.DataPagamento = DateTime.Now;
            return _multaRepo.Atualizar(multa);
        }

        public List<Multa> ListarPendentes()
        {
            return _multaRepo.ListarPendentes();
        }

        public List<Multa> ListarPorUsuario(int usuarioId)
        {
            return _multaRepo.ListarPorUsuario(usuarioId);
        }

        public List<Multa> ListarTodas()
        {
            return _multaRepo.ListarTodas();
        }

        public bool UsuarioPossuiMultaPendente(int usuarioId)
        {
            return _multaRepo.ListarPorUsuario(usuarioId).Any(m => !m.Paga);
        }

        public decimal TotalPendenteUsuario(int usuarioId)
        {
            return _multaRepo.ListarPorUsuario(usuarioId)
                .Where(m => !m.Paga)
                .Sum(m => m.Valor);
        }
    }
}
