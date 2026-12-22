int[] leaves = { 12, 5, 28, 7, 28, 3, 15 };
int leavesCount = 0;
int max = leaves[0];
int lastValue = leaves[leaves.Length - 1];
int maxIndex = 0;
for(int i = 0; i < leaves.Length; i++)
{
    leavesCount++;
    if (max < leaves[i])
    {
        max = leaves[i];
        maxIndex = i;

    }
}
Console.WriteLine("Количество участков : " + leavesCount);
Console.WriteLine("Максимальное число листьев на участке: " + max);
Console.WriteLine("Количество листьев на первом участке: " + leaves[0]);
Console.WriteLine("Количество листьев последнего участка : " + lastValue);
Console.WriteLine("Количество листьев на участке: " + (maxIndex + 1) + " равно " + max);
Console.WriteLine();
int[] leavesClone = new int [leaves.Length];
leavesCount = 0;
max = leavesClone[0];
maxIndex = 0;
for (int ii = 0; ii < leaves.Length; ii++)
{
    leavesClone[ii] = leaves[ii];
}
leavesClone[leavesClone.Length - 1] = 31;
lastValue = leavesClone[leavesClone.Length - 1];
for (int i = 0; i < leavesClone.Length; i++)
{
    leavesCount++;
    if (max < leavesClone[i])
    {
        max = leavesClone[i];
        maxIndex = i;

    }
}

Console.WriteLine("Количество участков : " + leavesCount);
Console.WriteLine("Максимальное число листьев на участке: " + max);
Console.WriteLine("Количество листьев на первом участке: " + leavesClone[0]);
Console.WriteLine("Количество листьев последнего участка : " + lastValue);
Console.WriteLine("Количество листьев на участке: " + (maxIndex + 1) + " равно " + max);

