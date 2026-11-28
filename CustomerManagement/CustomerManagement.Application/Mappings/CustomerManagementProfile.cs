using AutoMapper;
using CustomerManagement.Application.Commands;

namespace CustomerManagement.Application.Mappings
{
    public class CustomerManagementProfile : Profile
    {
        public CustomerManagementProfile()
        {
            CreateMap<Domain.Entities.Customer, DTOs.CustomerResponse>()
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Age.Value))
                .ForMember(dest => dest.DocType, opt => opt.MapFrom(src => src.DocType))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName.Value))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName.Value));
            
            CreateMap<Domain.Entities.Customer, DTOs.CreateCustomerResponse>().IncludeBase<Domain.Entities.Customer, DTOs.CustomerResponse>();
            CreateMap<Domain.Entities.Customer, DTOs.UpdateCustomerResponse>().IncludeBase<Domain.Entities.Customer, DTOs.CustomerResponse>();
            CreateMap<Domain.Entities.Customer, DTOs.GetAllCustomersResponse>().IncludeBase<Domain.Entities.Customer, DTOs.CustomerResponse>();
            CreateMap<Domain.Entities.Customer, DTOs.GetCustomerByIdResponse>().IncludeBase<Domain.Entities.Customer, DTOs.CustomerResponse>();
        
            CreateMap<CommandCreateCustomer, Domain.Entities.Customer>()
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => new Domain.ValueObjects.CustomerAge(src.Age)))
                .ForMember(dest => dest.DocType, opt => opt.MapFrom(src => src.DocType))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => new Domain.ValueObjects.CustomerLastName(src.LastName)))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => new Domain.ValueObjects.CustomerFirstName(src.Name)));
        }
    }
}
