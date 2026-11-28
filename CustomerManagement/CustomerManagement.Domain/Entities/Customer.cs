using CustomerManagement.Domain.Exceptions;
using CustomerManagement.Domain.ValueObjects;

namespace CustomerManagement.Domain.Entities
{
    public class Customer : Base
    {
        public CustomerName FirstName { get; private set; }
        public CustomerLastName LastName { get; private set; }
        public CustomerAge Age { get; private set; }
        public CustomerDocType DocType { get; private set; }
        public string DocNumber { get; private set; }

        public Customer(CustomerName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            this.Validate(firstName, lastName, age, docType, docNumber);
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Age = age;
            this.DocType = docType;
            this.DocNumber = docNumber;
        }

        public void Update(CustomerName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            this.Validate(firstName, lastName, age, docType, docNumber);
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Age = age;
            this.DocType = docType;
            this.DocNumber = docNumber;
        }

        private void Validate(CustomerName firstName, CustomerLastName lastName, CustomerAge age, CustomerDocType docType, string docNumber)
        {
            if (firstName is null) throw new ExceptionDomain("Customer first name is required");
            if (lastName is null) throw new ExceptionDomain("Customer last name is required");
            if (age is null) throw new ExceptionDomain("Customer age is required");
            if (!Enum.IsDefined(typeof(CustomerDocType), docType)) throw new ExceptionDomain("Customer document type is invalid");

            if (string.IsNullOrWhiteSpace(docNumber))
            {
                throw new ExceptionDomain("Customer document number is required");
            }

            if (docType == CustomerDocType.CC && docNumber.Length != 10)
            {
                throw new ExceptionDomain("Customer document number must be 10 digits for CC");
            }

            if (docType == CustomerDocType.PASSPORT && docNumber.Length != 9)
            {
                throw new ExceptionDomain("Customer document number must be 9 digits for PASSPORT");
            }

            if (docType == CustomerDocType.CE && docNumber.Length != 8)
            {
                throw new ExceptionDomain("Customer document number must be 8 digits for CE");
            }
        }
    }
}
