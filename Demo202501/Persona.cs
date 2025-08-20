using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo202501
{
    public class Persona
    {
        //prop

        // propiedades autoimplementadas
        public string Nombres { get; set; }
        public string Apellidos { get; set; }

        public string NombresCompletos { get; set; }

        public int Edad { get; set; }

        //función
        public string esMayorEdad() {


            if (Edad > 18)
                return "Es mayor de edad";
            else
                return "Es menor de edad";
        }

        //procedimiento

        public void asignarNombresCompletos()
        {
            NombresCompletos= Nombres + " " + Apellidos;
        }


    }
}
