using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaGTK
{
    public class Contacto
    {
        public int Id_contacto {set; get;}
        public string Nombre {set; get;}
        public string Apellidos {set;get;}
        public string Telefono {set; get;}
        public string Direccion {set;get;}
        public string Localidad {set;get;}
        public string Email {set;get;}
        public DateOnly Fecha {set; get;}

        public Contacto()
        {
          
        }

        public Contacto(string Nombre, string Apellidos, string Telefono,
         string Direccion, string Localidad, string Email, DateOnly Fecha)
        {
            this.Nombre = Nombre;
            this.Apellidos = Apellidos;
            this.Telefono = Telefono;
            this.Direccion = Direccion;
            this.Localidad = Localidad;
            this.Email = Email;
            this.Fecha = Fecha;
        }

        public override string ToString()
        {
            return "\n Contacto: " + Id_contacto + ", " + Apellidos + ", "+ Nombre + ", "+ Email +", " + Fecha;
        }

    }
}