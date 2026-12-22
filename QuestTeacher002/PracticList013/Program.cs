Console.WriteLine("Какой предмет сдаём на переработку?");
string searchItem = Console.ReadLine();
List<string> inventory = new List<string>()
{
    "лист", "ветка", "камень", "лист", "банка"
};
int countBefore = inventory.Count;//Сколько было до
bool search = inventory.Contains(searchItem);
if (search)
{
    Console.WriteLine("Такой предмет есть.");
    inventory.Remove(searchItem);
    int itemIndex = inventory.IndexOf(searchItem);
    if (itemIndex == -1)
    {
        Console.WriteLine("Повторно предмет не найден");
    }
    else
    {
        inventory.RemoveAt(itemIndex);
        Console.WriteLine("Предмет повторно удалён");
    }
}
else
{
    Console.WriteLine("Такого предмета нету.");
}

Console.WriteLine();
Console.Write("Осталось предметов: ");
foreach (string item in inventory)
{
    Console.Write(" " + item);
}
Console.WriteLine();
int countAfter = inventory.Count;//Сколько осталось
int removedCount = countBefore - countAfter;//Вычитаем разницу
Console.WriteLine("Осталось предметов: " + countAfter);
Console.WriteLine("Удалено предметов: " + removedCount);


