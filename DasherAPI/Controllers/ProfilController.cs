using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProfilController : ControllerBase
    {
        private readonly IProfil _affichageProfil;

        public ProfilController(IProfil affichageProfil)
        {
            _affichageProfil = affichageProfil;
        }

        [HttpGet("byIdCompany/{companyId}")]
        public async Task<ActionResult> SearchById(int companyId)
        {
            var video = await _affichageProfil.SearchByIdAsync(companyId);
            if (video == null)
            {
                return NotFound();
            }
            return Ok(video);
        }

        [HttpGet("byIdUser/{userId}")]
        public async Task<ActionResult> GetProductsByUserId(int userId)
        {
            var video = await _affichageProfil.GetProductsByUserIdAsync(userId);
            if (video == null)
            {
                return NotFound();
            }
            return Ok(video);
        }
    }
}
