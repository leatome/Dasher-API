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

        public async Task Create(CompanyDTO entity)
        {
            try
            {
                Company company = new Company
                {
                    Name = entity.Name,
                    Password = entity.Password,
                    Number = entity.Number,
                    Email = entity.Email,
                    Birthday = entity.Birthday,
                    Photo = entity.Photo,
                    Description = entity.Description,
                    Kbis = entity.Kbis
                };

                _dbContext.Companies.Add(company);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating company: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                throw;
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

        public async Task Update(Company entity)
        {
            var company = _dbContext.Companies.FirstOrDefault(s => s.Id_User == entity.Id_User);

            //si l'entité n'existe pas dans la base de données
            if (company != null)
            {
                company.Id_User = entity.Id_User;
                company.Name = entity.Name;
                company.Password = entity.Password;
                company.Number = entity.Number;
                company.Email = entity.Email;
                company.Birthday = entity.Birthday;
                company.Photo = entity.Photo;
                company.Description = entity.Description;
                company.Kbis = entity.Kbis;

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Company not found");
            }
        }
    }
}
