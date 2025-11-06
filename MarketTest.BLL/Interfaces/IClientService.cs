using MarketTest.BLL.DTO.Client;

namespace MarketTest.BLL.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientDTO>> GetClientsByBirthday(DateTime birthday);
        Task<List<ClientDTO>> GetLastClients(int days);
        Task<List<ClientFavCategoryDTO>> GetFavoriteCategoriesForClient(int clientId);

    }
}
