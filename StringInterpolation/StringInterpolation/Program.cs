Console.Write("Enter your first name: ");
string firstName = Console.ReadLine();
Console.Write("Enter your last name: ");
string lastName = Console.ReadLine();
Console.Write("Enter your age: ");
int age = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Nice to meet you, {firstName} {lastName}! You are {age,10:N2} years old.");//{age, 10} {age, -10} {age, 10:N2} {age, -10:N2}
Console.ReadKey();