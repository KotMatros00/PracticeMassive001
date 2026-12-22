Console.WriteLine("Что будем искать?");
string searchItem = Console.ReadLine();

List<string> inventory = new List<string>()
{
    "лист", "ветка", "камень", "лист", "банка"
};

int itemIndex = inventory.IndexOf(searchItem);
if (itemIndex == -1)
    {
        Console.WriteLine("Предмет не найден");
    }
    else
    {
        Console.WriteLine(searchItem + " найдено");
        Console.WriteLine("индекс переменной : " + itemIndex);
        inventory[itemIndex] = "монета";
    }

Console.WriteLine();
Console.Write("Обновленный список: ");
foreach (string item in inventory)
{
    Console.Write(" " + item);
}
Console.WriteLine();
Console.WriteLine("Количество предметов: " + inventory.Count);

