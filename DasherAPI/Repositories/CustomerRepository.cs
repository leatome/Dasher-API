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
                var mail = await _dbContext.Customers.FirstOrDefaultAsync(s => s.Email == customer.Email);

                if (mail != null)
                {
                    Console.WriteLine("Mail already exist");
                    return;
                }

                //verifie si le pseudo est deja pris
                var pseudo = await _dbContext.Customers.FirstOrDefaultAsync(s => s.Pseudo == customer.Pseudo);

                if (pseudo != null)
                {
                    Console.WriteLine("Pseudo already exist");
                    return;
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
                Console.WriteLine("Company not found");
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

        public async Task<Customer> GetByMailAndPassword(string mail, string password)
        {
            var customer = await _dbContext.Customers.FirstOrDefaultAsync(s => s.Email == mail);

            if (customer == null) 
            { 
                Console.WriteLine("Le compte n'existe pas");
                return null;
            }

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, customer.Password);

            if (!isPasswordCorrect)
            {
                return null;
            }

            return customer;
        }

        public async Task Update(Customer entity)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == entity.Id_User);

            //si l'entité n'existe pas dans la base de données
            if (customer != null)
            {
                customer.Id_User = entity.Id_User;
                customer.Name = entity.Name;
                customer.Pseudo = entity.Pseudo;
                customer.Password = entity.Password;
                customer.Number = entity.Number;
                customer.Email = entity.Email;
                customer.Birthday = entity.Birthday;
                customer.Photo = entity.Photo;

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Customer not found");
            }
        }
    }
}
