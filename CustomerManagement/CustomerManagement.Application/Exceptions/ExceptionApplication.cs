using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Application.Exceptions
{
    public class ExceptionApplication : Exception
    {
        public ExceptionApplication(string message) : base(message)
        {
        }
    }
}
