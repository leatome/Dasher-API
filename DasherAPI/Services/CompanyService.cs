using DasherAPI.DTO;
using DasherAPI.Modele;

namespace DasherAPI.Services
{
    public class CompanyService
    {
        public Company CompanyMappingService(CompanyDTO companyDTO)
        {
            return new Company
            {
                Name = companyDTO.Name,
                Password = companyDTO.Password,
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
