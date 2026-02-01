using System;

namespace CalculadoraDeAreas
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Beinvenido a la Calculadora de áreas");
            Console.WriteLine("Qué forma geométrica quieres calcular?");
            Console.WriteLine("1. Cuadrado");
            Console.WriteLine("2. Rectángulo");
            Console.WriteLine("3. Triángulo");
            Console.WriteLine("4. Circulo");

            string opcion = Console.ReadLine();
            
            if(opcion == "1")
            {
                Console.WriteLine("Ingresa el lado del cuadrado en cm:");
                double lado = Convert.ToDouble(Console.ReadLine());
                double area = lado * lado;
                Console.WriteLine($"El área del cuadrado es: {area} cm");
            }
            else if(opcion == "2")
            {
                Console.WriteLine("Ingresa la base del rectángulo en cm:");
                double baseRect = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Ingresa la altura del rectángulo en cm:");
                double alturaRect = Convert.ToDouble(Console.ReadLine());
                double area = baseRect * alturaRect;
                Console.WriteLine($"El área del rectángulo es: {area} cm");
            }
            else if(opcion == "3")
            {
                Console.WriteLine("Ingresa la base del triángulo en cm:");
                double baseTri = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Ingresa la altura del triángulo en cm:");
                double alturaTri = Convert.ToDouble(Console.ReadLine());
                double area = (baseTri * alturaTri) / 2;
                Console.WriteLine($"El área del triángulo es: {area} cm");
            }
            else if(opcion == "4")
            {
                Console.WriteLine("Ingresa el radio del círculo en cm:");
                double radio = Convert.ToDouble(Console.ReadLine());
                double area = Math.PI * radio * radio;
                Console.WriteLine($"El área del círculo es: {area} cm");
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }

            Console.WriteLine("Gracias por usar el programa!");
        }
    }
}
