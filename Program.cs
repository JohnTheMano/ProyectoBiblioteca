using System;

namespace ProyectoBiblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca bib = new Biblioteca();

            bib.AgregarLibro("El área 18", "Fontanarrosa", "De La Flor");
            bib.AgregarLibro("La uruguaya", "Mairal", "Emecé");
            bib.AgregarLibro("Cadáver exquisito", "Bazterrica", "Alfaguara");

            bib.AltaLector("Lucía Fernández", "33222444");
            bib.AltaLector("Tomás Rivero", "33445566");

            bib.ListarLibros();

            Console.WriteLine(bib.PrestarLibro("El área 18", "33222444"));
            Console.WriteLine(bib.PrestarLibro("La uruguaya", "33222444"));
            Console.WriteLine(bib.PrestarLibro("Cadáver exquisito", "33222444"));

            Console.WriteLine(bib.PrestarLibro("El área 18", "33222444"));  // Ya no está
            Console.WriteLine(bib.PrestarLibro("La uruguaya", "33445566"));  // Ya no está

            Console.WriteLine(bib.PrestarLibro("La uruguaya", "99999999"));  // Lector no existe

            bib.ListarLibros();

            Console.ReadLine();
        }
    }
}
