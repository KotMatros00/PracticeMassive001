using System.Globalization;

Console.WriteLine("Введите цены через запятую: ");
string message = Console.ReadLine();
List<string> messages = new List<string>();
string x1 = "";

for(int i = 0;i < message.Length; i++)
{
    //Console.Write(i);
    //Console.WriteLine(message[i]);
    if (message[i] != ' '&& message[i] != ',')
    {
        Console.Write(message[i]);
        x1 += message[i];
    }
    else
    {
        messages.Add(x1);
        x1 = "";
    }
}
messages.Add(x1);
Console.WriteLine("\nСписок цен:");
for (int i = 0; i < messages.Count; i++)
{
    Console.WriteLine($"{i + 1}. Цена: {messages[i]} руб.");
}
double[]numbers = new double[messages.Count];
//int found = 1;
// Преобразуем строки в числа
for (int i = 0; i < messages.Count; i++)
{
    numbers[i] = Convert.ToDouble(messages[i], CultureInfo.InvariantCulture);
}
double average = numbers.Average();
// Проверяем каждое число
foreach (double number in numbers)
{

    if (number > average)
    {
        Console.WriteLine(number);
    }
}
