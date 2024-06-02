using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;
using DasherAPI.Interfaces;

namespace DasherAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository<Customer>
    {
        private readonly AppDbContext _dbContext;

        public CustomerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(CustomerDTO entity)
        {
            Customer customerDTO = new Customer
            {
                Name = entity.Name,
                Pseudo = entity.Pseudo,
                Password = entity.Password,
                Number = entity.Number,
                Email = entity.Email,
                Birthday = entity.Birthday,
                Photo = entity.Photo
            };

            _dbContext.Customers.Add(customerDTO);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Customer id)
        {
            if (id != null)
            {
                _dbContext.Customers.Remove(id);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                Console.WriteLine("Customer not found");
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

        public async Task Update(Customer entity)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == entity.Id_User);

            //si l'entité n'existe pas dans la base de données
            if (customer != null)
            {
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
