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
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository<Customer> _CustomerRepository;
        private readonly CustomerService _CustomerService;

        public CustomerController(ICustomerRepository<Customer> CustomerRepository, CustomerService customerService)
        {
            _CustomerRepository = CustomerRepository;
            _CustomerService = customerService;
        }

        [HttpGet]

        public async Task<IEnumerable<Customer>> getAllCustomer()
        {
            return await _CustomerRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getCustomer(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            var Customer = await _CustomerRepository.GetById(id);
            if (Customer == null)
            {
                return NotFound();
            }
            return Ok(Customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }

            try
            {
                await _CustomerRepository.Delete(id);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("{Name}&{Pseudo}&{Password}&{Number}&{Email}&{Birthday}")]
        public async Task<IActionResult> createCustomer(CustomerDTO customerDTO)
        {
            try
            {
                var Customer = _CustomerService.CustomerMappingService(customerDTO);
                await _CustomerRepository.Create(Customer);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}&{password}")]
        public async Task<IActionResult> UpdateCustomer(int id, string password)
        {
            try
            {
                await _CustomerRepository.UpdatePassword(id, password);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("/UpdateCustomerPhoto/{Id}")]
        public async Task<IActionResult> UpdateCustomerPhoto(CustomerUpdatePhotoDTO customerDTO)
        {
            try
            {
                var Customer = _CustomerService.UpdatePhotoMappingService(customerDTO);
                await _CustomerRepository.UpdatePhoto(Customer);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("/UpdateCustomer/")]
        public async Task<IActionResult> UpdateCustomerWithoutPasswordPhoto(CustomerUpdateDTO customerDTO)
        {
            try
            {
                var Customer = _CustomerService.UpdateMappingService(customerDTO);
                await _CustomerRepository.UpdateWithoutPasswordPhoto(Customer);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}