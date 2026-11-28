using AutoMapper;
using CustomerManagement.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Application.Handlers
{
    public class QueryGetAllCustomersHandler
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public QueryGetAllCustomersHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<List<DTOs.GetAllCustomersResponse>> Handle(Queries.QueryGetAllCustomers query)
        {
            var customers = await _customerRepository.GetAllCustomersAsync();
            return _mapper.Map<List<DTOs.GetAllCustomersResponse>>(customers);
        }
    }
}
