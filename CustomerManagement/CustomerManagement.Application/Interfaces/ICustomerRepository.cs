

namespace CustomerManagement.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Domain.Entities.Customer> CreateCustomerAsync(Domain.Entities.Customer customer);
        Task<Domain.Entities.Customer?> GetCustomerByIdAsync(Guid id);
        Task<List<Domain.Entities.Customer>> GetAllCustomersAsync();
        Task<Domain.Entities.Customer?> UpdateCustomerAsync(Domain.Entities.Customer customer);
        Task<bool> DeleteCustomerAsync(Guid id);
    }
}
