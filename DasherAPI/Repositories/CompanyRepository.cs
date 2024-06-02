using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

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
            Company CompanyDTO = new Company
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

            _dbContext.Companies.Add(CompanyDTO);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Company id)
        {
            if (id != null)
            {
                _dbContext.Companies.Remove(id);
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
