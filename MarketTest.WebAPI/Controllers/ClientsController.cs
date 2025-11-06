using MarketTest.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MarketTest.WebAPI.Controllers
{
    [Route("[controller]")]
    public class ClientsController: ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet("last/{days:int}", Name = nameof(GetLastClientsForDays))]
        public async Task<IActionResult> GetLastClientsForDays(int days)
        {
            var clients = await _clientService.GetLastClients(days);
            return Ok(clients);
        }

        [HttpGet("birthday", Name = nameof(GetClientsByBirthday))]
        public async Task<IActionResult> GetClientsByBirthday([FromQuery] string date)
        {
            if (!DateTime.TryParseExact(date, "dd-MM", null, System.Globalization.DateTimeStyles.None, out var parsedDate))
                return BadRequest("Invalid date format. Use 'dd-MM'.");

            var day = parsedDate.Day;
            var month = parsedDate.Month;

            var clients = await _clientService.GetClientsByBirthday(new DateTime(DateTime.UtcNow.Year, month, day));

            return Ok(clients);
        }

        [HttpGet("{id:int}/favorites", Name = nameof(GetFavoriteCategoriesForClient))]
        public async Task<IActionResult> GetFavoriteCategoriesForClient(int id)
        {
            var categories = await _clientService.GetFavoriteCategoriesForClient(id);
            return Ok(categories);
        }
    }
}
