using MinhaBiblioteca.Enums;

namespace MinhaBiblioteca.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string CPF { get; set; }
        public DateTime DataCadastro { get; set; }
        public TipoUsuario Tipo { get; set; }

        public Usuario()
        {
            DataCadastro = DateTime.Now;
        }

        public Usuario(int id, string nome, string email, string cpf, TipoUsuario tipo)
        {
            Id = id;
            Nome = nome;
            Email = email;
            CPF = cpf;
            Tipo = tipo;
            DataCadastro = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nome} ({Tipo}) - {Email}";
        }
    }
}
