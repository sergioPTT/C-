using System;
using System.Data.SqlClient;
using AgendaPersona;
class Program
{
    static void Main(string[] args)
    {
        List<Persona> listaPersonas = new List<Persona>();

        Persona nuevoPersona = new Persona();

        //Console.WriteLine("Nombre: " + nuevoPersona.getNombre());
        //Console.WriteLine("Telefono: " + nuevoPersona.getTelefono());
        nuevoPersona.setNombre("pepe");
        nuevoPersona.setEmail("ejemplo@ejemplo.com");
        nuevoPersona.setTelefono(2);

        Persona nuevoPersona2 = new Persona();

        nuevoPersona2.setNombre("luis");
        nuevoPersona2.setEmail("as@as.com");
        nuevoPersona2.setTelefono(4);


        //Lista de la clase persona 

        listaPersonas.Add(nuevoPersona);
        listaPersonas.Add(nuevoPersona2);

        //foreach (var p in listaPersonas)
        //{
        //    Console.WriteLine($"Nombre: {p.nombre} , Teleono: {p.telefono}, Email: {p.email}");
        //}

        for (int i = 0; i < listaPersonas.Count; i++)
        {
            Console.WriteLine("Nombre: " + listaPersonas[i].nombre);
            Console.WriteLine("Email: " + listaPersonas[i].email);
            Console.WriteLine("Telefono: " + listaPersonas[i].telefono);
        }


        //Buscar por NOmbre
        //Console.WriteLine("Dime un nombre de persona");
        //String nombrePersona=Console.ReadLine();


        //for (int i = 0; i < listaPersonas.Count; i++)
        //{
        //    if (nombrePersona == listaPersonas[i].nombre)
        //    {
        //        Console.WriteLine("Esta ese nombre");
        //    }
        //    else
        //    {
        //        Console.WriteLine("No esta ese nombre");
        //    }
        //}

        //Borrar por telefono

        Console.WriteLine("Dime un teléfono de persona a borrar");
        string telefonoPersona = Console.ReadLine();

        if (int.TryParse(telefonoPersona, out int numero))
        {
            bool encontrado = false;

            for (int i = 0; i < listaPersonas.Count; i++)
            {
                if (listaPersonas[i].telefono == numero)
                {
                    listaPersonas.RemoveAt(i); // Borramos por índice
                    encontrado = true;
                    break; // Salimos del bucle
                }
            }

            if (encontrado)
            {
                Console.WriteLine("Persona borrada. Lista actualizada:");
                for (int o = 0; o < listaPersonas.Count; o++)
                {
                    Console.WriteLine("Nombre: " + listaPersonas[o].nombre);
                    Console.WriteLine("Email: " + listaPersonas[o].email);
                    Console.WriteLine("Teléfono: " + listaPersonas[o].telefono);
                }
            }
            else
            {
                Console.WriteLine("No se ha encontrado ese número de teléfono.");
            }
        }
        else
        {
            Console.WriteLine("Eso no es un número válido.");
        }



    }
    }
