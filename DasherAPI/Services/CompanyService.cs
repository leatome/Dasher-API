using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class CompanyService
    {

        public Company CompanyMappingService(CompanyDTO companyDTO)
        {
            string password = companyDTO.Password;

            string salt = BCrypt.Net.BCrypt.GenerateSalt(15);
            password = BCrypt.Net.BCrypt.HashPassword(password, salt);

            var DirectoryPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "Images");

            if (!Directory.Exists(DirectoryPhotoPath))
            {
                Directory.CreateDirectory(DirectoryPhotoPath);
            }

            string photoPath = Path.Combine(DirectoryPhotoPath, companyDTO.Photo.FileName);

            var streamPhoto = new FileStream(photoPath, FileMode.Create);
            companyDTO.Photo.CopyTo(streamPhoto);


            var DirectoryKbisPath = Path.Combine(Directory.GetCurrentDirectory(), "Kbis");

            if (!Directory.Exists(DirectoryKbisPath))
            {
                Directory.CreateDirectory(DirectoryKbisPath);
            }

            string KbisPath = Path.Combine(DirectoryPhotoPath, companyDTO.Kbis.FileName);

            var streamKbis = new FileStream(KbisPath, FileMode.Create);
            companyDTO.Photo.CopyTo(streamKbis);

            return new Company
            {
                Name = companyDTO.Name,
                Password = password,
                Number = companyDTO.Number,
                Email = companyDTO.Email,
                Birthday = companyDTO.Birthday,
                Photo = photoPath,
                Description = companyDTO.Description,
                Kbis = KbisPath
            };
        }
    }
}
