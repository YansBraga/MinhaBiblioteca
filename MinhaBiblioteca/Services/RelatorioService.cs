using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;

namespace MinhaBiblioteca.Services
{
    public class RelatorioService
    {
        private readonly EmprestimoRepository _emprestimoRepo;
        private readonly LivroRepository _livroRepo;
        private readonly UsuarioRepository _usuarioRepo;
        private readonly MultaRepository _multaRepo;

        public RelatorioService(
            EmprestimoRepository emprestimoRepo,
            LivroRepository livroRepo,
            UsuarioRepository usuarioRepo,
            MultaRepository multaRepo)
        {
            _emprestimoRepo = emprestimoRepo;
            _livroRepo = livroRepo;
            _usuarioRepo = usuarioRepo;
            _multaRepo = multaRepo;
        }

        public List<(Livro Livro, int Quantidade)> LivrosMaisEmprestados(int top = 5)
        {
            var todos = _emprestimoRepo.ListarTodos();
            return todos
                .GroupBy(e => e.LivroId)
                .Select(g => (Livro: _livroRepo.BuscarPorId(g.Key), Quantidade: g.Count()))
                .Where(x => x.Livro != null)
                .OrderByDescending(x => x.Quantidade)
                .Take(top)
                .ToList();
        }

        public List<Emprestimo> EmprestimosAtrasados()
        {
            return _emprestimoRepo.ListarAtrasados();
        }

        public List<Emprestimo> HistoricoUsuario(int usuarioId)
        {
            return _emprestimoRepo.ListarPorUsuario(usuarioId);
        }

        public ResumoGeral ResumoGeral()
        {
            return new ResumoGeral
            {
                TotalLivros = _livroRepo.ListarTodos().Count,
                LivrosDisponiveis = _livroRepo.ListarDisponiveis().Count,
                TotalUsuarios = _usuarioRepo.ListarTodos().Count,
                EmprestimosAtivos = _emprestimoRepo.ListarAtivos().Count,
                EmprestimosAtrasados = _emprestimoRepo.ListarAtrasados().Count,
                MultasPendentes = _multaRepo.ListarPendentes().Count,
                TotalMultasPendentes = _multaRepo.ListarPendentes().Sum(m => m.Valor)
            };
        }
    }

    public class ResumoGeral
    {
        public int TotalLivros { get; set; }
        public int LivrosDisponiveis { get; set; }
        public int TotalUsuarios { get; set; }
        public int EmprestimosAtivos { get; set; }
        public int EmprestimosAtrasados { get; set; }
        public int MultasPendentes { get; set; }
        public decimal TotalMultasPendentes { get; set; }
    }
}
