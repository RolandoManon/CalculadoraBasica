using System;
namespace CalculadoraBasica
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("Bienvenido a la calculadora basica");
                Console.WriteLine("¿Qué operación deseas realizar?");
                Console.WriteLine("1 - Suma");
                Console.WriteLine("2 - Resta");
                Console.WriteLine("3 - Multiplicación");
                Console.WriteLine("4 - División");

                string respuesta = Console.ReadLine();

                Console.WriteLine("Favor ingresar el primer numero");
                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("Entrada no valida, por favor ingrese un numero");
                    continue;
                }
                Console.WriteLine("Favor ingresar el segundo numero");
                if (!double.TryParse(Console.ReadLine(), out double num2))
                {
                    Console.WriteLine("Entrada inválida. Por favor ingresa un número válido.");
                    continue;
                }

                double resultado;

                switch (respuesta)
                {
                    case "1":
                        
                        resultado = num1 + num2;
                        Console.WriteLine($"El resultado de la suma es {resultado}");
                        Console.WriteLine("Gracias por utilizar el progrma");
                        break;

                    case "2":
                        
                        resultado = num1 - num2;
                        Console.WriteLine($"El resultado de la resta es {resultado}");
                        Console.WriteLine("Gracias por utilizar el programa");
                        break;

                    case "3":
                        
                        resultado = num1 * num2;
                        Console.WriteLine($"El resultado de la multiplicacion es {resultado}");
                        Console.WriteLine("Gracias por utilizar el programa");
                        break;

                    case "4":
                        
                        if (num2 == 0)
                        {
                            Console.WriteLine("no se puede dividir entre 0 ingrese otro valor");

                        }
                        else
                        {
                            resultado = num1 / num2;
                            Console.WriteLine($"El resultado de la division es {resultado}");
                            Console.WriteLine("gracias por utilizar el programa");
                        }
                        break;

                    default:
                        Console.WriteLine("Operacion no valida");
                        break;
                }

                Console.WriteLine("Desea seguir utilizando el programa?? S/N");
                string respuesta2 = Console.ReadLine().ToLower();
                if (respuesta2 != "s")
                {
                    continuar = false;
                    Console.WriteLine("Gracias por utilizar el programa");
                }

            }
        }


    }
}
