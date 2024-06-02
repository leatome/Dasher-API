using DasherAPI.DTO;
using DasherAPI.Interfaces;
using DasherAPI.Modele;
using DasherAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DasherAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository<Company> _CompanyRepository;

        public CompanyController(ICompanyRepository<Company> CompanyRepository)
        {
            _CompanyRepository = CompanyRepository;
        }

        [HttpGet]

        public Task<IEnumerable<Company>> getAllCompany()
        {
            return _CompanyRepository.GetAll();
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

        [HttpDelete]
        public IActionResult DeleteCustomer(Company id)
        {
            try
            {
                _CompanyRepository.Delete(id);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        public IActionResult createCustomer(CompanyDTO Company)
        {
            try
            {
                _CompanyRepository.Create(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public IActionResult UpdateCustomer(Company Company)
        {
            try
            {
                _CompanyRepository.Update(Company);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}