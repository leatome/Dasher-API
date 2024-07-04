using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;
using DasherAPI.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DasherAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository<Customer>
    {
        private readonly AppDbContext _dbContext;

        public CustomerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(Customer customer)
        {
            try
            {
                //verifie si l'entité existe déjà dans la base de données
                var mail = await _dbContext.Users.FirstOrDefaultAsync(s => s.Email == customer.Email);

                if (mail != null)
                {
                    throw new Exception("Le mail existe déjà");
                }

                //verifie si le pseudo est deja pris
                var pseudo = await _dbContext.Customers.FirstOrDefaultAsync(s => s.Pseudo == customer.Pseudo);

                if (pseudo != null)
                {
                    throw new Exception("Le pseudo est déjà pris");
                }

                _dbContext.Customers.Add(customer);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public async Task Delete(int id)
        {
            //cherche l'entité dans la base de données
            var customer = await _dbContext.Customers.FindAsync(id);
            if (customer != null)
            {
                _dbContext.Customers.Remove(customer);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception("L'utilisateur n'existe pas");
            }
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await _dbContext.Customers.ToListAsync(); ;
        }

        public async Task<Customer> GetById(int id)
        {
            return await _dbContext.Customers.FirstOrDefaultAsync(s => s.Id_User == id);
        }

        public async Task UpdatePassword(int id, string password)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == id);

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            //si l'entité n'existe pas dans la base de données
            if (customer != null)
            {
                customer.Password = password;
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception("L'utilisateur n'existe pas");
            }
        }

        public async Task UpdatePhoto(Customer entity)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == entity.Id_User);

            if (customer != null)
            {
                customer.Photo = entity.Photo;

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception("L'utilisateur n'existe pas");
            }
        }

        public async Task UpdateWithoutPasswordPhoto(Customer entity)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == entity.Id_User);
            
            if (customer != null)
            {
                customer.Name = entity.Name;
                customer.Pseudo = entity.Pseudo;
                customer.Number = entity.Number;
                customer.Email = entity.Email;
                customer.Birthday = entity.Birthday;

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception("L'utilisateur n'existe pas");
            }
        }
    }
}
