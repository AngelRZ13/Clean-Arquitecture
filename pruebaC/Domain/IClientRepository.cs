using pruebaC.Domain.Entities;

namespace pruebaC.Domain
{
    //2
    public interface IClientRepository
    {
        //get
        public Task<IEnumerable<Client>> GetAllClient();
        //post
        public Task AddClient(Client client);
        //put
        public Task UpdateClient(Client client);    
        //delete
        public Task<Client> DeletClient(int id);
    }
}
