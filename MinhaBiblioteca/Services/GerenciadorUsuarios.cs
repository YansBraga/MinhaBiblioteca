using MinhaBiblioteca.Model;
using MinhaBiblioteca.Repository;

namespace MinhaBiblioteca.Services
{
    public class GerenciadorUsuarios
    {
        private readonly UsuarioRepository _repository;
        public const int LimiteEmprestimoAluno = 3;
        public const int LimiteEmprestimoProfessor = 5;
        public const int LimiteEmprestimoVisitante = 1;

        public GerenciadorUsuarios(UsuarioRepository repository)
        {
            _repository = repository;
        }

        public Usuario CadastrarUsuario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nome))
                throw new ArgumentException("Nome não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(usuario.CPF))
                throw new ArgumentException("CPF não pode ser vazio.");
            if (_repository.BuscarPorCPF(usuario.CPF) != null)
                throw new InvalidOperationException("Já existe um usuário com este CPF.");

            return _repository.Adicionar(usuario);
        }

        public bool RemoverUsuario(int id)
        {
            if (_repository.BuscarPorId(id) == null)
                throw new KeyNotFoundException($"Usuário com ID {id} não encontrado.");
            return _repository.Remover(id);
        }

        public Usuario BuscarPorId(int id)
        {
            return _repository.BuscarPorId(id);
        }

        public List<Usuario> BuscarPorNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome de busca não pode ser vazio.");
            return _repository.BuscarPorNome(nome);
        }

        public List<Usuario> ListarTodos()
        {
            return _repository.ListarTodos();
        }

        public bool AtualizarUsuario(Usuario usuario)
        {
            if (_repository.BuscarPorId(usuario.Id) == null)
                throw new KeyNotFoundException($"Usuário com ID {usuario.Id} não encontrado.");
            return _repository.Atualizar(usuario);
        }

        public int ObterLimiteEmprestimo(Usuario usuario)
        {
            return usuario.Tipo switch
            {
                Enums.TipoUsuario.Professor => LimiteEmprestimoProfessor,
                Enums.TipoUsuario.Visitante => LimiteEmprestimoVisitante,
                _ => LimiteEmprestimoAluno
            };
        }
    }
}
