using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyectofinalconsecionario
{
    public class Vehiculo
    {
        public string Nombre { get; set; }      
        public string Marca { get; set; }       
        public string Modelo { get; set; }      
        public int Año { get; set; }
        public string Precio { get; set; }
        public Image Imagen { get; set; }       

        public Vehiculo(string nombre, string marca, string modelo, int anio, string precioTexto, Image imagen)
        {
            Nombre = nombre;
            Marca = marca;
            Modelo = modelo;
            Año = anio;
            Precio = precioTexto;
            Imagen = imagen;
        }

        public Vehiculo() { }
    }
}
