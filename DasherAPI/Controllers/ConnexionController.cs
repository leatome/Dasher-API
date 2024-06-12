using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class ConnexionController : ControllerBase
    {
        private readonly IConnexionRepository<User> _ConnexionRepository;

        public ConnexionController(IConnexionRepository<User> ConnexionRepository)
        {
            _ConnexionRepository = ConnexionRepository;
        }

        [HttpPost("{mail}&{password}")]
        public async Task<IActionResult> getConnexion(string mail, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("Veuillez rentrer un email et mot de passe");
                    return BadRequest();
                }

                var Customer = await _ConnexionRepository.GetByMailAndPassword(mail, password);
                return Ok(Customer);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
