namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Crear una clase persona que tenga como atributos el nombre y la edad (definir las propiedades para poder acceder a los atributos). Definir como responsabildidad un metodo para imprimir.
            / Plantear una segunda clase Empleado que herede de la clase Persona. Añadir un atributo sueldo ( y su propiedad) y el metodo para imprimir su sueldo.
            Definir un objeto de clase Persona y llamar a sus metodos y propiedades. Tambien crear un objeto de la clase Empleado y llamar a sus metodos y propiedades
            */

            Persona persona1 = new Persona("Marco", 20);
            Empleado persona2 = new Empleado("Valentino", 20, 300);

            persona1.Imprimir();
            persona2.Imprimir();
            persona2.ImprimirSueldo();

            // Las propiedades no se pueden acceder debido a que son privadas, pero son modificadas mediante el constructor.

        }

        public class Persona
        {
            private string Nombre { get; set; }
            private int Edad { get; set; }

            public Persona(string nombre, int edad)
            {
                Nombre = nombre;
                Edad = edad;
            }

            public void Imprimir()
            {
                Console.WriteLine("Nombre: " + Nombre);
                Console.WriteLine("Edad: " + Edad);
            }
        }

        public class Empleado : Persona
        {
            private int Sueldo { get; set; }
            
            public Empleado(string nombre, int edad, int sueldo) : base(nombre, edad) 
            {
                Sueldo = sueldo;
            }

            public void ImprimirSueldo()
            {
                Console.WriteLine("Sueldo: " + Sueldo);
            }
        }
    }


}
