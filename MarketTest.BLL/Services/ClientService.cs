using MarketTest.BLL.DTO.Client;
using MarketTest.BLL.Interfaces;
using MarketTest.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MarketTest.BLL.Services
{
    public class ClientService: IClientService
    {
        private readonly IClientRepository _clientRepository;
        public ClientService(IClientRepository clientRepository) 
        { 
            _clientRepository = clientRepository;
        }

        public async Task<List<ClientDTO>> GetClientsByBirthday(DateTime birthday)
        {
            return await _clientRepository
                .GetAll(x => x.BirthDate.Day == birthday.Day && x.BirthDate.Month == birthday.Month)
                .Select(x => new ClientDTO()
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Patronymic = x.Patronymic,
                })
                .ToListAsync();
        }

        public async Task<List<ClientDTO>> GetLastClients(int days)
        {
            var lastDate = DateTime.UtcNow.AddDays(-days);

            return await _clientRepository
                .GetAll(x => x.Bills.Any(x => x.CheckoutDate.Date >= lastDate.Date))
                .Select(x => new ClientDTO()
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Patronymic = x.Patronymic,
                    LastPurchaseDate = DateOnly.FromDateTime(x.Bills.Max(x => x.CheckoutDate))
                })
                .ToListAsync();
        }

        public async Task<List<ClientFavCategoryDTO>> GetFavoriteCategoriesForClient(int clientId)
        {
            return await _clientRepository
                .GetAll(c => c.Id == clientId)
                .SelectMany(c => c.Bills
                    .SelectMany(b => b.BillItems
                        .Select(bi => new
                        {
                            ClientId = c.Id,
                            Category = bi.Product.Category,
                            Quantity = bi.Quantity
                        })))
                .GroupBy(x => new { x.ClientId, x.Category })
                .Select(g => new ClientFavCategoryDTO
                {
                    ClientId = g.Key.ClientId,
                    Category = g.Key.Category,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .ToListAsync();
        }
    }
}
