int[] leaves = { 12, 5, 28, 7, 28, 3, 15 };
Console.Write("Значения исходного массива: ");
foreach (int leav in leaves)
{
    Console.Write(" " + leav);
}
Console.WriteLine();
int[] leavesClone = new int[leaves.Length];
for (int i = 0; i < leaves.Length; i++)
{
    leavesClone[i] = leaves[i];
}
Array.Reverse(leavesClone);
Console.Write("Значения клона после разворота: ");
foreach (int leavClone in leavesClone)
{
    Console.Write(" " + leavClone);
}
Console.WriteLine();
Array.Sort(leavesClone);
Console.Write("Значения клона после возрастания");
foreach (int leavClone in leavesClone)
{
    Console.Write(" " + leavClone);
}
Console.WriteLine();
Array.Reverse(leavesClone);
Console.Write("Значения клона после убывания: ");
foreach (int leavClone in leavesClone)
{
    Console.Write(" " + leavClone);
}
Console.WriteLine();
Console.Write("Значения исходного массива для сверки: ");
foreach (int leav in leaves)
{
    Console.Write(" " + leav);
}
Console.WriteLine();