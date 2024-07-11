using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistration _registration;

        public RegistrationController(IRegistration registration)
        {
            _registration = registration;
        }

        [HttpPost("register/{videoId}/{userId}")]
        public async Task<ActionResult> RegistUser(int videoId, int userId)
        {
            await _registration.RegistUserAsync(videoId, userId);
            await _registration.SaveChangesAsync();
            return Ok();
        }
    }
}
