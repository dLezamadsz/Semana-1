using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaSem1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Selecciona una figura:\n(1) Círculo\n(2) Rectángulo\n(3) Triángulo");
                string x = Console.ReadLine();
                switch (x)
                {
                    default: Console.WriteLine("No se pudo realizar una operación"); break;
                    case "1": Check(x); break;
                    case "2": Check(x); break;
                    case "3": TrianguloA(); break;
                }
                Console.WriteLine("¿Continuar? \n(1) Sí       (2) No");
                string cont = Console.ReadLine();
                if (cont == "2")
                {
                    break;
                }
            }
        }

        static void Check(string x)
        {
            Console.WriteLine("Selecciona una operación:\n(1) Área\n(2) Perímetro");
            string y = Console.ReadLine();
            switch (y)
            {
                default: Console.WriteLine("No se pudo realizar una operación"); break;
                case "1": if (x == "1") { CirculoA(); } else if (x == "2") { RectanguloA(); }; break;
                case "2": if (x == "1") { CirculoP(); } else if (x == "2") { RectanguloP(); }; break;
            }
        }
        static void CirculoA()
        {
            Console.WriteLine("Ingresa el radio del círculo");
            int r = int.Parse(Console.ReadLine());
            float areaC = 0f;
            if (r < 0)
            {
                Console.WriteLine("El valor del radio es negativo.");
            }
            else
            {
                areaC = 3.14f * r * r;
            }
            Console.WriteLine($"El área es de {areaC}u^2.");
        }

        static void RectanguloA()
        {
            Console.WriteLine("Ingresa la base del rectángulo");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa la altura del rectángulo");
            int h = int.Parse(Console.ReadLine());
            float areaR = 0f;
            if (b < 0 || h < 0)
            {
                Console.WriteLine("Alguno de los valores es negativo.");
            }
            else
            {
                areaR = b*h;
            }
            Console.WriteLine($"El área es de {areaR}u^2.");
        }

        static void TrianguloA()
        {
            Console.WriteLine("Ingresa la base del triángulo");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa la altura del triángulo");
            int h = int.Parse(Console.ReadLine());
            float areaT = 0f;
            if (b < 0 || h < 0)
            {
                Console.WriteLine("El valor del radio es negativo.");
            }
            else
            {
                areaT = (b*h)/2;
            }
            Console.WriteLine($"El área es de {areaT}u^2.");
        }

        static void CirculoP()
        {
            Console.WriteLine("Ingresa el radio del círculo");
            int r = int.Parse(Console.ReadLine());
            float perimC = 0f;
            if (r < 0)
            {
                Console.WriteLine("El valor del radio es negativo.");
            }
            else
            {
                perimC = 3.14f * r * 2;
            }
            Console.WriteLine($"El perímetro es de {perimC}u.");
        }

        static void RectanguloP()
        {
            Console.WriteLine("Ingresa la base del rectángulo");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa la altura del rectángulo");
            int h = int.Parse(Console.ReadLine());
            float perimR = 0f;
            if (b < 0 || h < 0)
            {
                Console.WriteLine("Alguno de los valores es negativo.");
            }
            else
            {
                perimR = 2*b+2*h;
            }
            Console.WriteLine($"El perímetro es de {perimR}u.");
        }
    }
}
