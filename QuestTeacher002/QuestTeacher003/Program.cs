using System.Diagnostics.Metrics;

Console.WriteLine("Введите сообщение: ");
string message = Console.ReadLine();
char[] result = new char[message.Length];
char[] vowels = { 'а', 'у', 'е', 'ы', 'о', 'э', 'я', 'и', 'ю' };
for(int i = 0; i < message.Length; i++)
{
    char lower = char.ToLowerInvariant(message[i]);
    if (Array.IndexOf(vowels, message[i]) == -1)
    {
        result[i] = message[i];
        
    }
    else
    {
        result[i] = '*' ;
    }
}
Console.Write(result);

