Console.WriteLine("Bienvenido a mi lista de Contactes");

//names, lastnames, addresses, telephones, emails, ages, bestfriend
bool runing = true;
List<int> ids = new List<int>();
Dictionary<int, string> names = new Dictionary<int, string>();
Dictionary<int, string> lastnames = new Dictionary<int, string>();
Dictionary<int, string> addresses = new Dictionary<int, string>();
Dictionary<int, string> telephones = new Dictionary<int, string>();
Dictionary<int, string> emails = new Dictionary<int, string>();
Dictionary<int, int> ages = new Dictionary<int, int>();
Dictionary<int, bool> bestFriends = new Dictionary<int, bool>();

while (runing)
{
    Console.WriteLine(@"
1. Agregar Contacto     
2. Ver Contactos    
3. Buscar Contactos     
4. Modificar Contacto   
5. Eliminar Contacto    
6. Salir
");
    Console.WriteLine("Digite el número de la opción deseada");

    int typeOption;

    // VALIDACIÓN DE ENTRADA
    if (!int.TryParse(Console.ReadLine(), out typeOption))
    {
        Console.WriteLine("ERROR: Debe digitar un número.");
        continue;
    }

    switch (typeOption)
    {
        case 1:
            AddContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            break;

        case 2:
            ShowContacts(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            break;

        case 3:
            SearchContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            break;

        case 4:
            ModifyContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            break;

        case 5:
            DeleteContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            break;

        case 6:
            runing = false;
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción inválida");
            break;
    }
}

//añdior conctacto

static void AddContact(
    List<int> ids,
    Dictionary<int, string> names,
    Dictionary<int, string> lastnames,
    Dictionary<int, string> addresses,
    Dictionary<int, string> telephones,
    Dictionary<int, string> emails,
    Dictionary<int, int> ages,
    Dictionary<int, bool> bestFriends)
{
    try
    {
        Console.WriteLine("Digite el nombre de la persona");
        string name = Console.ReadLine()!;

        Console.WriteLine("Digite el apellido de la persona");
        string lastname = Console.ReadLine()!;

        Console.WriteLine("Digite la dirección");
        string address = Console.ReadLine()!;

        Console.WriteLine("Digite el telefono de la persona");
        string phone = Console.ReadLine()!;

        Console.WriteLine("Digite el email de la persona");
        string email = Console.ReadLine()!;

        Console.WriteLine("Digite la edad de la persona en números");
        int age = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Especifique si es mejor amigo: 1. Si, 2. No");
        bool isBestFriend = Console.ReadLine() == "1";

        var id = ids.Count + 1;

        ids.Add(id);
        names.Add(id, name);
        lastnames.Add(id, lastname);
        addresses.Add(id, address);
        telephones.Add(id, phone);
        emails.Add(id, email);
        ages[id] = age;
        bestFriends[id] = isBestFriend;

        Console.WriteLine("Contacto agregado correctamente.");
    }
    catch
    {
        Console.WriteLine("ERROR: Los datos ingresados no son válidos.");
    }
}


//  ver c ontactos


static void ShowContacts(
    List<int> ids,
    Dictionary<int, string> names,
    Dictionary<int, string> lastnames,
    Dictionary<int, string> addresses,
    Dictionary<int, string> telephones,
    Dictionary<int, string> emails,
    Dictionary<int, int> ages,
    Dictionary<int, bool> bestFriends)
{
    Console.WriteLine($"Nombre\tApellido\tDirección\tTelefono\tEmail\tEdad\tEs Mejor Amigo?");
    Console.WriteLine($"----------------------------------------------------------------------------------------");

    foreach (var id in ids)
    {
        string bf = bestFriends[id] ? "Si" : "No";
        Console.WriteLine($"{names[id]}\t{lastnames[id]}\t{addresses[id]}\t{telephones[id]}\t{emails[id]}\t{ages[id]}\t{bf}");
    }
}

// bucar  contacto
static void SearchContact(
    List<int> ids,
    Dictionary<int, string> names,
    Dictionary<int, string> lastnames,
    Dictionary<int, string> addresses,
    Dictionary<int, string> telephones,
    Dictionary<int, string> emails,
    Dictionary<int, int> ages,
    Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("Buscar por: 1. ID   2. Nombre");
    int op = int.Parse(Console.ReadLine()!);

    if (op == 1)
    {
        Console.WriteLine("Digite el ID:");
        int id = int.Parse(Console.ReadLine()!);

        if (!ids.Contains(id))
        {
            Console.WriteLine("No existe ese ID.");
            return;
        }

        ShowOne(id);
    }
    else
    {
        Console.WriteLine("Digite el nombre:");
        string name = Console.ReadLine()!.ToLower();

        foreach (int id in ids)
        {
            if (names[id].ToLower().Contains(name))
            {
                ShowOne(id);
            }
        }
    }

    void ShowOne(int id)
    {
        Console.WriteLine($@"
ID: {id}
Nombre: {names[id]}
Apellido: {lastnames[id]}
Dirección: {addresses[id]}
Telefono: {telephones[id]}
Email: {emails[id]}
Edad: {ages[id]}
Mejor Amigo: {(bestFriends[id] ? "Si" : "No")}
");
    }
}


 
// cambiar contacto

static void ModifyContact(
    List<int> ids,
    Dictionary<int, string> names,
    Dictionary<int, string> lastnames,
    Dictionary<int, string> addresses,
    Dictionary<int, string> telephones,
    Dictionary<int, string> emails,
    Dictionary<int, int> ages,
    Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("Digite el ID del contacto a modificar:");
    int id = int.Parse(Console.ReadLine()!);

    if (!ids.Contains(id))
    {
        Console.WriteLine("No existe ese ID.");
        return;
    }

    Console.WriteLine("Nuevo nombre:");
    names[id] = Console.ReadLine()!;

    Console.WriteLine("Nuevo apellido:");
    lastnames[id] = Console.ReadLine()!;

    Console.WriteLine("Nueva dirección:");
    addresses[id] = Console.ReadLine()!;

    Console.WriteLine("Nuevo teléfono:");
    telephones[id] = Console.ReadLine()!;

    Console.WriteLine("Nuevo email:");
    emails[id] = Console.ReadLine()!;

    Console.WriteLine("Nueva edad:");
    ages[id] = int.Parse(Console.ReadLine()!);

    Console.WriteLine("¿Es mejor amigo? 1. Sí, 2. No");
    bestFriends[id] = Console.ReadLine() == "1";

    Console.WriteLine("Contacto modificado correctamente.");
}


// eliminar  contacto

static void DeleteContact(
    List<int> ids,
    Dictionary<int, string> names,
    Dictionary<int, string> lastnames,
    Dictionary<int, string> addresses,
    Dictionary<int, string> telephones,
    Dictionary<int, string> emails,
    Dictionary<int, int> ages,
    Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("Digite el ID que desea eliminar:");
    int id = int.Parse(Console.ReadLine()!);

    if (!ids.Contains(id))
    {
        Console.WriteLine("Ese contacto no existe.");
        return;
    }

    ids.Remove(id);
    names.Remove(id);
    lastnames.Remove(id);
    addresses.Remove(id);
    telephones.Remove(id);
    emails.Remove(id);
    ages.Remove(id);
    bestFriends.Remove(id);

    Console.WriteLine("Contacto eliminado satisfactoriamente.");
}
