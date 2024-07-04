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

        [HttpPost("{Name}&{Password}&{Number}&{Email}&{Birthday}&{Description}")]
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

        [HttpPut("{id}&{password}")]
        public async Task<IActionResult> UpdateCompany(int id, string password)
        {
            try
            {
                await _CompanyRepository.UpdatePassword(id, password);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("/UpdateCompanyPhoto/{Id}")]
        public async Task<IActionResult> UpdateCompanyPhoto(CompanyUpdatePhotoDTO companyDTO)
        {
            try
            {
                var Company = _CompanyService.UpdatePhotoMappingService(companyDTO);
                await _CompanyRepository.UpdatePhoto(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("/UpdateCompany/")]
        public async Task<IActionResult> UpdateCompanyWithoutPasswordPhoto(CompanyUpdateDTO companyDTO)
        {
            try
            {
                var Company = _CompanyService.UpdateMappingService(companyDTO);
                await _CompanyRepository.UpdateWithoutPasswordPhoto(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}