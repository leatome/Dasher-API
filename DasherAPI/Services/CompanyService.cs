using DasherAPI.Data;
using DasherAPI.DTO;
using DasherAPI.Modele;
using Microsoft.EntityFrameworkCore;

namespace DasherAPI.Services
{
    public class CompanyService
    {
        private readonly AppDbContext _dbContext;

        public CompanyService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public Company CompanyMappingService(CompanyDTO companyDTO)
        {
            string password = companyDTO.Password;

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            string pathDBphoto = Path.Combine("Images", companyDTO.Photo.FileName);
            string pathDBKbis = Path.Combine("Kbis", companyDTO.Kbis.FileName);

            //Dossier imgages
            var DirectoryPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "Video", "resources", "Images");

            if (!Directory.Exists(DirectoryPhotoPath))
            {
                Directory.CreateDirectory(DirectoryPhotoPath);
            }

            string photoPath = Path.Combine(DirectoryPhotoPath, companyDTO.Photo.FileName);

            var streamPhoto = new FileStream(photoPath, FileMode.Create);
            companyDTO.Photo.CopyTo(streamPhoto);


            //Dossier Kbis
            var DirectoryKbisPath = Path.Combine(Directory.GetCurrentDirectory(), "Video", "resources", "Kbis");

            if (!Directory.Exists(DirectoryKbisPath))
            {
                Directory.CreateDirectory(DirectoryKbisPath);
            }

            string KbisPath = Path.Combine(DirectoryKbisPath, companyDTO.Kbis.FileName);

            var streamKbis = new FileStream(KbisPath, FileMode.Create);
            companyDTO.Kbis.CopyTo(streamKbis);

            return new Company
            {
                Name = companyDTO.Name,
                Password = password,
                Number = companyDTO.Number,
                Email = companyDTO.Email,
                Birthday = companyDTO.Birthday,
                Photo = pathDBphoto,
                Description = companyDTO.Description,
                Kbis = pathDBKbis
            };
        }

        public Company UpdatePhotoMappingService(CompanyUpdatePhotoDTO companyDTO)
        {
            var company = _dbContext.Companies.FirstOrDefault(s => s.Id_User == companyDTO.id_User);

            string photoPath = companyDTO.Photo.FileName;
            string PathDB = Path.Combine("Images", photoPath);

            //Dossier imgages
            if (companyDTO.Photo != null)
            {
                var DirectoryPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "Video", "resources", "Images");

                if (!Directory.Exists(DirectoryPhotoPath))
                {
                    Directory.CreateDirectory(DirectoryPhotoPath);
                }

                photoPath = Path.Combine(DirectoryPhotoPath, photoPath);

                var streamPhoto = new FileStream(photoPath, FileMode.Create);
                companyDTO.Photo.CopyTo(streamPhoto);
            }

            return new Company
            {
                Id_User = companyDTO.id_User,
                Photo = PathDB
            };
        }

        public Company UpdateMappingService(CompanyUpdateDTO companyDTO)
        {
            return new Company
            {
                Id_User = companyDTO.id_User,
                Name = companyDTO.Name,
                Number = companyDTO.Number,
                Email = companyDTO.Email,
                Birthday = companyDTO.Birthday,
                Description = companyDTO.Description
            };
        }
    }
}
