using PapaiNoel.Data;
using PapaiNoel.Domain;

namespace PapaiNoel.Application
{
    public interface ICartinhaService
    {
        void Create(Cartinha c);
        List<Cartinha> GetAll();
    }
}

namespace PapaiNoel.Application
{
    public class CartinhaService : ICartinhaService
    {
        private readonly ICartinhaRepository _repo;

        public CartinhaService(ICartinhaRepository repo)
        {
            _repo = repo;
        }

        public void Create(Cartinha c)
        {
            // validações
            if (string.IsNullOrWhiteSpace(c.NomeCrianca) || c.NomeCrianca.Length < 3)
                throw new Exception("Nome inválido");

            if (c.Idade > 15)
                throw new Exception("Idade deve ser menor que 15");

            if (string.IsNullOrWhiteSpace(c.Texto) || c.Texto.Length > 500)
                throw new Exception("Texto inválido");

            _repo.Add(c);
        }

        public List<Cartinha> GetAll()
        {
            return _repo.GetAll();
        }
    }
}
