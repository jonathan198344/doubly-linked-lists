using GenericList.Models;

DoublyLinkedList<string> listCities = new DoublyLinkedList<string>();

listCities.Add("Medellín");
listCities.Add("Bogotá");
listCities.Add("Cali");
listCities.Add("Medellín"); 

int option;
do
{
    Console.WriteLine("\n---DOUBLE LIST MENU ---");
    Console.WriteLine("1. Add City");
    Console.WriteLine("2. Show Forward");
    Console.WriteLine("3. Show Back");
    Console.WriteLine("4. Sort in Descending Order");
    Console.WriteLine("5. Show Fashion (Most Repeated Cities)");
    Console.WriteLine("6.Frequency graph");
    Console.WriteLine("7. Does a city exist?");
    Console.WriteLine("8. Remove a city");
    Console.WriteLine("0. Go out");
    option = int.Parse(Console.ReadLine());

    switch (option)
    {
        case 1:
            Console.Write("City name: ");
            listCities.Add(Console.ReadLine());
            break;
        case 2: listCities.DisplayForward(); break;
        case 3: listCities.DisplayBackward(); break;
        case 5: listCities.ShowModes(); break;
        case 6: listCities.ShowGraph(); break;
        case 7:
            Console.Write("City to look for: ");
            string seeks = Console.ReadLine();
            Console.WriteLine(listCities.Exists(seeks) ? $"{seeks} exists in the list." : $"{seeks} does not exist in the list.");
            break;
    }
} while (option != 0);
