using CustomerManagement.Domain.Exceptions;
using CustomerManagement.Domain.ValueObjects;

namespace CustomerManagement.Domain.Entities
{
    public class Customer : Base
    {
        public CustomerFirstName FirstName { get; private set; }
        public CustomerLastName LastName { get; private set; }
        public CustomerAge Age { get; private set; }
        public CustomerDocType DocType { get; private set; }
        public string DocNumber { get; private set; }

        private Customer()
        {

        }

        public Customer(CustomerFirstName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            this.Validate(firstName, lastName, age, docType, docNumber);
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Age = age;
            this.DocType = docType;
            this.DocNumber = docNumber.Trim();
        }

        public void Update(CustomerFirstName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            this.Validate(firstName, lastName, age, docType, docNumber);
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Age = age;
            this.DocType = docType;
            this.DocNumber = docNumber.Trim();
        }

        private void Validate(CustomerFirstName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            if (firstName is null) throw new ExceptionDomain("Customer first name is required");
            if (lastName is null) throw new ExceptionDomain("Customer last name is required");
            if (age is null) throw new ExceptionDomain("Customer age is required");
            if (!Enum.IsDefined(typeof(CustomerDocType), docType)) throw new ExceptionDomain("Customer document type is invalid");

            if (string.IsNullOrWhiteSpace(docNumber))
            {
                throw new ExceptionDomain("Customer document number is required");
            }

            docNumber = docNumber.Trim();
            if (docType == CustomerDocType.CC)
            {
                if (docNumber.Any(c => c < '0' || c > '9'))
                {
                    throw new ExceptionDomain("Customer document number must contain only digits for CC");
                }
                if (docNumber.Length < 10)
                {
                    throw new ExceptionDomain("Customer document number must be at least 10 characters for CC");
                }
            }

            if(docType == CustomerDocType.PASSPORT)
            {
                if (docNumber.Length < 6 || docNumber.Length > 9)
                {
                    throw new ExceptionDomain("Customer document number must be between 6 and 9 characters for PASSPORT");
                }
            }

            if(docType == CustomerDocType.CE)
            {
                if (docNumber.Length < 8 || docNumber.Length > 12)
                {
                    throw new ExceptionDomain("Customer document number must be between 8 and 12 characters for CE");
                }
            }
        }
    }
}
