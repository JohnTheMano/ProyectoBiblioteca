using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using System.Collections.Generic;

namespace ProyectoBiblioteca
{
    public class Biblioteca
    {
        private List<Libro> libros;
        private List<Lector> lectores;

        public Biblioteca()
        {
            libros = new List<Libro>();
            lectores = new List<Lector>();
        }

        private Libro BuscarLibro(string titulo)
        {
            foreach (Libro libro in libros)
            {
                if (libro.GetTitulo().Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    return libro;
                }
            }
            return null;
        }

        private Lector BuscarLector(string dni)
        {
            foreach (Lector lector in lectores)
            {
                if (lector.GetDni().Equals(dni))
                {
                    return lector;
                }
            }
            return null;
        }

        public bool AgregarLibro(string titulo, string autor, string editorial)
        {
            if (BuscarLibro(titulo) == null)
            {
                libros.Add(new Libro(titulo, autor, editorial));
                return true;
            }
            return false;
        }

        public bool EliminarLibro(string titulo)
        {
            Libro libro = BuscarLibro(titulo);
            if (libro != null)
            {
                libros.Remove(libro);
                return true;
            }
            return false;
        }

        public void ListarLibros()
        {
            Console.WriteLine("Listado de libros en la biblioteca:");
            foreach (Libro libro in libros)
            {
                Console.WriteLine(libro.ToString());
            }
        }

        public bool AltaLector(string nombre, string dni)
        {
            if (BuscarLector(dni) == null)
            {
                lectores.Add(new Lector(nombre, dni));
                return true;
            }
            return false;
        }

        public string PrestarLibro(string titulo, string dni)
        {
            Lector lector = BuscarLector(dni);
            if (lector == null)
            {
                return "LECTOR INEXISTENTE";
            }

            Libro libro = BuscarLibro(titulo);
            if (libro == null)
            {
                return "LIBRO INEXISTENTE";
            }

            if (lector.GetLibrosPrestados() >= 3)
            {
                return "TOPE DE PRESTAMO ALCANZADO";
            }

            lector.SetLibrosPrestados(libro);
            libros.Remove(libro);
            return "PRESTAMO EXITOSO";
        }
    }
}
