using System;
using System.Collections.Generic;

namespace project_k.Exceptions
{
    public class ValidationException : Exception
    {
        public List<string> ValidationErrors { get; set; }

        public ValidationException(string message) : base(message)
        {
            ValidationErrors = new List<string>();
        }

        public ValidationException(string message, List<string> validationErrors) : base(message)
        {
            ValidationErrors = validationErrors ?? new List<string>();
        }

        public ValidationException(string message, Exception innerException) : base(message, innerException)
        {
            ValidationErrors = new List<string>();
        }
    }
}