using System;

namespace LibreriaSem12
{
    public class Libreria
    {
        private string[] nombresLibros;
        private decimal[] preciosLibros;

        public Libreria()
        {
            nombresLibros = new string[0];
            preciosLibros = new decimal[0];
        }

        public void Registrar()
        {
            Console.WriteLine("\n=== REGISTRAR LIBRO ===");
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            for (int i = 0; i < nombresLibros.Length; i++)
            {
                if (nombresLibros[i].Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("El libro ya existe.");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
            }

            Console.Write("Ingrese el precio del libro: ");
            string inputPrecio = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(inputPrecio) || !decimal.TryParse(inputPrecio, out decimal precio))
            {
                Console.WriteLine("Precio inválido, debe ser numérico.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            if (precio <= 0 || precio > 1000)
            {
                Console.WriteLine("El precio debe ser mayor que 0 y máximo 1000.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Array.Resize(ref nombresLibros, nombresLibros.Length + 1);
            Array.Resize(ref preciosLibros, preciosLibros.Length + 1);

            nombresLibros[nombresLibros.Length - 1] = nombre;
            preciosLibros[preciosLibros.Length - 1] = precio;

            Console.WriteLine("Libro registrado correctamente.");
            Console.ReadKey();
            Console.Clear();
        }

        public void Mostrar()
        {
            Console.WriteLine("\n=== LISTA DE LIBROS ===");
            if (nombresLibros.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            for (int i = 0; i < nombresLibros.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombresLibros[i]} - S/ {preciosLibros[i]:0.00}");
            }

            Console.ReadKey();
            Console.Clear();
        }

        public void Modificar()
        {
            Console.WriteLine("\n=== MODIFICAR LIBRO ===");
            Console.Write("Ingrese el nombre del libro a modificar: ");
            string nombreBuscar = Console.ReadLine()?.Trim();

            int index = -1;
            for (int i = 0; i < nombresLibros.Length; i++)
            {
                if (nombresLibros[i].Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Libro no encontrado.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.Write("Ingrese el nuevo nombre del libro: ");
            string nuevoNombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nuevoNombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            for (int i = 0; i < nombresLibros.Length; i++)
            {
                if (i != index && nombresLibros[i].Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Ya existe un libro con ese nombre.");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
            }

            Console.Write("Ingrese el nuevo precio: ");
            string inputPrecio = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(inputPrecio) || !decimal.TryParse(inputPrecio, out decimal nuevoPrecio))
            {
                Console.WriteLine("Precio inválido, debe ser numérico.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            if (nuevoPrecio <= 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine("El precio debe ser mayor que 0 y máximo 1000.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            nombresLibros[index] = nuevoNombre;
            preciosLibros[index] = nuevoPrecio;

            Console.WriteLine("Libro modificado correctamente.");
            Console.ReadKey();
            Console.Clear();
        }

        public void Eliminar()
        {
            Console.WriteLine("\n=== ELIMINAR LIBRO ===");
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombreEliminar = Console.ReadLine()?.Trim();

            int index = -1;
            for (int i = 0; i < nombresLibros.Length; i++)
            {
                if (nombresLibros[i].Equals(nombreEliminar, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Libro no encontrado.");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            string[] nuevosNombres = new string[nombresLibros.Length - 1];
            decimal[] nuevosPrecios = new decimal[preciosLibros.Length - 1];

            for (int i = 0, j = 0; i < nombresLibros.Length; i++)
            {
                if (i != index)
                {
                    nuevosNombres[j] = nombresLibros[i];
                    nuevosPrecios[j] = preciosLibros[i];
                    j++;
                }
            }

            nombresLibros = nuevosNombres;
            preciosLibros = nuevosPrecios;

            Console.WriteLine("Libro eliminado correctamente.");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
