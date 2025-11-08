using System;

namespace CalculadoraExcepciones
{
    public class Calculadora
    {
        public int Calcular(int a, int b, char op)
        {
            return op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => b == 0 ? throw new DivideByZeroException() : a / b,
                _ => throw new OperadorException($"Operador '{op}' no válido")
            };
        }

        public bool OperadorValido(char op)
        {
            return op == '+' || op == '-' || op == '*' || op == '/';
        }
    }
}
