using AutoMapper;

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
            var customerEntity = _mapper.Map<Domain.Entities.Customer>(command);
            var updatedCustomer = await _customerRepository.UpdateCustomerAsync(customerEntity);
            return _mapper.Map<DTOs.UpdateCustomerResponse>(updatedCustomer);
        }
    }
}
