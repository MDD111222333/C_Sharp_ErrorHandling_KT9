using System;

namespace OrderProcessor_Demo
{
    public class OrderProcessingException : Exception
    {
        public OrderProcessingException() : base() { }

        public OrderProcessingException(string message) : base(message) { }

        public OrderProcessingException(string message, Exception innerException) : base(message, innerException) { }
    }
}