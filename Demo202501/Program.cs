using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo202501
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Persona persona= new Persona();

            //persona.setNombres("Hugo Felipe");
            //persona.setApellidos("Torrico Màrquez");

            persona.Nombres = "Hugo Felipe";
            persona.Apellidos = "Torrico Márquez";

            Console.WriteLine(persona.Nombres);
            Console.WriteLine(persona.Apellidos);


            Persona persona1= new Persona
            {
                Nombres = "Paola",
                Apellidos = "Lévano Simón",
                Edad=37
            };



            Console.WriteLine(persona1.Nombres);
            Console.WriteLine(persona1.Apellidos);

            Console.WriteLine(persona1.esMayorEdad());

            persona1.asignarNombresCompletos();

            Console.WriteLine(persona1.NombresCompletos);


            Console.Read();

        }
    }
}
