using AutoMapper;
using CustomerManagement.Application.Commands;

namespace CustomerManagement.Application.Handlers
{
    public class CommandCreateCustomerHandler
    {
        private readonly Interfaces.ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CommandCreateCustomerHandler(Interfaces.ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<DTOs.CreateCustomerResponse> Handle(CommandCreateCustomer command)
        {
            var customerEntity = _mapper.Map<Domain.Entities.Customer>(command);
            var createdCustomer = await _customerRepository.CreateCustomerAsync(customerEntity);
            return _mapper.Map<DTOs.CreateCustomerResponse>(createdCustomer);
        }
    }
}
