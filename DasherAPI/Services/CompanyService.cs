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

            return new Company
            {
                Name = companyDTO.Name,
                Password = password,
                Number = companyDTO.Number,
                Email = companyDTO.Email,
                Birthday = companyDTO.Birthday,
                Photo = companyDTO.Photo,
                Description = companyDTO.Description,
                Kbis = companyDTO.Kbis
            };
        }
    }
}
