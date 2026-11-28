using CustomerManagement.Application.Handlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly CommandCreateCustomerHandler commandCreateCustomerHandler;
        private readonly CommandDeleteCustomerHandler commandDeleteCustomerHandler;
        private readonly QueryGetAllCustomersHandler queryGetAllCustomersHandler;
        private readonly QueryGetCustomerByIdHandler queryGetCustomerByIdHandler;
        private readonly CommandUpdateCustomerHandler commandUpdateCustomerHandler;

        public CustomersController(CommandCreateCustomerHandler commandCreateCustomerHandler, CommandDeleteCustomerHandler commandDeleteCustomerHandler, QueryGetAllCustomersHandler queryGetAllCustomersHandler, QueryGetCustomerByIdHandler queryGetCustomerByIdHandler, CommandUpdateCustomerHandler commandUpdateCustomerHandler)
        {
            this.commandCreateCustomerHandler = commandCreateCustomerHandler;
            this.commandDeleteCustomerHandler = commandDeleteCustomerHandler;
            this.queryGetAllCustomersHandler = queryGetAllCustomersHandler;
            this.queryGetCustomerByIdHandler = queryGetCustomerByIdHandler;
            this.commandUpdateCustomerHandler = commandUpdateCustomerHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var response = await queryGetAllCustomersHandler.Handle(new Application.Queries.QueryGetAllCustomers());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(Guid id)
        {
            var response = await queryGetCustomerByIdHandler.Handle(new Application.Queries.QueryGetCustomerById(id));
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] Application.Commands.CommandCreateCustomer command)
        {
            var response = await commandCreateCustomerHandler.Handle(command);
            return CreatedAtAction(nameof(GetCustomerById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] Application.Commands.CommandUpdateCustomer command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID in the URL does not match ID in the request body.");
            }
            var response = await commandUpdateCustomerHandler.Handle(command);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var command = new Application.Commands.CommandDeleteCustomer(id);
            var result = await commandDeleteCustomerHandler.Handle(command);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
