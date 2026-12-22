int[] before = { 5, 0, 2, 3, 8 };
int[] after = new int[before.Length];
int totalCollected = 0;
int clearAfter = 0;
for (int i = 0; i < before.Length; i++)
{
    after[i] = before[i];
    after[i] -= 3;
    

    if (after[i] < 0)
    {
        after[i] = 0;
    }
    totalCollected += before[i] - after[i];
    if (after[i] == 0)
    {
        clearAfter++;
    }
}

Console.Write("Листьев до уборки: ");
foreach (int ii in before)
{
    Console.Write(" " + ii);
}
Console.WriteLine();
Console.Write("Листьев после уборки: ");
foreach (int i in after)
    {
        Console.Write(" " + i);
    }
Console.WriteLine();
Console.WriteLine("Собрано листьев: " + totalCollected);
Console.WriteLine("Количество пустых участков после очистки: " + clearAfter);
