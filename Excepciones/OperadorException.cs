using System;

namespace calculadora
{
    public class OperadorException : Exception
    {
        public OperadorException(string mensaje) : base(mensaje) { }
    }
}
