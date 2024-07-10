using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _dbContext;

        public CustomerService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Customer CustomerMappingService(CustomerDTO customerDTO)
        {
            string password = customerDTO.Password;

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            string pathDBphoto = Path.Combine("Video", "resources", "Images", customerDTO.Photo.FileName);

            var DirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Video", "resources", "Images");

            if (!Directory.Exists(DirectoryPath))
            {
                Directory.CreateDirectory(DirectoryPath);
            }

            string filePath = Path.Combine(DirectoryPath, customerDTO.Photo.FileName);

            var stream = new FileStream(filePath, FileMode.Create);
            customerDTO.Photo.CopyTo(stream);

            return new Customer
            {
                Name = customerDTO.Name,
                Pseudo = customerDTO.Pseudo,
                Password = password,
                Number = customerDTO.Number,
                Email = customerDTO.Email,
                Birthday = customerDTO.Birthday,
                Photo = pathDBphoto
            };
        }

        public Customer UpdatePhotoMappingService(CustomerUpdatePhotoDTO customerDTO)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == customerDTO.id_User);

            string filePath = customerDTO.Photo.FileName;
            string PathDB = Path.Combine("Video", "resources", "Images", filePath);

            if (customerDTO.Photo != null)
            {
                var DirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Video", "resources", "Images");

                if (!Directory.Exists(DirectoryPath))
                {
                    Directory.CreateDirectory(DirectoryPath);
                }

                filePath = Path.Combine(DirectoryPath, filePath);

                var stream = new FileStream(filePath, FileMode.Create);
                customerDTO.Photo.CopyTo(stream);
            }

            return new Customer
            {
                Id_User = customerDTO.id_User,
                Photo = PathDB
            };
        }

        public Customer UpdateMappingService(CustomerUpdateDTO customerDTO)
        {
            var customer = _dbContext.Customers.FirstOrDefault(s => s.Id_User == customerDTO.id_User);

            return new Customer
            {
                Id_User = customerDTO.id_User,
                Name = customerDTO.Name,
                Pseudo = customerDTO.Pseudo,
                Number = customerDTO.Number,
                Email = customerDTO.Email,
                Birthday = customerDTO.Birthday
            };
        }
    }
}
