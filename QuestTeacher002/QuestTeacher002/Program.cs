Console.WriteLine("Введите оценки студентов");

string message = Console.ReadLine();

string[] ratings = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
int open = 0;
int close = 0;

foreach(string rating in ratings)
{
    int ratingInt = Convert.ToInt32(rating);

    if(ratingInt > 60)
    {
        open++;
    }
    else
    {
        close++;
    }
}
Console.WriteLine("Студентов сдало: " + open);
Console.WriteLine("Студентов не сдало: " + close);


