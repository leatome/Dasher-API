using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class CustomerService
    {
        public Customer CustomerMappingService(CustomerDTO customerDTO)
        {
            return new Customer
            {
                Name = customerDTO.Name,
                Pseudo = customerDTO.Pseudo,
                Password = customerDTO.Password,
                Number = customerDTO.Number,
                Email = customerDTO.Email,
                Birthday = customerDTO.Birthday,
                Photo = customerDTO.Photo
            };
        }
    }
}
