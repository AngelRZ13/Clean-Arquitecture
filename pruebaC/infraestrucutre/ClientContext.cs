using Microsoft.EntityFrameworkCore;
using pruebaC.Domain.Entities;

namespace pruebaC.infraestrucutre
{
    public class ClientContext(DbContextOptions<ClientContext> options) : DbContext(options)
    {
        public DbSet<Client> Client { get; set; } = default!;

    }
}
