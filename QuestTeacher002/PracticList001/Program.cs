List<string> inventory = new List<string>();
inventory.Add("лист");
inventory.Add("ветка");
inventory.Add("камень");
inventory.Add("лист");
inventory.Add("банка");
Console.Write("В списке хранятся значения: ");
foreach(string item  in inventory)
{
    Console.Write(item + " ");
}
Console.WriteLine();
Console.WriteLine("Количество предметов в списке: " + inventory.Count);
inventory[1] = "монета";
Console.WriteLine();
Console.Write("Обновленный список: ");
foreach(string item in inventory)
{
    Console.Write(item + " ");
}
Console.WriteLine();
Console.WriteLine("Количество предметов в обновленном списке: " + inventory.Count);