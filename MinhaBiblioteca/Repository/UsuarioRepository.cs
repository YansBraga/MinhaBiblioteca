using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;

namespace MinhaBiblioteca.Repository
{
    public class UsuarioRepository
    {
        private readonly List<Usuario> _usuarios;
        private int _proximoId;

        public UsuarioRepository()
        {
            _usuarios = new List<Usuario>();
            _proximoId = 1;
            SeedDados();
        }

        private void SeedDados()
        {
            Adicionar(new Usuario(0, "Ana Silva", "ana@email.com", "111.222.333-44", TipoUsuario.Aluno));
            Adicionar(new Usuario(0, "Bruno Costa", "bruno@email.com", "222.333.444-55", TipoUsuario.Professor));
            Adicionar(new Usuario(0, "Carla Mendes", "carla@email.com", "333.444.555-66", TipoUsuario.Aluno));
        }

        public Usuario Adicionar(Usuario usuario)
        {
            usuario.Id = _proximoId++;
            _usuarios.Add(usuario);
            return usuario;
        }

        public bool Remover(int id)
        {
            var usuario = BuscarPorId(id);
            if (usuario == null) return false;
            _usuarios.Remove(usuario);
            return true;
        }

        public Usuario BuscarPorId(int id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> BuscarPorNome(string nome)
        {
            return _usuarios.Where(u => u.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public Usuario BuscarPorCPF(string cpf)
        {
            return _usuarios.FirstOrDefault(u => u.CPF == cpf);
        }

        public List<Usuario> ListarTodos()
        {
            return new List<Usuario>(_usuarios);
        }

        public bool Atualizar(Usuario usuario)
        {
            var index = _usuarios.FindIndex(u => u.Id == usuario.Id);
            if (index < 0) return false;
            _usuarios[index] = usuario;
            return true;
        }
    }
}
