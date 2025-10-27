using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIAGRAMAS_UML
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public string Domicilio { get; private set; }
        public List<Mascota> Mascotas { get; private set; }
        public Cliente(string nombre,
                         string domicilio)
        {
            Nombre = nombre;
            Domicilio = domicilio;
            Mascotas = new List<Mascota>();
        }

        public void MascotaNueva(Mascota mascota)
        {
            Mascotas.Add(mascota);
        }

        public string DatosCliente()
        {
            return $"Cliente: {Nombre}, Domicilio: {Domicilio}, Mascotas: {Mascotas.Count}";
        }
    }
    public class Mascota
    {
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public Cliente Cliente { get; set; }
        public Mascota(string nombre, string raza, Cliente cliente)
        {
            Nombre = nombre;
            Raza = raza;
            Cliente = cliente;

            cliente.Mascotas.Add(this);
        }

        public string DatosMascota()
        {
            return $"Nombre: {Nombre}, Raza: {Raza}, Cliente: {Cliente.Nombre}";
        }
    }
}
