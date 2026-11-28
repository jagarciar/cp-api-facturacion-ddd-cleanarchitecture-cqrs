using CustomerManagement.Domain.Exceptions;

namespace CustomerManagement.Domain.ValueObjects
{
    public record CustomerName
    {
        public string Value { get; }

        public CustomerName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Customer name is required");
            }
            this.Value = value.Trim();
        }
    }
}
