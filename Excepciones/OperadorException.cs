using System;

namespace CalculadoraExcepciones
{
    public class OperadorException : Exception
    {
        public OperadorException(string mensaje) : base(mensaje) { }
    }
}
