using CustomerManagement.Domain.Exceptions;

namespace CustomerManagement.Domain.ValueObjects
{
    public record CustomerAge
    {
        public int Value { get; }

        public CustomerAge(int value)
        {
            if (value < 18)
            {
                throw new ExceptionDomain("Customer age must be at least 18");
            }
            this.Value = value;
        }
    }
}
