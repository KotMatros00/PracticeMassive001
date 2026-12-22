List<string> inventory = new List<string>()
{
    "лист", "ветка", "камень", "лист", "банка", "монета"
};
Console.WriteLine("Количество собранных предметов: " + inventory.Count);
string[] history = new string[inventory.Count];
for (int i = 0; i < inventory.Count; i++)
{
    history[i] = inventory[i];
}
inventory.Sort();
Console.WriteLine("Отсортированный инвентарь: ");
for(int i = 0; i < inventory.Count;i++)
{
    Console.WriteLine((i+1) + ". " + inventory[i] );
}
Console.WriteLine();
inventory.Clear();
if (inventory.Count == 0)
{
    Console.WriteLine("Разгрузка завершена");
}
Console.WriteLine("Количество предметов в инвентаре: " + inventory.Count);
Console.WriteLine();
Console.Write("История собранных предметов: ");
foreach (string item in history)
{
    Console.Write(" " + item);
}
