

using CustomerManagement.Application.Commands;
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

        public async Task Handle(CommandDeleteCustomer command)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(command.Id);
            if (customer == null)
            {
                throw new Exception($"Customer with ID {command.Id} not found.");
            }
            await _customerRepository.DeleteCustomerAsync(command.Id);
        }
    }
}
