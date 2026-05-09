using ListaGenerica.Models;

// Ejemplo con CIUDADES (Strings)
DoublyLinkedList<string> listaCiudades = new DoublyLinkedList<string>();

// Ejemplo de uso rápido siguiendo tus parámetros:
listaCiudades.Add("Medellín");
listaCiudades.Add("Bogotá");
listaCiudades.Add("Cali");
listaCiudades.Add("Medellín"); // Para probar la moda

int opcion;
do
{
    Console.WriteLine("\n--- MENÚ LISTA DOBLE ---");
    Console.WriteLine("1. Adicionar Ciudad");
    Console.WriteLine("2. Mostrar Adelante");
    Console.WriteLine("3. Mostrar Atrás");
    Console.WriteLine("4. Ordenar Descendente");
    Console.WriteLine("5. Mostrar Moda (Ciudades más repetidas)");
    Console.WriteLine("6. Gráfico de frecuencias");
    Console.WriteLine("7. ¿Existe ciudad?");
    Console.WriteLine("8. Eliminar una ciudad");
    Console.WriteLine("0. Salir");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.Write("Nombre de la ciudad: ");
            listaCiudades.Add(Console.ReadLine());
            break;
        case 2: listaCiudades.DisplayForward(); break;
        case 3: listaCiudades.DisplayBackward(); break;
        case 5: listaCiudades.ShowModes(); break;
        case 6: listaCiudades.ShowGraph(); break;
        case 7:
            Console.Write("Ciudad a buscar: ");
            string busca = Console.ReadLine();
            Console.WriteLine(listaCiudades.Exists(busca) ? "Sí existe" : "No existe");
            break;
    }
} while (opcion != 0);
