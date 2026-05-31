using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;

namespace MinhaBiblioteca.Repository
{
    public class EmprestimoRepository
    {
        private readonly List<Emprestimo> _emprestimos;
        private int _proximoId;

        public EmprestimoRepository()
        {
            _emprestimos = new List<Emprestimo>();
            _proximoId = 1;
        }

        public Emprestimo Adicionar(Emprestimo emprestimo)
        {
            emprestimo.Id = _proximoId++;
            _emprestimos.Add(emprestimo);
            return emprestimo;
        }

        public Emprestimo BuscarPorId(int id)
        {
            return _emprestimos.FirstOrDefault(e => e.Id == id);
        }

        public List<Emprestimo> ListarTodos()
        {
            return new List<Emprestimo>(_emprestimos);
        }

        public List<Emprestimo> ListarAtivos()
        {
            return _emprestimos.Where(e => e.Status == StatusEmprestimo.Ativo || e.Status == StatusEmprestimo.Atrasado).ToList();
        }

        public List<Emprestimo> ListarPorUsuario(int usuarioId)
        {
            return _emprestimos.Where(e => e.UsuarioId == usuarioId).ToList();
        }

        public List<Emprestimo> ListarPorLivro(int livroId)
        {
            return _emprestimos.Where(e => e.LivroId == livroId).ToList();
        }

        public List<Emprestimo> ListarAtrasados()
        {
            return _emprestimos.Where(e => e.EstaAtrasado()).ToList();
        }

        public bool Atualizar(Emprestimo emprestimo)
        {
            var index = _emprestimos.FindIndex(e => e.Id == emprestimo.Id);
            if (index < 0) return false;
            _emprestimos[index] = emprestimo;
            return true;
        }
    }
}
