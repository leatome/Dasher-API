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
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository<Customer> _CustomerRepository;

        public CustomerController(ICustomerRepository<Customer> CustomerRepository)
        {
            _CustomerRepository = CustomerRepository;
        }

        [HttpGet]

        public Task<IEnumerable<Customer>> getAllCustomer()
        {
            return _CustomerRepository.GetAll();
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

        [HttpDelete]
        public IActionResult DeleteCustomer(Customer id)
        {
            try
            {
                _CustomerRepository.Delete(id);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        public IActionResult createCustomer(CustomerDTO Customer)
        {
            try
            {
                _CustomerRepository.Create(Customer);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public IActionResult UpdateCustomer(Customer Customer)
        {
            try
            {
                _CustomerRepository.Update(Customer);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}