

using CustomerManagement.Application.Commands;
using CustomerManagement.Application.Exceptions;
using CustomerManagement.Application.Interfaces;

namespace CustomerManagement.Application.Handlers
{
    public class CommandDeleteCustomerHandler
    {
        private readonly ICustomerRepository _customerRepository;

        public CommandDeleteCustomerHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<bool> Handle(CommandDeleteCustomer command)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(command.Id);
            if (customer == null)
            {
                throw new ExceptionApplication($"Customer with ID {command.Id} not found.");
            }
            return await _customerRepository.DeleteCustomerAsync(command.Id);
        }
    }
}
