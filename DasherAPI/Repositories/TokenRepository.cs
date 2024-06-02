using DasherAPI.Interfaces;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class TokenRepository
    {
        private readonly ITokenRepository<Token> _TokenRepository;

        public TokenRepository(ITokenRepository<Token> TokenRepository)
        {
            _TokenRepository = TokenRepository;
        }

        public async Task<Token> GetById(int id)
        {
            return await _TokenRepository.GetById(id);
        }

        public void Delete(Token token)
        {
            _TokenRepository.Delete(token);
        }

        public void Create(Token token)
        {
            _TokenRepository.Create(token);
        }

        public void Update(Token token)
        {
            _TokenRepository.Update(token);
        }
    }
}
