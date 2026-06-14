using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> estudiantes = new List<string>();

        int opcion = 0;

        while (opcion != 6)
        {
            try
            {
                Console.WriteLine("\n===== SISTEMA DE ESTUDIANTES =====");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Buscar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("5. Listar");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione una opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        estudiantes.Add(Console.ReadLine());
                        Console.WriteLine("Estudiante agregado.");
                        break;

                    case 2:
                        Console.Write("Nombre a buscar: ");
                        string buscar = Console.ReadLine();

                        if (estudiantes.Contains(buscar))
                            Console.WriteLine("Encontrado.");
                        else
                            Console.WriteLine("No existe.");

                        break;

                    case 3:
                        Console.Write("Nombre actual: ");
                        string actual = Console.ReadLine();

                        int pos = estudiantes.IndexOf(actual);

                        if (pos >= 0)
                        {
                            Console.Write("Nuevo nombre: ");
                            estudiantes[pos] = Console.ReadLine();
                            Console.WriteLine("Modificado.");
                        }
                        else
                        {
                            Console.WriteLine("No encontrado.");
                        }

                        break;

                    case 4:
                        Console.Write("Nombre a eliminar: ");
                        string eliminar = Console.ReadLine();

                        if (estudiantes.Remove(eliminar))
                            Console.WriteLine("Eliminado.");
                        else
                            Console.WriteLine("No encontrado.");

                        break;

                    case 5:

                        Console.WriteLine("\nLISTA DE ESTUDIANTES");

                        foreach (string estudiante in estudiantes)
                        {
                            Console.WriteLine(estudiante);
                        }

                        break;

                    case 6:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Error. Intente nuevamente.");
            }
        }
    }
}