using Microsoft.EntityFrameworkCore;
using pruebaC.Domain;
using pruebaC.Domain.Entities;

namespace pruebaC.infraestrucutre
{
    public class ClientRepository : IClientRepository
    {
        private readonly ClientContext _context;

        public ClientRepository(ClientContext context)
        {
            _context = context;
        }

        public async Task AddClient(Client client)
        {
            _context.AddAsync(client);
            await _context.SaveChangesAsync();
        }

        public async Task<Client> DeletClient(int id)
        {
            var clientFounded = await _context.Client.FindAsync(id);
            if (clientFounded == null)
            {
                return null;
            }
            else {

                _context.Client.Remove(clientFounded);
                await _context.SaveChangesAsync();
                
            }
            return clientFounded;
        }

        public async Task<IEnumerable<Client>> GetAllClient() => await _context.Client.ToListAsync();

        public async Task UpdateClient(Client client)
        {
            _context.Update(client);
            await _context.SaveChangesAsync();
        }
    }
}
