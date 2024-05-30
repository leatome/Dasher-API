using DasherAPI.Interfaces;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class TokenService
    {
        private readonly ITokenService<Token> _TokenService;

        public TokenService(ITokenService<Token> TokenService)
        {
            _TokenService = TokenService;
        }

        public async Task<Token> GetById(int id)
        {
            return await _TokenService.GetById(id);
        }

        public void Delete(Token token)
        {
            _TokenService.Delete(token);
        }

        public void Create(Token token)
        {
            _TokenService.Create(token);
        }

        public void Update(Token token)
        {
            _TokenService.Update(token);
        }
    }
}
