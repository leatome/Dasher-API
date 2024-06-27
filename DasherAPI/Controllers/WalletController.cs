using DasherAPI.DTO;
using DasherAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetWalletByUserId(int userId)
        {
            var wallet = await _walletService.GetWalletByUserId(userId);
            if (wallet == null) return NotFound();
            return Ok(wallet);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdateWallet([FromBody] WalletDTO walletDto)
        {
            var result = await _walletService.AddOrUpdateWallet(walletDto);
            return Ok(result);
        }
    }

}
