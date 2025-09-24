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

        private Libro buscarLibro(string titulo)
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

        private Lector buscarLector(string dni)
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

        public bool agregarLibro(string titulo, string autor, string editorial)
        {
            if (buscarLibro(titulo) == null)
            {
                libros.Add(new Libro(titulo, autor, editorial));
                return true;
            }
            return false;
        }

        public bool eliminarLibro(string titulo)
        {
            Libro libro = buscarLibro(titulo);
            if (libro != null)
            {
                libros.Remove(libro);
                return true;
            }
            return false;
        }

        public void listarLibros()
        {
            Console.WriteLine("Listado de libros en la biblioteca:");
            foreach (Libro libro in libros)
            {
                Console.WriteLine(libro.ToString());
            }
        }

        public bool altaLector(string nombre, string dni)
        {
            if (buscarLector(dni) == null)
            {
                lectores.Add(new Lector(nombre, dni));
                return true;
            }
            return false;
        }

        public string prestarLibro(string titulo, string dni)
        {
            Lector lector = buscarLector(dni);
            if (lector == null)
            {
                return "LECTOR INEXISTENTE";
            }

            Libro libro = buscarLibro(titulo);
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
