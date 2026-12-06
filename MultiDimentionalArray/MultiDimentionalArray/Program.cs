String[] ford = { "Mustang", "F-150", "Explorer" };
String[] chevy = { "Silverado", "Malibu", "Equinox" };
String[] toyota = { "Camry", "Corolla", "RAV4" };

String[,] cars = { {"Mustang", "F-150", "Explorer"}, {"Silverado", "Malibu", "Equinox"}, {"Camry", "Corolla", "RAV4"} };

/*
foreach(String car in cars)
{
    Console.WriteLine(car);
}
*/

for(int i = 0; i < cars.GetLength(0); i++)
{
    for (int j = 0; j < cars.GetLength(1); j++)
    {
        Console.Write(cars[i, j] + " ");
    }
    Console.WriteLine();
}
Console.ReadKey();
