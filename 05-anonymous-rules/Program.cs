List<int> readings = new List<int> { 12, 88, 41, 93, 55, 7, 24, 36 };

PrintMatching(readings, value => value > 50);

//PrintMatching(readings, value => value % 2 == 0);

//PrintMatching(readings, value => value is >= 20 and <= 40);

static void PrintMatching(List<int> values, Func<int, bool> condition)
{
    foreach (int value in values)
    {
        if (condition(value))
        {
            Console.WriteLine(value);
        }
    }
}

