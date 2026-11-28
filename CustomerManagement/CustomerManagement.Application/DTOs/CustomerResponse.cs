using CustomerManagement.Domain.ValueObjects;


namespace CustomerManagement.Application.DTOs
{
    public class CustomerResponse
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public CustomerDocType DocType { get; set; }
        public string DocNumber { get; set; }
    }
}
