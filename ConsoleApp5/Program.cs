using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("N° de intentos:");
            int intentos =int.Parse(Console.ReadLine());
            Random r = new Random();
            int aleatorio = r.Next(1, 10);
            int NumeroAdivinado = 0;
            do
            {
                Console.WriteLine("Ingrese N° (adivinado):");
                // Sugerencia si el número es mayor o menor
                NumeroAdivinado = int.Parse(Console.ReadLine());
                if (NumeroAdivinado < aleatorio)
                {
                    Console.WriteLine("El número es mayor.");
                }
                else if (NumeroAdivinado > aleatorio)
                {
                    Console.WriteLine("El número es menor.");
                }
                if (NumeroAdivinado == aleatorio)
                {
                    // Repetir 20 veces y cambiar el color de la consola
                    for (int i = 0; i < 10; i++)
                    {
                        Console.Clear();
                        Console.Beep(1000, 200);
                        if (i % 2 == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.BackgroundColor = ConsoleColor.Green;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.BackgroundColor = ConsoleColor.Red;
                        }
                        Console.WriteLine("Adivinaste!!!");
                        Console.ResetColor();
                        Thread.Sleep(200);
                    }
                    break; // se coloca para romper el bucle por mas que sea TRUE
                }
                else
                {
                    Console.WriteLine("Sigue intentando");
                }
                intentos--; // Decrementa los intentos aquí
            } while (aleatorio != NumeroAdivinado && intentos > 0);
            if (intentos == 0)
            {
                Console.WriteLine("Perdiste");
            }
            Console.WriteLine("El numero fue " + aleatorio);
        }
    }
}
