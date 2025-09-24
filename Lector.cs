using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBiblioteca
{
    public class Lector
    {
        private string nombre;
        private string dni;
        private List<Libro> librosPrestados;

        public Lector(string nombre, string dni)
        {
            this.nombre = nombre;
            this.dni = dni;
            this.librosPrestados = new List<Libro>();
        }

        public string GetDni()
        {
            return dni;
        }

        public int GetLibrosPrestados()
        {
            return librosPrestados.Count;
        }

        public void SetLibrosPrestados(Libro libro)
        {
            if (librosPrestados.Count < 3)
            {
                librosPrestados.Add(libro);
            }
            else
            {
                Console.WriteLine("El lector ya tiene el máximo de libros prestados.");
            }
        }

        public override string ToString()
        {
            return $"Nombre: {nombre}, DNI: {dni}, Libros prestados: {librosPrestados.Count}";
        }
    }
}
