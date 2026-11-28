using CustomerManagement.Domain.Exceptions;

namespace CustomerManagement.Domain.ValueObjects
{
    public record CustomerLastName
    {
        public string Value { get; }

        public CustomerLastName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Customer last name is required");
            }
            this.Value = value.Trim();
        }

    }
}
