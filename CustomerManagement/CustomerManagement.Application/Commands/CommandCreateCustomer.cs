using CustomerManagement.Domain.ValueObjects;

namespace CustomerManagement.Application.Commands
{
    public record CommandCreateCustomer
    (
        string Name,
        string LastName,
        int Age,
        CustomerDocType DocType,
        string DocNumber
    );
}
