using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, Usuario> usuarios = new Dictionary<int, Usuario>();

        int opcion;

        do
        {
            Console.WriteLine("\n--- SISTEMA DE USUARIOS (HASHMAP) ---");
            Console.WriteLine("1. Agregar usuario");
            Console.WriteLine("2. Buscar usuario");
            Console.WriteLine("3. Mostrar usuarios");
            Console.WriteLine("4. Eliminar usuario");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Ingrese correo: ");
                    string correo = Console.ReadLine();

                    usuarios[id] = new Usuario(nombre, correo);
                    Console.WriteLine("Usuario agregado correctamente.");
                    break;

                case 2:
                    Console.Write("Ingrese ID a buscar: ");
                    int buscarId = int.Parse(Console.ReadLine());

                    if (usuarios.ContainsKey(buscarId))
                    {
                        Usuario u = usuarios[buscarId];
                        Console.WriteLine($"Nombre: {u.Nombre}, Correo: {u.Correo}");
                    }
                    else
                    {
                        Console.WriteLine("Usuario no encontrado.");
                    }
                    break;

                case 3:
                    Console.WriteLine("\nLista de usuarios:");
                    foreach (var item in usuarios)
                    {
                        Console.WriteLine($"ID: {item.Key} | Nombre: {item.Value.Nombre} | Correo: {item.Value.Correo}");
                    }
                    break;

                case 4:
                    Console.Write("Ingrese ID a eliminar: ");
                    int eliminarId = int.Parse(Console.ReadLine());

                    if (usuarios.Remove(eliminarId))
                    {
                        Console.WriteLine("Usuario eliminado.");
                    }
                    else
                    {
                        Console.WriteLine("No existe ese usuario.");
                    }
                    break;
            }

        } while (opcion != 5);
    }
}

class Usuario
{
    public string Nombre { get; set; }
    public string Correo { get; set; }

    public Usuario(string nombre, string correo)
    {
        Nombre = nombre;
        Correo = correo;
    }
}