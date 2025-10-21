using System;
using System.Collections.Generic;

class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }

    public Persona(int id, string nombre, string telefono)
    {
        Id = id;
        Nombre = nombre;
        Telefono = telefono;
    }
}

class Cita
{
    public int PersonaId { get; set; }
    public string Fecha { get; set; }
    public string Descripcion { get; set; }

    public Cita(int personaId, string fecha, string descripcion)
    {
        PersonaId = personaId;
        Fecha = fecha;
        Descripcion = descripcion;
    }
}

class Program
{
    static List<Persona> personas = new List<Persona>();
    static List<Cita> citas = new List<Cita>();

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n=== AgendaPro – Gestión de Personas y Citas ===");
            Console.WriteLine("1. Registrar persona");
            Console.WriteLine("2. Listar personas");
            Console.WriteLine("3. Crear cita para una persona");
            Console.WriteLine("4. Listar citas por PersonaId");
            Console.WriteLine("5. Mostrar todas las citas");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarPersona();
                    break;
                case "2":
                    ListarPersonas();
                    break;
                case "3":
                    CrearCita();
                    break;
                case "4":
                    ListarCitasPorPersona();
                    break;
                case "5":
                    MostrarTodasCitas();
                    break;
                case "6":
                    salir = true;
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida, intente de nuevo.");
                    break;
            }
        }
    }

    static void RegistrarPersona()
    {
        int id;
        while (true)
        {
            try
            {
                Console.Write("Id: ");
                id = int.Parse(Console.ReadLine());

                if (personas.Exists(p => p.Id == id))
                {
                    Console.WriteLine("Error: Id ya existe, ingrese otro.");
                    continue;
                }
                break;
            }
            catch
            {
                Console.WriteLine("Ingrese un número válido para Id.");
            }
        }

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine();

        personas.Add(new Persona(id, nombre, telefono));
        Console.WriteLine("Persona registrada correctamente.");
    }

    static void ListarPersonas()
    {
        Console.WriteLine("\n--- Lista de Personas ---");
        if (personas.Count == 0)
        {
            Console.WriteLine("No hay personas registradas.");
            return;
        }

        foreach (var p in personas)
        {
            Console.WriteLine($"{p.Id}|{p.Nombre}|{p.Telefono}");
        }
    }

    static void CrearCita()
    {
        int personaId;
        while (true)
        {
            try
            {
                Console.Write("PersonaId: ");
                personaId = int.Parse(Console.ReadLine());

                if (!personas.Exists(p => p.Id == personaId))
                {
                    Console.WriteLine("Error: PersonaId no existe.");
                    continue;
                }
                break;
            }
            catch
            {
                Console.WriteLine("Ingrese un número válido para PersonaId.");
            }
        }

        Console.Write("Fecha: ");
        string fecha = Console.ReadLine();

        Console.Write("Descripción: ");
        string descripcion = Console.ReadLine();

        citas.Add(new Cita(personaId, fecha, descripcion));
        Console.WriteLine("Cita creada correctamente.");
    }

    static void ListarCitasPorPersona()
    {
        int personaId;
        while (true)
        {
            try
            {
                Console.Write("Ingrese PersonaId: ");
                personaId = int.Parse(Console.ReadLine());
                break;
            }
            catch
            {
                Console.WriteLine("Ingrese un número válido.");
            }
        }

        Console.WriteLine($"\n--- Citas de PersonaId {personaId} ---");
        bool encontrado = false;
        foreach (var c in citas)
        {
            if (c.PersonaId == personaId)
            {
                Console.WriteLine($"{c.PersonaId}|{c.Fecha}|{c.Descripcion}");
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine("No hay citas para esta persona.");
        }
    }

    static void MostrarTodasCitas()
    {
        Console.WriteLine("\n--- Todas las Citas ---");
        if (citas.Count == 0)
        {
            Console.WriteLine("No hay citas registradas.");
            return;
        }

        foreach (var c in citas)
        {
            Console.WriteLine($"{c.PersonaId}|{c.Fecha}|{c.Descripcion}");
        }
    }
}
