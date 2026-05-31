using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;

namespace MinhaBiblioteca.Services
{
    public class GerenciadorEmprestimos
    {
        private readonly EmprestimoRepository _emprestimoRepo;
        private readonly LivroRepository _livroRepo;
        private readonly UsuarioRepository _usuarioRepo;
        private readonly GerenciadorUsuarios _gerUsuarios;
        private readonly GerenciadorMultas _gerMultas;

        public GerenciadorEmprestimos(
            EmprestimoRepository emprestimoRepo,
            LivroRepository livroRepo,
            UsuarioRepository usuarioRepo,
            GerenciadorUsuarios gerUsuarios,
            GerenciadorMultas gerMultas)
        {
            _emprestimoRepo = emprestimoRepo;
            _livroRepo = livroRepo;
            _usuarioRepo = usuarioRepo;
            _gerUsuarios = gerUsuarios;
            _gerMultas = gerMultas;
        }

        public Emprestimo RealizarEmprestimo(int usuarioId, int livroId, int diasPrazo = 14)
        {
            var usuario = _usuarioRepo.BuscarPorId(usuarioId)
                ?? throw new KeyNotFoundException("Usuário não encontrado.");

            var livro = _livroRepo.BuscarPorId(livroId)
                ?? throw new KeyNotFoundException("Livro não encontrado.");

            if (!VerificarDisponibilidade(livroId))
                throw new InvalidOperationException("Livro não está disponível para empréstimo.");

            if (!VerificarLimiteUsuario(usuarioId))
                throw new InvalidOperationException("Usuário atingiu o limite de empréstimos.");

            if (_gerMultas.UsuarioPossuiMultaPendente(usuarioId))
                throw new InvalidOperationException("Usuário possui multa pendente. Regularize antes de novo empréstimo.");

            var emprestimo = new Emprestimo(0, livroId, usuarioId, diasPrazo);
            livro.Disponivel = false;
            _livroRepo.Atualizar(livro);

            return _emprestimoRepo.Adicionar(emprestimo);
        }

        public Emprestimo DevolverLivro(int emprestimoId)
        {
            var emprestimo = _emprestimoRepo.BuscarPorId(emprestimoId)
                ?? throw new KeyNotFoundException("Empréstimo não encontrado.");

            if (emprestimo.Status == StatusEmprestimo.Devolvido)
                throw new InvalidOperationException("Este empréstimo já foi encerrado.");

            emprestimo.DataDevolucaoReal = DateTime.Now;
            emprestimo.Status = StatusEmprestimo.Devolvido;

            var livro = _livroRepo.BuscarPorId(emprestimo.LivroId);
            if (livro != null)
            {
                livro.Disponivel = true;
                _livroRepo.Atualizar(livro);
            }

            if (emprestimo.DiasAtraso() > 0)
                _gerMultas.GerarMulta(emprestimo);

            _emprestimoRepo.Atualizar(emprestimo);
            return emprestimo;
        }

        public bool VerificarDisponibilidade(int livroId)
        {
            var livro = _livroRepo.BuscarPorId(livroId);
            return livro != null && livro.Disponivel;
        }

        public bool VerificarLimiteUsuario(int usuarioId)
        {
            var usuario = _usuarioRepo.BuscarPorId(usuarioId);
            if (usuario == null) return false;

            int limite = _gerUsuarios.ObterLimiteEmprestimo(usuario);
            int ativos = _emprestimoRepo.ListarAtivos().Count(e => e.UsuarioId == usuarioId);
            return ativos < limite;
        }

        public List<Emprestimo> ListarAtivos()
        {
            var emprestimos = _emprestimoRepo.ListarAtivos();
            AtualizarStatusAtrasados(emprestimos);
            return emprestimos;
        }

        public List<Emprestimo> ListarPorUsuario(int usuarioId)
        {
            return _emprestimoRepo.ListarPorUsuario(usuarioId);
        }

        public List<Emprestimo> ListarAtrasados()
        {
            return _emprestimoRepo.ListarAtrasados();
        }

        public List<Emprestimo> ListarTodos()
        {
            return _emprestimoRepo.ListarTodos();
        }

        private void AtualizarStatusAtrasados(List<Emprestimo> emprestimos)
        {
            foreach (var e in emprestimos.Where(e => e.EstaAtrasado() && e.Status == StatusEmprestimo.Ativo))
            {
                e.Status = StatusEmprestimo.Atrasado;
                _emprestimoRepo.Atualizar(e);
            }
        }
    }
}
