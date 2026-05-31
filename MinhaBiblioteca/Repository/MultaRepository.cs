using MinhaBiblioteca.Model;

namespace MinhaBiblioteca.Repository
{
    public class MultaRepository
    {
        private readonly List<Multa> _multas;
        private int _proximoId;

        public MultaRepository()
        {
            _multas = new List<Multa>();
            _proximoId = 1;
        }

        public Multa Adicionar(Multa multa)
        {
            multa.Id = _proximoId++;
            _multas.Add(multa);
            return multa;
        }

        public Multa BuscarPorId(int id)
        {
            return _multas.FirstOrDefault(m => m.Id == id);
        }

        public List<Multa> ListarTodas()
        {
            return new List<Multa>(_multas);
        }

        public List<Multa> ListarPendentes()
        {
            return _multas.Where(m => !m.Paga).ToList();
        }

        public List<Multa> ListarPorUsuario(int usuarioId)
        {
            return _multas.Where(m => m.UsuarioId == usuarioId).ToList();
        }

        public Multa BuscarPorEmprestimo(int emprestimoId)
        {
            return _multas.FirstOrDefault(m => m.EmprestimoId == emprestimoId);
        }

        public bool Atualizar(Multa multa)
        {
            var index = _multas.FindIndex(m => m.Id == multa.Id);
            if (index < 0) return false;
            _multas[index] = multa;
            return true;
        }
    }
}
