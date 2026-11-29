
//array has fixed size
String[] cars = new String[3];
cars[0] = "Tesla";
cars[1] = "Ford";
cars[2] = "Corvette";
/*
for(int i = 0; i < cars.Length; i++)
{
    Console.WriteLine(cars[i]);
}
*/

//nor flexible we cannot go backward or cannot get a particular item in the array
foreach (String car in cars)
{
    Console.WriteLine(car);
}
Console.ReadKey();
