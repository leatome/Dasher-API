using DasherAPI.DTO;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository<User> _UserRepository;

        public UserController(IUserRepository<User> UserRepository)
        {
            _UserRepository = UserRepository;
        }

        [HttpGet]

        public Task<IEnumerable<User>> getAllUser()
        {
            return _UserRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getUser(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            var User = await _UserRepository.GetById(id);
            if (User == null)
            {
                return NotFound();
            }
            return Ok(User);
        }

        [HttpDelete]
        public IActionResult DeleteUser(User id)
        {
            try
            {
                _UserRepository.Delete(id);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        public IActionResult createUser(UserDTO User)
        {
            try
            {
                _UserRepository.Create(User);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public IActionResult UpdateUser(User User)
        {
            try
            {
                _UserRepository.Update(User);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}