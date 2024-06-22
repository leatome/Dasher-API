using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class CustomerService
    {
        public Customer CustomerMappingService(CustomerDTO customerDTO)
        {
            string password = customerDTO.Password;

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            var DirectoryPath = Path.Combine("/Images");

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
                Photo = filePath
            };
        }
    }
}
