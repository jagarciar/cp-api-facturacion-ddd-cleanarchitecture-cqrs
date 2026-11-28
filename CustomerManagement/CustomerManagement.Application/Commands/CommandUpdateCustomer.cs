using CustomerManagement.Domain.ValueObjects;


namespace CustomerManagement.Application.Commands
{
    public record CommandUpdateCustomer
    (
        Guid Id,
        string FirstName,
        string LastName,
        int Age,
        CustomerDocType DocType,
        string DocNumber
    );
}
