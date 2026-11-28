using CustomerManagement.Domain.Exceptions;

namespace CustomerManagement.Domain.ValueObjects
{
    public record CustomerFirstName
    {
        public string Value { get; }

        public CustomerFirstName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Customer name is required");
            }
            this.Value = value.Trim();
        }
    }
}
