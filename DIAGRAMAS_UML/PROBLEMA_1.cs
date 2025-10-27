using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIAGRAMAS_UML 
{
    public class Autor
    {
        public string Nombre { get; set; }
        public int Ventas { get; private set; }
        public List<Libro> Libros { get; private set; }
        public Autor(string nombre,
                         int ventas)
        {
            Nombre = nombre;
            Ventas = ventas;
            Libros = new List<Libro>();
        }

        public void AgregarLibro(Libro libro)
        {
            Libros.Add(libro);
        }

        public string DatosAutor()
        {
            return $"Autor: {Nombre}, Ventas: {Ventas}";
        }
    }

    public class Libro
    {
        public string Titulo { get; set; }
        public int Lecturas { get; set; }
        public Autor Autor { get; set; }
        public Libro(string titulo, int lecturas, Autor autor)
        {
            Titulo = titulo;
            Lecturas = lecturas;
            Autor = autor;

            autor.Libros.Add(this);
        }

        public string EstaLibro()
        {
            return $"Libro: {Titulo}, Lecturas: {Lecturas}";
        }
    }
}
