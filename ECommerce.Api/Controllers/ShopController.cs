using ECommerce.Api.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly ShopSettingsOption _shopSettings;

        public ShopController(IOptions<ShopSettingsOption> shopSettings)
        {
            _shopSettings = shopSettings.Value;
        }

        [HttpGet("info")]
        public IActionResult Info()
        {
            return Ok(_shopSettings);
        }
    }
}
