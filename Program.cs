using System;

namespace CalculadoraExcepciones
{
    class Program
    {
        static Calculadora calc = new Calculadora();

        static void Main()
        {
            Console.WriteLine("=== CALCULADORA ===\n");
            
            while (true)
            {
                try
                {
                    int n1 = PedirNumero("Número 1: ");
                    char op = PedirOperador();
                    int n2 = PedirNumero("Número 2: ");

                    int res = calc.Calcular(n1, n2, op);
                    Console.WriteLine($"\n {n1} {op} {n2} = {res}");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("\n Error: No se puede dividir entre cero");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n Error: Debe ingresar un número entero válido");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("\n Error: Número fuera del rango permitido");
                }
                catch (OperadorException ex)
                {
                    Console.WriteLine($"\n Error: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine(" operación completada! ");
                }

                if (!PreguntarContinuar()) break;
            }

            Console.WriteLine("¡Gracias!");
        }

        static int PedirNumero(string msg)
        {
            while (true)
            {
                try
                {
                    Console.Write(msg);
                    return int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("INCORRETO! Ingrese un número válido");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("INCORRETO! Número fuera de rango");
                }
            }
        }

        static char PedirOperador()
        {
            Console.Write("Operación (+, -, *, /): ");
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (!calc.OperadorValido(op))
                throw new OperadorException($"'{op}' no es válido en este programa. Use +, -, *, /");

            return op;
        }

        static bool PreguntarContinuar()
        {
            Console.Write("¿Continuar? (s/n): ");
            return Console.ReadLine().ToLower() == "s";
        }
    }
}