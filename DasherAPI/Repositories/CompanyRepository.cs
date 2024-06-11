using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DasherAPI.Repositories
{
    public class CompanyRepository : ICompanyRepository<Company>
    {
        private readonly AppDbContext _dbContext;

        public CompanyRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(Company company)
        {
            try
            {
                //verifie si l'entité existe déjà dans la base de données
                var mail = await _dbContext.Companies.FirstOrDefaultAsync(s => s.Email == company.Email);

                if (mail != null)
                {
                    Console.WriteLine("Mail already exist");
                    return;
                }

                //verifie si le nom est deja pris
                var name = await _dbContext.Companies.FirstOrDefaultAsync(s => s.Name == company.Name);

                if (name != null)
                {
                    Console.WriteLine("Name already exist");
                    return;
                }

                _dbContext.Companies.Add(company);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        /*public async Task Delete(Company company)
        {
            if (company != null)
            {
                _dbContext.Companies.Remove(company);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Company not found");
            }
        }*/

        public async Task Delete(int id)
        {
            //cherche l'entité dans la base de données
            var company = await _dbContext.Companies.FindAsync(id);
            if (company != null)
            {
                _dbContext.Companies.Remove(company);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Company not found");
            }
        }

        public async Task<IEnumerable<Company>> GetAll()
        {
            return await _dbContext.Companies.ToListAsync(); ;
        }

        public async Task<Company> GetById(int id)
        {
            return await _dbContext.Companies.FirstOrDefaultAsync(s => s.Id_User == id);
        }

        public async Task<Company> GetByMailAndPassword(string mail, string password)
        {
            var company = await _dbContext.Companies.FirstOrDefaultAsync(s => s.Email == mail);

            if (company == null)
            {
                Console.WriteLine("Le compte n'existe pas");
                return null;
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, company.Password);

            if (!isPasswordCorrect)
            {
                return null;
            }

            return company;
        }

        public async Task Update(Company entity)
        {
            var company = _dbContext.Companies.FirstOrDefault(s => s.Id_User == entity.Id_User);

            //si l'entité n'existe pas dans la base de données
            if (company != null)
            {
                company.Name = entity.Name;
                company.Password = entity.Password;
                company.Number = entity.Number;
                company.Email = entity.Email;
                company.Birthday = entity.Birthday;
                company.Photo = entity.Photo;
                company.Description = entity.Description;
                company.Kbis = entity.Kbis;
                company.Address = null;

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Company not found");
            }
        }
    }
}
