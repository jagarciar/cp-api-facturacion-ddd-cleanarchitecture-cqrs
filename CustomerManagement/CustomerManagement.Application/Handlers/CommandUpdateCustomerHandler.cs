using AutoMapper;
using CustomerManagement.Application.Exceptions;

namespace CustomerManagement.Application.Handlers
{
    public class CommandUpdateCustomerHandler
    {
        private readonly Interfaces.ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CommandUpdateCustomerHandler(Interfaces.ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<DTOs.UpdateCustomerResponse> Handle(Commands.CommandUpdateCustomer command)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(command.Id);
            if(customer == null)
            {
                throw new ExceptionApplication($"Customer with ID {command.Id} not found.");
            }
            customer.Update(new Domain.ValueObjects.CustomerFirstName(command.FirstName), new Domain.ValueObjects.CustomerLastName(command.LastName), new Domain.ValueObjects.CustomerAge(command.Age), command.DocType, command.DocNumber);
            var updatedCustomer = await _customerRepository.UpdateCustomerAsync(customer);
            if(updatedCustomer == null)
            {
                throw new ExceptionApplication($"Failed to update customer with ID {command.Id}.");
            }
            return _mapper.Map<DTOs.UpdateCustomerResponse>(updatedCustomer);
        }
    }
}
