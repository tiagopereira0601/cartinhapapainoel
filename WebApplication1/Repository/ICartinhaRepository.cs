using PapaiNoel.Domain;

namespace PapaiNoel.Data
{
    public interface ICartinhaRepository
    {
        void Add(Cartinha cartinha);
        List<Cartinha> GetAll();
    }
}


namespace PapaiNoel.Data
{
    public class CartinhaRepository : ICartinhaRepository
    {
        private static List<Cartinha> _lista = new List<Cartinha>();

        public void Add(Cartinha cartinha)
        {
            _lista.Add(cartinha);
        }

        public List<Cartinha> GetAll()
        {
            return _lista;
        }
    }
}
