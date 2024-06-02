using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class TokenController : ControllerBase
    {
        private readonly ITokenRepository<Token> _TokenController;

        public TokenController(ITokenRepository<Token> TokenController)
        {
            _TokenController = TokenController;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getUser(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            var token = await _TokenController.GetById(id);
            if (token == null)
            {
                return NotFound();
            }
            return Ok(token);
        }

        [HttpDelete]
        public IActionResult DeleteUser(Token token)
        {
            try
            {
                _TokenController.Delete(token);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        public IActionResult createUser(Token token)
        {
            try
            {
                _TokenController.Create(token);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public IActionResult UpdateUser(Token token)
        {
            try
            {
                _TokenController.Update(token);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
