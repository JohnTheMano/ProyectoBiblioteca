using System;

namespace ProyectoBiblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Biblioteca bib = new Biblioteca();

            bib.agregarLibro("El área 18", "Fontanarrosa", "De La Flor");
            bib.agregarLibro("La uruguaya", "Mairal", "Emecé");
            bib.agregarLibro("Cadáver exquisito", "Bazterrica", "Alfaguara");

            bib.altaLector("Lucía Fernández", "33222444");
            bib.altaLector("Tomás Rivero", "33445566");

            bib.listarLibros();

            Console.WriteLine(bib.prestarLibro("El área 18", "33222444"));
            Console.WriteLine(bib.prestarLibro("La uruguaya", "33222444"));
            Console.WriteLine(bib.prestarLibro("Cadáver exquisito", "33222444"));

            Console.WriteLine(bib.prestarLibro("El área 18", "33222444"));  // Ya no está
            Console.WriteLine(bib.prestarLibro("La uruguaya", "33445566"));  // Ya no está

            Console.WriteLine(bib.prestarLibro("La uruguaya", "99999999"));  // Lector no existe

            bib.listarLibros();

            Console.ReadLine();
        }
    }
}
