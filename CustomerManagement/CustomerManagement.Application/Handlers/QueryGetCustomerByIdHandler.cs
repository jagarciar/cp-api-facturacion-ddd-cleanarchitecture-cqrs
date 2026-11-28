using AutoMapper;
using CustomerManagement.Application.Exceptions;
using CustomerManagement.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Application.Handlers
{
    public class QueryGetCustomerByIdHandler
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public QueryGetCustomerByIdHandler(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }   

        public async Task<DTOs.GetCustomerByIdResponse> Handle(Queries.QueryGetCustomerById query)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(query.Id);
            if (customer == null)
            {
                throw new ExceptionApplication($"Customer with ID {query.Id} not found.");
            }
            return _mapper.Map<DTOs.GetCustomerByIdResponse>(customer);
        }
    }
}
