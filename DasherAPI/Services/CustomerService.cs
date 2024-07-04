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

            string pathDBphoto = Path.Combine("Images", customerDTO.Photo.FileName);

            //Directory.GetCurrentDirectory() retourne le chemin du dossier de l'application -> C:\...\DasherAPI\DasherAPI
            //ajout Images au chemin -> C:\...\DasherAPI\DasherAPI\Images
            var DirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Images");

            //si le dossier existe ou non, s'il n'existe pas, on le crée
            if (!Directory.Exists(DirectoryPath))
            {
                Directory.CreateDirectory(DirectoryPath);
            }

            //ajoute le nom du fichier -> C:\...\DasherAPI\DasherAPI\Images\fileName
            string filePath = Path.Combine(DirectoryPath, customerDTO.Photo.FileName);

            //crée un fichier à l'emplacement filePath et copie le contenu du fichier photo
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
            string PathDB = Path.Combine("Images", filePath);

            if (customerDTO.Photo != null)
            {
                var DirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Images");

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
