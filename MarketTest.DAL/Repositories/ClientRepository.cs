using MarketTest.DAL.Entities;
using MarketTest.DAL.Interfaces;

namespace MarketTest.DAL.Repositories
{
    public class ClientRepository : GenericRepository<Client>, IClientRepository
    {
        public ClientRepository(AppDbContext context) : base(context)
        {
        }
    }
}
