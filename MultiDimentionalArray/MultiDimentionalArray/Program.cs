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

cars[0,2] = "Focus";
cars[1, 0] = "Impala";
for (int i = 0; i < cars.GetLength(0); i++) // GetLength(0): number of rows
{
    for (int j = 0; j < cars.GetLength(1); j++) // GetLength(1): number of columns
    {
        Console.Write(cars[i, j] + " ");
    }
    Console.WriteLine();
}
Console.ReadKey();
