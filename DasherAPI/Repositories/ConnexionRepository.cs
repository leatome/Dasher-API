using DasherAPI.Data;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Repositories
{
    public class ConnexionRepository : IConnexionRepository<User>
    {
        private readonly AppDbContext _dbContext;

        public ConnexionRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> GetByMailAndPassword(string mail, string password)
        {
            if (string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password))
            {
                throw new Exception("Veuillez rentrer un email et mot de passe");
            }

            var user = await _dbContext.Users.FirstOrDefaultAsync(s => s.Email == mail);

            if (user == null)
            {
                throw new Exception("Le compte n'existe pas");
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isPasswordCorrect)
            {
                throw new Exception("Mot de passe incorrect");
            }

            return user;
        }
    }
}
