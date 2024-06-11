using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using DasherAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository<Company> _CompanyRepository;
        private readonly CompanyService _CompanyService;

        public CompanyController(ICompanyRepository<Company> CompanyRepository, CompanyService companyService)
        {
            _CompanyRepository = CompanyRepository;
            _CompanyService = companyService;
        }

        [HttpGet]

        public async Task<IEnumerable<Company>> getAllCompany()
        {
            return await _CompanyRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getCompany(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            var Company = await _CompanyRepository.GetById(id);
            if (Company == null)
            {
                return NotFound();
            }
            return Ok(Company);
        }

        [HttpPost("{mail}&{password}")]
        public async Task<IActionResult> getCompanyConnexion(string mail, string password)
        {
            if (string.IsNullOrEmpty(mail) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Veuillez rentrer un email et mot de passe");
                return BadRequest();
            }

            var Customer = await _CompanyRepository.GetByMailAndPassword(mail, password);

            if (Customer == null)
            {
                return NotFound();
            }
            return Ok(Customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }

            try
            {
                await _CompanyRepository.Delete(id);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> createCompany(CompanyDTO companyDTO)
        {
            try
            {
                var Company = _CompanyService.CompanyMappingService(companyDTO);
                await _CompanyRepository.Create(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCompany(Company Company)
        {
            try
            {
                await _CompanyRepository.Update(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}