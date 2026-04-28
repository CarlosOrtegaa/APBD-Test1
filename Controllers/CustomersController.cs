using Microsoft.AspNetCore.Mvc;
using MovieRentalApi1.DTOs;
using MovieRentalApi1.Repositories;

namespace MovieRentalApi1.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly CustomerRepository _customerRepository;

    public CustomersController(CustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    [HttpGet("{id}/rentals")]
    public async Task<IActionResult> GetCustomerRentals(int id)
    {
        var customerRentals = await _customerRepository.GetCustomerRentals(id);

        if (customerRentals == null)
        {
            return NotFound($"Customer with id {id} was not found.");
        }

        return Ok(customerRentals);
    }

    [HttpPost("{id}/rentals")]
    public async Task<IActionResult> AddRental(int id, CreateRentalRequestDto request)
    {
        try
        {
            await _customerRepository.AddRental(id, request);

            return Created("", "Rental created successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}