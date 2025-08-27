using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace pruebaEnum
{
    internal class Program
    {

        abstract class Animal//abstraccion
        {

            public string Nombre { get; set; }

            public void Respirar()
            {
                Console.WriteLine("esta respirando");
            }

            abstract public void Sonido();
        }

        class Perro : Animal
        {

            public Perro(string name)
            {
                Nombre = name;
            }


            public override void Sonido()
            {
                Console.WriteLine("El perro hace Guau guau...");
            }
        }

        class Gato : Animal//herencia
        {
            public Gato(string name)
            {
                Nombre = name;
            }

            public override void Sonido()
            {
                Console.WriteLine("El gato hace miau miau");
            }

        }




        static void Main(string[] args)
        {
            string animalEleccion;
            Animal[] animales = new Animal[5];
            List<Animal> ani = new List<Animal>();
            ani.Add(new Perro("juan"));
            ani.Add(new Gato("michi"));

            Animal busquedaPerro = ani.Find(a => a is Perro);
            if (busquedaPerro != null)
            {
                string nombrePerro;
                Console.WriteLine("ingresa el nombre del perro que quiere buscar : ");
                nombrePerro = Console.ReadLine();

                Animal busquedaNombre = ani.Find(a => a.Nombre == nombrePerro);

                if(busquedaNombre != null)
                {
                    Console.WriteLine("se encontro");
                }else
                {
                    Console.WriteLine("no");
                }
            }


            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Quiere poner en la lista un perro o un gato ?");
                animalEleccion = Console.ReadLine();

                while(!(animalEleccion.ToLower() == "perro" || animalEleccion.ToLower() == "gato"))
                {
                    Console.WriteLine("debe escribir bien el animal");
                    animalEleccion = Console.ReadLine();
                }

                if(animalEleccion == "perro")
                {
                    string nombrePerro;
                    Console.WriteLine("ingrese el nombre del perro");
                    nombrePerro = Console.ReadLine();

                    Animal perro = new Perro(nombrePerro);
                    animales[i] = perro;

                }else if(animalEleccion == "gato")
                {
                    string nombreGato;

                    Console.WriteLine("ingrese el nombre del gato");
                    nombreGato = Console.ReadLine();

                    Animal gato = new Gato(nombreGato);
                    animales[i] = gato;

                }
            }

            foreach(Animal a in animales)
            {

                if (a is Perro)
                {
                    Console.WriteLine("el nombre del perro es : " + a.Nombre);
                    a.Sonido();
                }else if(a is Gato)
                {
                    Console.WriteLine("el nombre del gato es : " + a.Nombre);
                    a.Sonido();
                }

            }
        
        
        }
    }


    enum DiasSemana
    {
        lunes = 1,
        martes = 2,
        miercoles = 3,
        jueves = 4,
        viernes = 5
    }
}
