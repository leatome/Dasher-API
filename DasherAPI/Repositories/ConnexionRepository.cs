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
            var user = await _dbContext.Users.FirstOrDefaultAsync(s => s.Email == mail);

            if (user == null)
            {
                Console.WriteLine("Le compte n'existe pas");
                return null;
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isPasswordCorrect)
            {
                return null;
            }

            return user;
        }
    }
}
